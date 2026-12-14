
using System.Collections.Generic;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FusionPanelUI : MonoBehaviour
{
    [Header("Prévia das cartas")]
    [SerializeField] private Transform baseCardPreview;
    [SerializeField] private Transform sacrificeCardPreview;

    private ShopCardView visualBase;
    private ShopCardView visualSacrificio;
    [Header("Custo da Fusão")]
    [SerializeField] private int custoFusao = 200;
    [SerializeField] private TMP_Text warningText;
    
    [Header("Interface")]
    [SerializeField] private GameObject fusionPanel;
    [SerializeField] private Transform cardsContainer;
    [SerializeField] private TMP_Text instructionsText;
    [SerializeField] private TMP_Text baseCardText;
    [SerializeField] private TMP_Text sacrificeCardText;
    [SerializeField] private Button confirmFusionButton;

    [Header("Prefab")]
    [SerializeField] private ShopCardView cardPrefab;
    
    [Header("Configuração do botão de fechar")]
    [SerializeField] public bool permitirFechar = true;
    [SerializeField] private Button closeButton;

    private readonly Dictionary<ShopCardView, int> indices =
        new();

    private int indiceBase = -1;
    private int indiceSacrificio = -1;
    
    public enum ModoFusao
    {
        Loja,
        EventoObrigatorio
    }

    private ModoFusao modoAtual = ModoFusao.Loja;

    public event System.Action OnFusaoConcluida;

    private void Start()
    {
        fusionPanel.SetActive(false);
        confirmFusionButton.onClick.AddListener(ConfirmarFusao);
    }

    
    public void AbrirPainel()
    {
        indiceBase = -1;
        indiceSacrificio = -1;

        LimparPreview(ref visualBase);
        LimparPreview(ref visualSacrificio);

        fusionPanel.SetActive(true);
        closeButton.gameObject.SetActive(permitirFechar);

     

        if (warningText != null)
            warningText.gameObject.SetActive(false);

        MostrarCartas();
        AtualizarInterface();
    }


    public void FecharPainel()
    {
        fusionPanel.SetActive(false);
    }
    
    public void ConfigurarModo(ModoFusao modo)
    {
        modoAtual = modo;
    }
    
    private int CustoAtual()
    {
        return modoAtual == ModoFusao.EventoObrigatorio
            ? 0
            : custoFusao;
    }

    private void MostrarCartas()
    {
        // Limpa os visuais anteriores
        foreach (Transform filho in cardsContainer)
        {
            Destroy(filho.gameObject);
        }

        indices.Clear();

        List<CardData> deck =
            GameManager.Gman.deckJogador;

        for (int i = 0; i < deck.Count; i++)
        {
            CardData carta = deck[i];

            if (carta == null)
                continue;

            ShopCardView visual = Instantiate(
                cardPrefab,
                cardsContainer
            );

            visual.Inicializar(carta, SelecionarCarta);

            indices.Add(visual, i);
        }
    }

    
 
    private void SelecionarCarta(ShopCardView visual)
    {
        
        Debug.Log(
            $"SELECIONAR CARTA | Instância: {GetEntityId()} | " +
            $"Carta: {visual.Carta.name}"
        );
        
        if (!indices.TryGetValue(visual, out int indice))
            return;

        // Clicou novamente em uma carta selecionada
        if (indice == indiceBase || indice == indiceSacrificio)
        {
            DesmarcarCarta(indice);
            return;
        }

        // Seleciona a carta base
        if (indiceBase == -1)
        {
            indiceBase = indice;

            CriarPreview(
                GameManager.Gman.deckJogador[indice],
                indice,
                baseCardPreview,
                ref visualBase
            );

            Debug.Log("Carta base selecionada");
        }
        // Seleciona a carta sacrificada
        else if (indiceSacrificio == -1)
        {
            indiceSacrificio = indice;

            CriarPreview(
                GameManager.Gman.deckJogador[indice],
                indice,
                sacrificeCardPreview,
                ref visualSacrificio
            );

            Debug.Log("Carta sacrificada selecionada");
        }

        AtualizarInterface();
    }

    
    
    
    private void CriarPreview(
        CardData carta,
        int indice,
        Transform container,
        ref ShopCardView preview)
    {
        LimparPreview(ref preview);

        preview = Instantiate(cardPrefab, container);

        RectTransform rect =
            preview.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = Vector2.zero;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;

        // Permite desmarcar clicando na própria prévia
        preview.Inicializar(
            carta,
            _ => DesmarcarCarta(indice)
        );
    }
    
    
    private void DesmarcarCarta(int indice)
    {
        if (indice == indiceBase)
        {
            indiceBase = -1;

            LimparPreview(ref visualBase);

            Debug.Log("Carta base desmarcada");
        }
        else if (indice == indiceSacrificio)
        {
            indiceSacrificio = -1;

            LimparPreview(ref visualSacrificio);

            Debug.Log("Carta sacrificada desmarcada");
        }
        else
        {
            return;
        }

        AtualizarInterface();
    }


    
    private void LimparPreview(ref ShopCardView preview)
    {
        if (preview == null)
            return;

        // Esconde imediatamente
        preview.gameObject.SetActive(false);

        // Agenda a destruição do objeto
        Destroy(preview.gameObject);

        // Limpa a referência
        preview = null;
    }


    private void AtualizarInterface()
    {
        List<CardData> deck =
            GameManager.Gman.deckJogador;

        baseCardText.text = indiceBase >= 0
            ? deck[indiceBase].name
            : "Nenhuma carta selecionada";

        sacrificeCardText.text = indiceSacrificio >= 0
            ? deck[indiceSacrificio].name
            : "Nenhuma carta selecionada";

        if (indiceBase == -1)
        {
            instructionsText.text = "Escolha a carta base.";
        }
        else if (indiceSacrificio == -1)
        {
            instructionsText.text =
                "Escolha a carta que será sacrificada.";
        }
        else
        {
            instructionsText.text =
                "Confirme para realizar a fusão.";
        }

        confirmFusionButton.interactable =
            indiceBase >= 0 &&
            indiceSacrificio >= 0 &&
            GameManager.Run.gold >= CustoAtual();
    }
    
    public void ConfirmarFusao()
    {
        
        Debug.Log(
            $"CONFIRMAR FUSÃO | Instância: {GetEntityId()} | " +
            $"Base: {indiceBase} | " +
            $"Sacrifício: {indiceSacrificio} | " +
            $"Ouro: {GameManager.Run.gold}"
        );
        
        
        if (indiceBase < 0 || indiceSacrificio < 0)
            return;

        List<CardData> deck = GameManager.Gman.deckJogador;

        if (indiceBase >= deck.Count ||
            indiceSacrificio >= deck.Count ||
            indiceBase == indiceSacrificio)
            return;

        // Confere o saldo novamente por segurança
        if (GameManager.Run.gold < CustoAtual())
        {
            if (warningText != null)
            {
                warningText.text = "Ouro insuficiente!";
                warningText.gameObject.SetActive(true);
            }

            return;
        }

        CardData cartaBase = deck[indiceBase];
        CardData cartaSacrificada = deck[indiceSacrificio];

        // Cria uma cópia independente das cartas originais
        CardData novaCarta = CardFusionService.Fundir(
            cartaBase,
            cartaSacrificada
        );

        if (novaCarta == null)
            return;

        // Desconta o ouro após criar a carta com sucesso
        GameManager.Run.gold -= CustoAtual();

        // Remove as duas cartas selecionadas
        int maior = Mathf.Max(indiceBase, indiceSacrificio);
        int menor = Mathf.Min(indiceBase, indiceSacrificio);

        deck.RemoveAt(maior);
        deck.RemoveAt(menor);

        // Adiciona a nova carta fusionada
        deck.Insert(menor, novaCarta);

        Debug.Log(
            $"Fusão realizada: {novaCarta.name}. " +
            $"Custo: {CustoAtual()} ouro."
        );

        indiceBase = -1;
        indiceSacrificio = -1;
        
        fusionPanel.SetActive(false);
        OnFusaoConcluida?.Invoke();
    }

}
