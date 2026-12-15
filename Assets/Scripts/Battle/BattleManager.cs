
using System;
using System.Collections;
using System.Collections.Generic;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public enum BattleState
    {
        AntesTurnoJogador,
        TurnoJogador,
        DepoisTurnoJogador,

        AntesTurnoInimigo,
        TurnoInimigo,
        DepoisTurnoInimigo,

        Vitoria,
        Derrota
    }
    
    [Header("Efeitos sonoros")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip somComprarCartas;
    [SerializeField] private AudioClip somDescartarCartas;

    [SerializeField] private List<EnemyData> inimigosP;
    private EnemyData inimigoEscolhido;

    public BattleUnit jogador;
    public BattleUnit inimigo;

    private CardEffect acaoInimigo;
    private int indiceAcaoInimigo = 0;
    private int maxIndiceAcaoInimigo;
    [SerializeField] private GameObject intencaoContainer;
    [SerializeField] private TMP_Text intencaoText;



    [SerializeField] private TMP_Text WarningText;
    private Coroutine warningCoroutine;
    
    [SerializeField] private BattleUnitVisual jogadorView;
    [SerializeField] private BattleUnitVisual inimigoView;
    [SerializeField] private VictoryUI victoryUI;
    [SerializeField] private DefeatUI defeatUI;
    [SerializeField] private BattleUI battleUI;

    [SerializeField] private int nroCartasMao = 5;

    private List<CardData> Deckjogador = new List<CardData>();
    private List<CardData> MaoJogador = new List<CardData>();
    private List<CardData> Descartes = new List<CardData>();

    public int QtdDeck => Deckjogador.Count;
    public int QtdMao => MaoJogador.Count;
    public int QtdDescartes => Descartes.Count;

    public int VelocidadeAtual = 3;
    public int MaxVelocidade = 3;

    private bool bossfight = false;
    private bool combateFinalizado = false;

    public IReadOnlyList<CardData> CartasNaMao => MaoJogador;

    public event Action OnCartasAtualizadas;

    public BattleState estadoAtual { get; private set; }

    private void Awake()
    {
        // A cena BossFight é exclusiva do chefe final.
        bossfight = SceneManager.GetActiveScene().name == "BossFight"
                    || GameManager.Run.noAtual == "boss";

        // Reinicia os dados locais da batalha.
        MaoJogador.Clear();
        Descartes.Clear();

        indiceAcaoInimigo = 0;
        VelocidadeAtual = MaxVelocidade;

        // Recupera a vida atual do jogador.
        jogador = new BattleUnit(
            GameManager.Run.MaxHP,
            GameManager.Run.HP
        );

        // Escolhe um inimigo aleatório.
        inimigoEscolhido = inimigosP[
            UnityEngine.Random.Range(0, inimigosP.Count)
        ];

        inimigo = new BattleUnit(
            inimigoEscolhido.maxHP,
            inimigoEscolhido.HP
        );

        maxIndiceAcaoInimigo = inimigoEscolhido.actions.Count;

        // Cria uma cópia do deck original da run.
        // Assim, as alterações durante a batalha não afetam o deck permanente.
        Deckjogador = new List<CardData>(
            GameManager.Gman.deckJogador
        );

        if (Deckjogador.Count == 0)
        {
            Debug.LogError("O deck está vazio!");
            return;
        }
        
        foreach (CardEffect efeito in inimigoEscolhido.actions)
        {
            if (efeito is Strangleffect strangle)
            {
                strangle.Reiniciar();
            }
        }

        Embaralhar(Deckjogador);
    }

    
    private void Start()
    {
       
        jogadorView.Inicializar(jogador);

        inimigoView.Inicializar(inimigo);

        inimigoView.ConfigurarVisualInimigo(inimigoEscolhido);

        IniciarTurnoJogador();
    }


    private void Embaralhar(List<CardData> cartas)
    {
        for (int i = cartas.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);

            (cartas[i], cartas[j]) = (cartas[j], cartas[i]);
        }
    }
    
    
    private IEnumerator MostrarAvisoTurno(string mensagem)
    {
        WarningText.text = mensagem;

        // Começa totalmente visível
        WarningText.alpha = 1f;
        WarningText.gameObject.SetActive(true);

        
        yield return new WaitForSeconds(2f);

        
        float duracaoFade = 1f;
        float tempo = 0f;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;

            WarningText.alpha = Mathf.Lerp(
                1f,
                0f,
                Mathf.Clamp01(tempo / duracaoFade)
            );

            yield return null;
        }

        WarningText.alpha = 0f;
        WarningText.gameObject.SetActive(false);

        warningCoroutine = null;
    }

    private void AvisarTurno(string mensagem)
    {
        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(
            MostrarAvisoTurno(mensagem)
        );
    }

    
    private bool cartaEmExecucao = false;

    public void JogarCarta(CardData carta)
    {
        if (estadoAtual != BattleState.TurnoJogador)
            return;

        if (cartaEmExecucao)
            return;

        if (carta == null || jogador == null || inimigo == null)
            return;

        if (!MaoJogador.Contains(carta))
            return;

        if (VelocidadeAtual < carta.custo)
            return;

        StartCoroutine(ExecutarCarta(carta));
    }

    private IEnumerator ExecutarCarta(CardData carta)
    {
        cartaEmExecucao = true;

        // Consome a energia da carta
        VelocidadeAtual -= carta.custo;

        // Inicia a animação do jogador
        jogadorView.AnimarEfeito(carta.corAnimacao);

        // Aguarda o momento do impacto
        yield return new WaitForSeconds(0.5f);

        // Executa os efeitos da carta
        foreach (CardEffect efeito in carta.effects)
        {
            efeito.execute(this, jogador, inimigo);
            if (jogador.vidaAtual <= 0 || inimigo.vidaAtual <= 0)
                break;
        }

        // Atualiza os visuais
        jogadorView.AtualizarVida();
        inimigoView.AtualizarVida();

        // Anima o inimigo recebendo o efeito
        inimigoView.AnimarDano();

        // Aguarda um pouco para mostrar o resultado
        yield return new WaitForSeconds(0.2f);

        // Remove a carta da mão
        MaoJogador.Remove(carta);
        Descartes.Add(carta);

        OnCartasAtualizadas?.Invoke();

        if (VerFimCombate())
        {
            cartaEmExecucao = false;
            yield break;
        }

        if (battleUI != null)
            battleUI.atualizaFan();
        
        jogadorView.AtualizarDebuffs();
        inimigoView.AtualizarDebuffs();
        cartaEmExecucao = false;
    }


    private void ComprarCartas(int qtd)
    {
        for (int i = 0; i < qtd; i++)
        {
            if (Deckjogador.Count == 0)
            {
                if (Descartes.Count == 0)
                    break;

                Deckjogador.AddRange(Descartes);
                Descartes.Clear();

                Embaralhar(Deckjogador);
            }

            CardData card = Deckjogador[0];

            Deckjogador.RemoveAt(0);
            MaoJogador.Add(card);
        }
        
        if (sfxSource != null && somComprarCartas != null)
            sfxSource.PlayOneShot(somComprarCartas);

        OnCartasAtualizadas?.Invoke();
    }

    private void IniciarTurnoJogador()
    {
        AtualizarIntencaoInimigo(true);
        jogador.bloqueio = 0;

        jogadorView.AtualizarVida();

        VelocidadeAtual = MaxVelocidade;
        
        // Efeitos de início de turno (como veneno) podem zerar a vida.
        // Nesse caso, não continue comprando cartas nem iniciando o turno.
        if (AntesTurnoJogador())
            return;

        ComprarCartas(nroCartasMao);

        estadoAtual = BattleState.TurnoJogador;
        AvisarTurno("Seu Turno! Gaste sua energia para sujar o inimigo!");
    }
    
    private bool AntesTurnoJogador()
    {
        estadoAtual = BattleState.AntesTurnoJogador;

        jogador.ProcessarInicioTurno();

        jogador.RemoverDebuffsExpirados();
        jogadorView.AtualizarVida();
        inimigoView.AtualizarVida();
        jogadorView.AtualizarDebuffs();
        inimigoView.AtualizarDebuffs();
        
        

        return VerFimCombate();
    }

    public void FimTurnoJogador()
    {
        
        print("Fim turno jogador!");

        if (estadoAtual != BattleState.TurnoJogador)
            return;

        if (DepoisTurnoJogador())
            return;

        Descartes.AddRange(MaoJogador);
        MaoJogador.Clear();
        if (sfxSource != null && somDescartarCartas != null)
            sfxSource.PlayOneShot(somDescartarCartas);

        OnCartasAtualizadas?.Invoke();

        if (VerFimCombate())
            return;
        AtualizarIntencaoInimigo(false);
        
        StartCoroutine(ExecutarTurnoInimigo());
    }
    
    private bool DepoisTurnoJogador()
    {
        estadoAtual = BattleState.DepoisTurnoJogador;

        jogador.ProcessarFimTurno();
        jogador.RemoverDebuffsExpirados();
        jogadorView.AtualizarVida();
        inimigoView.AtualizarVida();
        jogadorView.AtualizarDebuffs();
        inimigoView.AtualizarDebuffs();

        return VerFimCombate();
    }
    
    private bool AntesTurnoInimigo()
    {
        estadoAtual = BattleState.AntesTurnoInimigo;

        inimigo.ProcessarInicioTurno();

        inimigo.RemoverDebuffsExpirados();
        jogadorView.AtualizarVida();
        inimigoView.AtualizarVida();
        jogadorView.AtualizarDebuffs();
        inimigoView.AtualizarDebuffs();
        
       

        return VerFimCombate();
    }


    
    private IEnumerator ExecutarTurnoInimigo()
    {
        AvisarTurno("Turno do inimigo! Ele vai tentar te limpar!");
        
        // Início do turno do inimigo
        inimigo.bloqueio = 0;
        inimigoView.AtualizarVida();

        Debug.Log("Turno inimigo!");

        // Processa debuffs de início do turno
        if (AntesTurnoInimigo())
            yield break;

        estadoAtual = BattleState.TurnoInimigo;

        yield return new WaitForSeconds(0.5f);

        // Seleciona a ação do inimigo
        acaoInimigo = inimigoEscolhido.actions[indiceAcaoInimigo];

        Debug.Log("Ação inimiga: " + acaoInimigo.name);
        
        inimigoView.AnimarEfeito(acaoInimigo.cor);
        
        yield return new WaitForSeconds(0.5f);

        // Executa a ação do inimigo
        acaoInimigo.execute(this, inimigo, jogador);

        // Atualiza a interface de vida e bloqueio
        jogadorView.AtualizarVida();
        inimigoView.AtualizarVida();
        

        // Anima o jogador recebendo o impacto
        jogadorView.AnimarDano();

        // Verifica se o combate terminou
        if (VerFimCombate())
            yield break;

        // Avança para a próxima ação
        indiceAcaoInimigo =
            (indiceAcaoInimigo + 1) % maxIndiceAcaoInimigo;

        yield return new WaitForSeconds(0.5f);

        // Processa debuffs de fim de turno
        if (DepoisTurnoInimigo())
            yield break;

        // Inicia o próximo turno do jogador
        IniciarTurnoJogador();
    }

    
    private bool DepoisTurnoInimigo()
    {
        estadoAtual = BattleState.DepoisTurnoInimigo;

        inimigo.ProcessarFimTurno();
        
        inimigo.RemoverDebuffsExpirados();
        jogadorView.AtualizarVida();
        inimigoView.AtualizarVida();
        jogadorView.AtualizarDebuffs();
        inimigoView.AtualizarDebuffs();
        
        
        return VerFimCombate();
    }
    
    private void AtualizarIntencaoInimigo(bool mostrar)
    {
        if (!mostrar)
        {
            intencaoContainer.SetActive(false);
            return;
        }

        CardEffect proximaAcao =
            inimigoEscolhido.actions[indiceAcaoInimigo];

        string corHex =
            ColorUtility.ToHtmlStringRGB(proximaAcao.cor);

        intencaoText.text =
            $"{inimigoEscolhido.name} se prepara para " +
            $"<color=#{corHex}>{proximaAcao.action}</color>";

        intencaoContainer.SetActive(true);
    }

    private bool VerFimCombate()
    {
        // Evita que diferentes verificações exibam a derrota/vitória mais de uma vez.
        if (combateFinalizado)
            return true;

        // Derrota tem prioridade caso os dois personagens cheguem a zero no mesmo efeito.
        if (jogador != null && jogador.vidaAtual <= 0)
        {
            combateFinalizado = true;
            jogador.vidaAtual = 0;
            estadoAtual = BattleState.Derrota;
            GameManager.Run.HP = 0;

            Debug.Log("Derrota: a vida do personagem principal chegou a zero.");

            if (bossfight)
            {
                if (GameManager.Gman != null)
                    GameManager.Gman.FinalizaBoss(false, 0);
                else
                    SceneManager.LoadScene("Defeat", LoadSceneMode.Single);
                return true;
            }

            if (defeatUI != null)
                defeatUI.MostraDefeat();
            else
                SceneManager.LoadScene("Defeat", LoadSceneMode.Single);

            return true;
        }

        if (inimigo != null && inimigo.vidaAtual <= 0)
        {
            combateFinalizado = true;
            estadoAtual = BattleState.Vitoria;
            GameManager.Run.HP = jogador != null ? jogador.vidaAtual : 0;

            Debug.Log("Vitoria!");

            if (bossfight)
            {
                if (GameManager.Gman != null)
                    GameManager.Gman.FinalizaBoss(true, jogador.vidaAtual);
                else
                    SceneManager.LoadScene("Victory", LoadSceneMode.Single);
                return true;
            }

            if (victoryUI != null)
                victoryUI.MostrarVictory();
            else
                SceneManager.LoadScene("Victory", LoadSceneMode.Single);

            return true;
        }

        return false;
    }
    
    public void VoltarAoMapa()
    {

        GameManager.Gman.FinalizaNo(
            GameManager.Run.noAtual,
            jogador.vidaAtual,
            GameManager.Run.gold
        );
    }
}
