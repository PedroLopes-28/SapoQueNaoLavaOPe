using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Tela estilizada de derrota para batalhas comuns no mapa.</summary>
public class DefeatUI : MonoBehaviour
{
    [SerializeField] private GameObject defeatCanvas;
    [SerializeField] private string mensagem = "O pântano ficou em silêncio... mas toda jornada pode recomeçar.";
    private bool interfaceCriada;

    private void Start()
    {
        if (defeatCanvas != null) defeatCanvas.SetActive(false);
        CriarInterface();
    }

    public void MostraDefeat()
    {
        CriarInterface();
        if (defeatCanvas != null) defeatCanvas.SetActive(true);
    }

    public void escondeDefeat()
    {
        if (defeatCanvas != null) defeatCanvas.SetActive(false);
    }

    public void RetornaMenu()
    {
        if (GameManager.Gman != null) GameManager.Gman.NovaRun();
    }

    private void CriarInterface()
    {
        if (interfaceCriada || defeatCanvas == null) return;
        interfaceCriada = true;
        Transform root = defeatCanvas.transform;

        GameObject shade = CriarUI("Derrota_Shade", root);
        shade.AddComponent<Image>().color = new Color(.035f, .025f, .045f, .88f);
        Esticar(shade.GetComponent<RectTransform>());

        GameObject card = CriarUI("Derrota_Pergaminho", root);
        card.AddComponent<Image>().color = new Color(1f, .94f, .78f, 1f);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = cardRect.anchorMax = new Vector2(.5f, .5f);
        cardRect.sizeDelta = new Vector2(650, 390);

        GameObject trim = CriarUI("Moldura_Madeira", card.transform);
        trim.AddComponent<Image>().color = new Color(.28f, .13f, .075f, 1f);
        RectTransform trimRect = trim.GetComponent<RectTransform>();
        Esticar(trimRect);
        trimRect.offsetMin = new Vector2(-7, -7);
        trimRect.offsetMax = new Vector2(7, 7);
        trim.transform.SetAsFirstSibling();

        Texto(card.transform, "DERROTA", 48, new Color(1f, .88f, .55f, 1f), new Vector2(0, 115), new Vector2(580, 75), true);
        Texto(card.transform, "Sua aventura foi interrompida", 25, new Color(1f, .98f, .90f, 1f), new Vector2(0, 45), new Vector2(570, 48), true);
        Texto(card.transform, mensagem, 19, new Color(1f, .98f, .90f, 1f), new Vector2(0, -18), new Vector2(520, 65), false);

        GameObject divider = CriarUI("Divisor", card.transform);
        divider.AddComponent<Image>().color = new Color(.54f, .32f, .16f, .8f);
        RectTransform divRect = divider.GetComponent<RectTransform>();
        divRect.anchorMin = divRect.anchorMax = new Vector2(.5f, .5f);
        divRect.sizeDelta = new Vector2(300, 3);
        divRect.anchoredPosition = new Vector2(0, -72);

        Botao(card.transform, "RECOMEÇAR JORNADA", new Vector2(0, -135), new Vector2(310, 58), new Color(.12f, .29f, .08f), RetornaMenu);
        Texto(card.transform, "Não desista, sapo. O próximo salto pode ser o decisivo!", 14, new Color(1f, .98f, .90f, 1f), new Vector2(0, -190), new Vector2(560, 28), false);
    }

    private GameObject CriarUI(string nome, Transform parent)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        return go;
    }

    private void Esticar(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void Texto(Transform parent, string conteudo, float tamanho, Color cor, Vector2 pos, Vector2 dimensoes, bool bold)
    {
        GameObject go = CriarUI("Texto_" + conteudo, parent);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = dimensoes;
        rect.anchoredPosition = pos;
        TMP_Text text = go.AddComponent<TextMeshProUGUI>();
        text.text = conteudo;
        text.fontSize = tamanho;
        text.color = cor;
        text.outlineWidth = 0.28f;
        text.outlineColor = new Color(.10f, .045f, .018f, 1f);
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        text.raycastTarget = false;
    }

    private void Botao(Transform parent, string label, Vector2 pos, Vector2 size, Color cor, UnityEngine.Events.UnityAction acao)
    {
        GameObject go = CriarUI("Botao_" + label, parent);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = pos;
        Image image = go.AddComponent<Image>();
        image.color = cor;
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(acao);

        GameObject labelGo = CriarUI("Texto", go.transform);
        Esticar(labelGo.GetComponent<RectTransform>());
        TMP_Text text = labelGo.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 20;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.outlineWidth = 0.22f;
        text.outlineColor = new Color(.06f, .035f, .015f, 1f);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
    }
}
