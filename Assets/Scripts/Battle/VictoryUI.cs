using System.Collections.Generic;
using Core;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class VictoryUI : MonoBehaviour



{
    [Header("Canvas")]
    [SerializeField] private GameObject victoryCanvas;

    [Header("Recompensa de cartas")]
    [SerializeField] private CardDatabase cartasRecompensa;
    [SerializeField] private RewardCardView cardPrefab;
    [SerializeField] private Transform cardsContainer;
    
    [Header("Painéis de recompensa")]
    [SerializeField] private GameObject cardRewardPanel;
    
    [Header("Recompensa em ouro")]
    [SerializeField] private int quantidadeOuro = 50;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Button claimGoldButton;

    private readonly List<RewardCardView> cartasVisuais = new();

    private bool cartaEscolhida;
    private bool ouroColetado;
    private bool retornandoMapa;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (victoryCanvas != null)
        {
            AplicarEstiloDaVitoria();
            victoryCanvas.SetActive(false);
        }
    }
    

    // Update is called once per frame
    public void MostrarVictory()
    {
        cartaEscolhida = false;
        ouroColetado = false;
        retornandoMapa = false;
        
        goldText.text = $"+{quantidadeOuro} de ouro";
        if (goldText != null)
        {
            goldText.color = Color.white;
            goldText.outlineWidth = 0.22f;
            goldText.outlineColor = new Color(0.06f, 0.025f, 0.01f, 1f);
        }
        
        GerarCartasRecompensa();
        AplicarEstiloDaVitoria();
        victoryCanvas.SetActive(true);
    }
    
    public void EscondeVictory()
    {
        victoryCanvas.SetActive(false);
    }

    private void GerarCartasRecompensa()
    {
        foreach (RewardCardView visual in cartasVisuais)
        {
            if (visual != null)
            {
                Destroy(visual.gameObject);
            }
        }
        cartasVisuais.Clear();
        
        if (cartasRecompensa == null)
        {
            Debug.LogError("CardDatabase de recompensa não configurado!");
            return;
        }
        
        List<CardData> cartas = new List<CardData>(
            cartasRecompensa.buscaTodas()
        );

        cartas.RemoveAll(c => c == null);

        //pega so cartas distintas
        cartas = new List<CardData>(
            new HashSet<CardData>(cartas)
        );

        for (int i = 0; i < 2; i++)
        {
            int indice = Random.Range(0, cartas.Count);
            CardData carta = cartas[indice];
            
            cartas.RemoveAt(indice);
            RewardCardView visual = Instantiate(
                cardPrefab, cardsContainer
                );
            
            visual.Inicializar(carta,EscolherCarta);
            cartasVisuais.Add(visual);
        }


    }
    
        private void EscolherCarta(CardData carta)
        {
            if (cartaEscolhida || retornandoMapa || carta == null)
                return;

            GameManager.Gman.deckJogador.Add(carta);

            cartaEscolhida = true;

            Debug.Log("Carta recebida: " + carta.name);

            // Esconde todo o painel de seleção de cartas
            cardRewardPanel.SetActive(false);
        }

    
    
    
        public void ReceberOuro()
        {
            if (ouroColetado || retornandoMapa)
                return;

            GameManager.Run.gold += quantidadeOuro;

            ouroColetado = true;

            // Esconde o botão, mas mantém o painel de ouro
            claimGoldButton.gameObject.SetActive(false);

            goldText.text = "Ouro coletado!";

            Debug.Log($"Recebeu {quantidadeOuro} de ouro");
        }



    // Aproveita a estrutura visual já existente na cena e reforça a identidade
    // de aventura/pântano sem interferir nos painéis de cartas e ouro.
    private void AplicarEstiloDaVitoria()
    {
        if (victoryCanvas == null) return;

        TMP_Text titulo = BuscarTexto(victoryCanvas.transform, "VictoryTitle");
        if (titulo != null)
        {
            titulo.text = "VITÓRIA!";
            titulo.fontSize = Mathf.Max(titulo.fontSize, 42);
            titulo.fontStyle = FontStyles.Bold;
            titulo.color = new Color(1f, 0.92f, 0.62f, 1f);
            titulo.outlineWidth = 0.28f;
            titulo.outlineColor = new Color(0.10f, 0.045f, 0.018f, 1f);
        }

        TMP_Text descricao = BuscarTexto(victoryCanvas.transform, "VictoryDesc");
        if (descricao != null)
        {
            descricao.text = "Mais uma batalha superada!\nEscolha sua recompensa e continue a jornada.";
            descricao.alignment = TextAlignmentOptions.Center;
            descricao.color = new Color(1f, 0.98f, 0.90f, 1f);
            descricao.fontStyle = FontStyles.Bold;
            descricao.fontSize = Mathf.Max(descricao.fontSize, 25);
            descricao.outlineWidth = 0.28f;
            descricao.outlineColor = new Color(0.10f, 0.045f, 0.018f, 1f);
        }


    }

    private TMP_Text BuscarTexto(Transform raiz, string nome)
    {
        Transform encontrado = BuscarTransform(raiz, nome);
        return encontrado != null ? encontrado.GetComponent<TMP_Text>() : null;
    }

    private Transform BuscarTransform(Transform raiz, string nome)
    {
        if (raiz.name == nome) return raiz;
        for (int i = 0; i < raiz.childCount; i++)
        {
            Transform encontrado = BuscarTransform(raiz.GetChild(i), nome);
            if (encontrado != null) return encontrado;
        }
        return null;
    }

}
