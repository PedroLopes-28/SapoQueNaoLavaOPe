using System;
using System.Collections;
using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

/// <summary>
/// Mapa ramificado do Sapo Que Não Lava o Pé.
/// Mantém o cenário e o Tilemap original intactos. Cria marcadores de vitória-régia
/// suaves (anti-aliased), coloridos por tipo de fase, e desenha as conexões.
/// </summary>
public class MapManager : MonoBehaviour
{
    public enum TipoNo { Inicio, Batalha, Evento, Loja, Boss }

    [Serializable]
    public class NoMapa
    {
        public string id;
        public Vector3Int celula;
        public TipoNo tipo;
        public int[] destinos;
    }

    [Header("Referência do mapa original")]
    public Tilemap pathTilemap;
    [Tooltip("Se vazio, o script procura automaticamente o objeto Water_Tilemap.")]
    public Tilemap waterTilemap;
    [Tooltip("Tilemap de decoração/árvores; se vazio, procura Ground_Tilemap.")]
    public Tilemap decorTilemap;
    public Sprite sapoSprite;

    [Header("Câmera e mapa contínuo")]
    [Tooltip("Distância horizontal que o sapo fica à frente do centro da câmera.")]
    public float distanciaSapoCamera = 1.2f;
    [Tooltip("Velocidade de acompanhamento da câmera.")]
    public float velocidadeCamera = 5f;
    [Tooltip("Quantidade de células de água mantidas além da área visível.")]
    public int margemAguaCamera = 8;

    private Camera cameraMapa;
    private float cameraY;
    private float cameraZ;

    [Header("Movimento do sapo")]
    public float duracaoPulo = 0.3f;
    public float alturaPulo = 0.8f;

    [Header("Aparência dos marcadores")]
    [Range(0.35f, 1.5f)] public float tamanhoMarcador = 0.66f;
    [Range(0f, 0.25f)] public float intensidadePulsacao = 0.12f;
    [Range(0.5f, 4f)] public float velocidadePulsacao = 1.8f;
    public int sortingOrderMarcadores = 12;

    [Header("Aparência das conexões")]
    public float larguraSeta = 0.065f;
    public float distanciaPonta = 0.42f;
    public int sortingOrderSetas = 5;
    public Color corSetaDisponivel = new Color(1f, 0.92f, 0.48f, 1f);
    public Color corSetaBloqueada = new Color(0.04f, 0.08f, 0.12f, 0.42f);

    [Header("Mapa (19 nós)")]
    public List<NoMapa> nos = new List<NoMapa>();

    private Transform sapo;
    private int noAtual;
    private bool pulando;
    private readonly List<GameObject> objetosSetas = new List<GameObject>();
    private readonly List<GameObject> objetosNos = new List<GameObject>();
    private readonly Dictionary<TipoNo, Sprite> spritesMarcadores = new Dictionary<TipoNo, Sprite>();
    private readonly List<Transform> marcadoresAnimados = new List<Transform>();
    private readonly List<SpriteRenderer> renderizadoresMarcadores = new List<SpriteRenderer>();
    private readonly Dictionary<Collider2D, int> indicesPorColisor = new Dictionary<Collider2D, int>();

    private void Start()
    {
        if (waterTilemap == null)
        {
            GameObject agua = GameObject.Find("Water_Tilemap");
            if (agua != null) waterTilemap = agua.GetComponent<Tilemap>();
        }

        if (decorTilemap == null)
        {
            GameObject decor = GameObject.Find("Ground_Tilemap");
            if (decor != null) decorTilemap = decor.GetComponent<Tilemap>();
        }

        MoverArvoresParaMargens();

        if (pathTilemap == null || sapoSprite == null || GameManager.Gman == null || GameManager.Run == null)
        {
            Debug.LogError("MapManager: confira Path_Tilemap, Sprite do sapo e GameManager.");
            enabled = false;
            return;
        }

        if (nos == null || nos.Count != 19)
            ConfigurarMapaPadrao();

        cameraMapa = Camera.main;
        if (cameraMapa != null)
        {
            cameraY = cameraMapa.transform.position.y;
            cameraZ = cameraMapa.transform.position.z;
        }

        // Amplia o lago sob todo o percurso e além da área visível da câmera.
        ExpandirAreaDeAgua();

        // Marcadores circulares suaves, com pulsação, sem depender de novos assets.
        CriarMarcadoresVitoriasRegias();
        EncontrarNoAtual();
        CriarSetas();
        CriarSapo();
        if (cameraMapa != null)
        {
            float xInicialCamera = Mathf.Max(0f, sapo.position.x - distanciaSapoCamera);
            cameraMapa.transform.position = new Vector3(xInicialCamera, cameraY, cameraZ);
        }
        AtualizarSetas();
    }

    // Layout inicial proporcional ao mapa de referência. As coordenadas são
    // células do Grid/Tilemap; podem ser ajustadas no Inspector depois do teste.
    private void ConfigurarMapaPadrao()
    {
        // Topologia e distribuição de 19 nós reproduzindo a referência.
        // Índices: 0 início, 1-17 fases, 18 Bossfight.
        nos = new List<NoMapa>
        {
            N("inicio",       -8,  0, TipoNo.Inicio, 1, 2, 3),

            N("batalha_1",    -5,  2, TipoNo.Batalha, 4, 5),
            N("batalha_2",    -5,  0, TipoNo.Batalha, 5),
            N("evento_1",     -5, -2, TipoNo.Evento, 6),

            N("evento_2",     -2,  2, TipoNo.Evento, 7, 9),
            N("batalha_3",    -2,  0, TipoNo.Batalha, 8),
            N("evento_3",     -2, -2, TipoNo.Evento, 9, 12),

            N("batalha_4",     1,  2, TipoNo.Batalha, 10),
            N("loja_1",        1,  0, TipoNo.Loja, 10, 13),
            N("loja_2",        1, -2, TipoNo.Loja, 11),

            N("batalha_5",     4,  2, TipoNo.Batalha, 14),
            N("batalha_6",     4,  0, TipoNo.Batalha, 15),
            N("batalha_7",     4, -2, TipoNo.Batalha, 13),

            N("batalha_8",     7, -2, TipoNo.Batalha, 16, 17),
            N("evento_4",      7,  2, TipoNo.Evento, 18),
            N("evento_5",      7,  0, TipoNo.Evento, 18),
            N("evento_6",      7, -1, TipoNo.Evento, 18),
            N("loja_3",        9, -2, TipoNo.Loja, 18),

            N("boss",         12,  0, TipoNo.Boss)
        };
    }

    private NoMapa N(string id, int x, int y, TipoNo tipo, params int[] destinos)
    {
        return new NoMapa { id = id, celula = new Vector3Int(x, y, 0), tipo = tipo, destinos = destinos };
    }

    private void CriarMarcadoresVitoriasRegias()
    {
        foreach (GameObject antigo in objetosNos)
            if (antigo != null) Destroy(antigo);
        objetosNos.Clear();
        marcadoresAnimados.Clear();
        renderizadoresMarcadores.Clear();
        indicesPorColisor.Clear();

        for (int indiceNo = 0; indiceNo < nos.Count; indiceNo++)
        {
            NoMapa no = nos[indiceNo];
            if (no.tipo == TipoNo.Inicio) continue;

            if (!spritesMarcadores.TryGetValue(no.tipo, out Sprite sprite))
            {
                sprite = CriarSpriteVitoriaRegia(CorDoTipo(no.tipo));
                spritesMarcadores[no.tipo] = sprite;
            }

            GameObject go = new GameObject("No_" + no.id + "_" + no.tipo);
            go.transform.SetParent(transform, true);
            go.transform.position = pathTilemap.GetCellCenterWorld(no.celula);
            go.transform.localScale = Vector3.one * tamanhoMarcador;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrderMarcadores;

            // Área clicável da vitória-régia. O clique é tratado pelo MapManager.
            CircleCollider2D colisor = go.AddComponent<CircleCollider2D>();
            colisor.radius = 0.75f;
            indicesPorColisor[colisor] = indiceNo;

            objetosNos.Add(go);
            marcadoresAnimados.Add(go.transform);
            renderizadoresMarcadores.Add(sr);
        }
    }

    private Color CorDoTipo(TipoNo tipo)
    {
        switch (tipo)
        {
            case TipoNo.Batalha: return new Color(0.92f, 0.16f, 0.19f);
            case TipoNo.Evento: return new Color(0.43f, 0.82f, 0.31f);
            case TipoNo.Loja: return new Color(0.98f, 0.78f, 0.20f);
            case TipoNo.Boss: return new Color(0.39f, 0.12f, 0.83f);
            default: return Color.white;
        }
    }

    // Cria um marcador circular moderno: aro colorido, centro verde e borda suave.
    private Sprite CriarSpriteVitoriaRegia(Color cor)
    {
        const int resolucao = 128;
        const int amostras = 4;
        Texture2D textura = new Texture2D(resolucao, resolucao, TextureFormat.RGBA32, false);
        textura.name = "MarcadorCircular_" + cor;
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;

        Color contorno = new Color(0.06f, 0.10f, 0.12f, 1f);
        Color centro = new Color(0.10f, 0.62f, 0.30f, 1f);
        Color brilho = Color.Lerp(cor, Color.white, 0.55f);

        for (int y = 0; y < resolucao; y++)
        for (int x = 0; x < resolucao; x++)
        {
            Color soma = Color.clear;
            for (int sy = 0; sy < amostras; sy++)
            for (int sx = 0; sx < amostras; sx++)
            {
                float px = ((x + (sx + 0.5f) / amostras) / resolucao) * 2f - 1f;
                float py = ((y + (sy + 0.5f) / amostras) / resolucao) * 2f - 1f;
                float r = Mathf.Sqrt(px * px + py * py);
                Color c = Color.clear;

                if (r <= 0.94f)
                {
                    if (r >= 0.72f) c = contorno;
                    else if (r >= 0.57f) c = cor;
                    else if (r >= 0.49f) c = brilho;
                    else
                    {
                        c = Color.Lerp(centro, new Color(0.04f, 0.42f, 0.20f), Mathf.Clamp01(r * 0.65f));
                        if (py > 0.22f && px < 0.25f)
                            c = Color.Lerp(c, new Color(0.35f, 0.90f, 0.48f), 0.22f);
                    }
                }
                soma += c;
            }
            textura.SetPixel(x, y, soma / (amostras * amostras));
        }

        textura.Apply(false, true);
        return Sprite.Create(textura, new Rect(0, 0, resolucao, resolucao),
            new Vector2(0.5f, 0.5f), resolucao);
    }

    // Retira Tiles de árvores do interior do lago e os reposiciona nas margens.
    // Os assets originais Trees_*.asset são reutilizados; nenhum sprite é substituído.
    private void MoverArvoresParaMargens()
    {
        if (decorTilemap == null || waterTilemap == null) return;

        BoundsInt boundsAgua = waterTilemap.cellBounds;
        int margemSuperior = boundsAgua.yMax + 2;
        int margemInferior = boundsAgua.yMin - 2;
        int centroY = (boundsAgua.yMin + boundsAgua.yMax) / 2;

        List<Vector3Int> origens = new List<Vector3Int>();
        List<TileBase> arvores = new List<TileBase>();

        foreach (Vector3Int celula in decorTilemap.cellBounds.allPositionsWithin)
        {
            TileBase tile = decorTilemap.GetTile(celula);
            if (tile == null) continue;

            string nome = tile.name.ToLowerInvariant();
            bool eArvore = nome.StartsWith("trees_") || nome.Contains("tree_") || nome.Contains("arvore");
            if (!eArvore || !boundsAgua.Contains(celula)) continue;

            origens.Add(celula);
            arvores.Add(tile);
        }

        for (int i = 0; i < origens.Count; i++)
        {
            Vector3Int origem = origens[i];
            int destinoY = origem.y >= centroY ? margemSuperior : margemInferior;
            Vector3Int destino = new Vector3Int(origem.x, destinoY, origem.z);

            // Procura uma célula livre próxima na margem caso já exista decoração.
            int tentativa = 0;
            while (decorTilemap.HasTile(destino) && tentativa < 8)
            {
                int deslocamento = (tentativa % 2 == 0 ? 1 : -1) * ((tentativa / 2) + 1);
                destino.x = origem.x + deslocamento;
                tentativa++;
            }

            decorTilemap.SetTile(origem, null);
            decorTilemap.SetTile(destino, arvores[i]);
        }

        if (origens.Count > 0)
        {
            decorTilemap.RefreshAllTiles();
            Debug.Log("MapManager: " + origens.Count + " tile(s) de árvore movido(s) para as margens.");
        }
    }

    // Completa o lago na área do percurso usando um Tile de água já presente na cena.
    // Só preenche células vazias; não apaga a água decorativa já pintada.
    private void ExpandirAreaDeAgua()
    {
        if (waterTilemap == null)
        {
            Debug.LogWarning("MapManager: Water_Tilemap não encontrado; a água não será expandida automaticamente.");
            return;
        }

        TileBase tileAgua = waterTilemap.GetTile(new Vector3Int(0, -1, 0));
        if (tileAgua == null)
        {
            BoundsInt bounds = waterTilemap.cellBounds;
            foreach (Vector3Int celula in bounds.allPositionsWithin)
            {
                tileAgua = waterTilemap.GetTile(celula);
                if (tileAgua != null) break;
            }
        }

        if (tileAgua == null)
        {
            Debug.LogWarning("MapManager: não foi possível encontrar um Tile de água para ampliar o lago.");
            return;
        }

        int minX = -9;
        int maxX = 13;
        if (nos != null && nos.Count > 0)
        {
            int maiorNo = int.MinValue;
            foreach (NoMapa no in nos)
                if (no != null) maiorNo = Mathf.Max(maiorNo, no.celula.x);

            float meiaLargura = Camera.main != null && Camera.main.orthographic
                ? Camera.main.orthographicSize * Camera.main.aspect
                : 10f;
            maxX = Mathf.Max(maxX, maiorNo + Mathf.CeilToInt(meiaLargura) + margemAguaCamera);
        }
        int minY = -4, maxY = 3;
        for (int y = minY; y <= maxY; y++)
        for (int x = minX; x <= maxX; x++)
        {
            Vector3Int celula = new Vector3Int(x, y, 0);
            if (!waterTilemap.HasTile(celula))
                waterTilemap.SetTile(celula, tileAgua);
        }

        waterTilemap.RefreshAllTiles();
    }

    private void AnimarMarcadores()
    {
        // Somente os destinos conectados ao nó atual piscam.
        HashSet<int> disponiveis = new HashSet<int>();
        if (noAtual >= 0 && noAtual < nos.Count && nos[noAtual].destinos != null)
            foreach (int destino in nos[noAtual].destinos)
                if (destino >= 0 && destino < nos.Count)
                    disponiveis.Add(destino);

        float tempo = Time.time * velocidadePulsacao;
        int marcador = 0;
        for (int no = 0; no < nos.Count; no++)
        {
            if (nos[no].tipo == TipoNo.Inicio) continue;
            if (marcador >= marcadoresAnimados.Count) break;

            Transform t = marcadoresAnimados[marcador];
            SpriteRenderer sr = renderizadoresMarcadores[marcador];
            bool podeEscolher = disponiveis.Contains(no);

            if (t != null)
            {
                if (podeEscolher)
                {
                    float pulso = 1f + Mathf.Sin(tempo * 2f) * intensidadePulsacao;
                    t.localScale = Vector3.one * tamanhoMarcador * pulso;
                }
                else
                {
                    t.localScale = Vector3.one * tamanhoMarcador;
                }
            }

            if (sr != null)
            {
                Color c = CorDoTipo(nos[no].tipo);
                c.a = podeEscolher ? (0.82f + (Mathf.Sin(tempo * 2f) + 1f) * 0.09f) : 1f;
                sr.color = c;
            }
            marcador++;
        }
    }

    private void EncontrarNoAtual()
    {
        string idSalvo = GameManager.Run.noAtual;
        noAtual = 0;

        if (!string.IsNullOrEmpty(idSalvo))
        {
            for (int i = 1; i < nos.Count; i++)
            {
                if (nos[i].id == idSalvo && GameManager.Run.nosConcluidos.Contains(idSalvo))
                    noAtual = i;
            }
        }

    }

    private void CriarSapo()
    {
        GameObject go = new GameObject("SapoMapa");
        go.transform.position = pathTilemap.GetCellCenterWorld(nos[noAtual].celula) + Vector3.up * 0.18f;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sapoSprite;
        sr.sortingOrder = 20;
        go.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        sapo = go.transform;
    }

    private void Update()
    {
        AnimarMarcadores();

        if (pulando || sapo == null || Mouse.current == null) return;

        // O jogador escolhe diretamente uma vitória-régia com o botão esquerdo.
        if (Mouse.current.leftButton.wasPressedThisFrame)
            VerificarCliqueNoMapa();
    }

    private void LateUpdate()
    {
        if (sapo == null || cameraMapa == null) return;

        // A câmera acompanha o sapo horizontalmente, sem alterar a altura do cenário.
        float destinoX = Mathf.Max(0f, sapo.position.x - distanciaSapoCamera);
        Vector3 posicaoAtual = cameraMapa.transform.position;
        float novaPosicaoX = Mathf.Lerp(posicaoAtual.x, destinoX,
            1f - Mathf.Exp(-velocidadeCamera * Time.deltaTime));

        cameraMapa.transform.position = new Vector3(novaPosicaoX, cameraY, cameraZ);

        // Mantém água à frente da câmera para nunca revelar o fim do Tilemap.
        ExpandirAguaAFrenteDaCamera();
    }

    private void ExpandirAguaAFrenteDaCamera()
    {
        if (waterTilemap == null || cameraMapa == null) return;

        float meiaLargura = cameraMapa.orthographic
            ? cameraMapa.orthographicSize * cameraMapa.aspect
            : 10f;

        int limiteDireito = Mathf.CeilToInt(cameraMapa.transform.position.x + meiaLargura)
            + margemAguaCamera;

        TileBase tileAgua = waterTilemap.GetTile(new Vector3Int(0, -1, 0));
        if (tileAgua == null)
        {
            foreach (Vector3Int celula in waterTilemap.cellBounds.allPositionsWithin)
            {
                tileAgua = waterTilemap.GetTile(celula);
                if (tileAgua != null) break;
            }
        }
        if (tileAgua == null) return;

        BoundsInt bounds = waterTilemap.cellBounds;
        int minY = Mathf.Min(-4, bounds.yMin);
        int maxY = Mathf.Max(3, bounds.yMax);
        int inicioX = Mathf.Max(-9, bounds.xMax - 1);

        for (int x = inicioX; x <= limiteDireito; x++)
        for (int y = minY; y <= maxY; y++)
        {
            Vector3Int celula = new Vector3Int(x, y, 0);
            if (!waterTilemap.HasTile(celula))
                waterTilemap.SetTile(celula, tileAgua);
        }
    }

    private void VerificarCliqueNoMapa()
    {
        Camera cameraMapa = Camera.main;
        if (cameraMapa == null) return;

        Vector2 posicaoMouse = Mouse.current.position.ReadValue();
        float distanciaCamera = Mathf.Abs(cameraMapa.transform.position.z - pathTilemap.transform.position.z);
        Vector3 posicaoTela = new Vector3(posicaoMouse.x, posicaoMouse.y, distanciaCamera);
        Vector3 posicaoMundo = cameraMapa.ScreenToWorldPoint(posicaoTela);

        Collider2D[] colisores = Physics2D.OverlapPointAll(posicaoMundo);
        int indiceDestino = -1;
        foreach (Collider2D colisor in colisores)
        {
            if (colisor != null && indicesPorColisor.TryGetValue(colisor, out indiceDestino))
                break;
        }
        if (indiceDestino < 0) return;

        AtualizarDestinos();
        if (!destinosDisponiveis.Contains(indiceDestino))
        {
            Debug.Log("Essa vitória-régia ainda não está conectada ao caminho atual.");
            return;
        }

        StartCoroutine(PularAte(
            pathTilemap.GetCellCenterWorld(nos[indiceDestino].celula) + Vector3.up * 0.18f,
            indiceDestino));
    }

    private readonly List<int> destinosDisponiveis = new List<int>();
    private void AtualizarDestinos()
    {
        destinosDisponiveis.Clear();
        if (noAtual >= 0 && noAtual < nos.Count && nos[noAtual].destinos != null)
        {
            foreach (int destino in nos[noAtual].destinos)
                if (destino >= 0 && destino < nos.Count && !GameManager.Run.nosConcluidos.Contains(nos[destino].id))
                    destinosDisponiveis.Add(destino);
        }
    }

    private IEnumerator PularAte(Vector3 destino, int indiceDestino)
    {
        pulando = true;
        Vector3 inicio = sapo.position;
        float tempo = 0f;
        while (tempo < duracaoPulo)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / duracaoPulo);
            Vector3 p = Vector3.Lerp(inicio, destino, t);
            p.y += Mathf.Sin(t * Mathf.PI) * alturaPulo;
            sapo.position = p;
            yield return null;
        }
        sapo.position = destino;
        noAtual = indiceDestino;
        pulando = false;
        AtualizarSetas();
        EntrarNaFase();
    }

    private void EntrarNaFase()
    {
        NoMapa no = nos[noAtual];
        if (no.tipo == TipoNo.Inicio) return;
        if (no.tipo == TipoNo.Boss)
        {
            GameManager.Gman.EntraCombate(no.id);
            return;
        }
        if (no.tipo == TipoNo.Evento) GameManager.Gman.EntraEvento(no.id);
        else if (no.tipo == TipoNo.Loja) GameManager.Gman.EntraLoja(no.id);
        else GameManager.Gman.EntraCombate(no.id);
    }

    private void CriarSetas()
    {
        foreach (GameObject go in objetosSetas) if (go != null) Destroy(go);
        objetosSetas.Clear();

        for (int origem = 0; origem < nos.Count; origem++)
        {
            if (nos[origem].destinos == null) continue;
            foreach (int destino in nos[origem].destinos)
            {
                if (destino < 0 || destino >= nos.Count) continue;
                Vector3 a = pathTilemap.GetCellCenterWorld(nos[origem].celula);
                Vector3 b = pathTilemap.GetCellCenterWorld(nos[destino].celula);
                CriarSeta(a, b, "Seta_" + origem + "_" + destino);
            }
        }
    }

    private void CriarSeta(Vector3 inicio, Vector3 fim, string nome)
    {
        Vector3 direcao = (fim - inicio).normalized;
        Vector3 a = inicio + direcao * distanciaPonta;
        Vector3 b = fim - direcao * distanciaPonta;
        GameObject go = new GameObject(nome);
        go.transform.SetParent(transform, true);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        lr.startWidth = larguraSeta;
        lr.endWidth = larguraSeta;
        lr.useWorldSpace = true;
        lr.sortingOrder = sortingOrderSetas;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = corSetaBloqueada;
        lr.endColor = corSetaBloqueada;

        // Duas pequenas linhas formam a ponta da seta.
        Vector3 perpendicular = new Vector3(-direcao.y, direcao.x, 0f);
        Vector3 ponta = b;
        Vector3 basePonta = b - direcao * 0.22f;
        CriarTraco(go.transform, basePonta + perpendicular * 0.12f, ponta, nome + "_PontaA");
        CriarTraco(go.transform, basePonta - perpendicular * 0.12f, ponta, nome + "_PontaB");
        objetosSetas.Add(go);
    }

    private void CriarTraco(Transform pai, Vector3 a, Vector3 b, string nome)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, true);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        lr.startWidth = larguraSeta;
        lr.endWidth = larguraSeta;
        lr.useWorldSpace = true;
        lr.sortingOrder = sortingOrderSetas;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = corSetaBloqueada;
        lr.endColor = corSetaBloqueada;
    }

    private void AtualizarSetas()
    {
        AtualizarDestinos();
        foreach (GameObject go in objetosSetas)
        {
            if (go == null) continue;
            bool disponivel = go.name.StartsWith("Seta_" + noAtual + "_");
            LineRenderer[] linhas = go.GetComponentsInChildren<LineRenderer>();
            foreach (LineRenderer lr in linhas)
            {
                Color c = disponivel ? corSetaDisponivel : corSetaBloqueada;
                lr.startColor = c;
                lr.endColor = c;
            }
        }
    }
}
