using Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Aplica às cenas finais o mesmo visual de pergaminho/madeira da tela de batalha.</summary>
[DisallowMultipleComponent]
public class EndGameCanvasStyle : MonoBehaviour
{
    [SerializeField] private bool victory;
    private bool built;

    private void Start()
    {
        victory = SceneManager.GetActiveScene().name == "Victory";
        Build();
    }

    private void Build()
    {
        if (built) return;
        built = true;

        // Os objetos antigos das cenas finais são preservados no projeto, mas ocultados
        // para não sobrepor a nova interface.
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(false);

        GameObject shade = Create("End_Shade", transform);
        shade.AddComponent<Image>().color = new Color(.035f, .025f, .045f, .91f);
        Stretch(shade.GetComponent<RectTransform>());

        GameObject card = Create("End_Pergaminho", transform);
        card.AddComponent<Image>().color = new Color(1f, .94f, .78f, 1f);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        Center(cardRect, new Vector2(690, 440));

        GameObject border = Create("Moldura_Madeira", card.transform);
        border.AddComponent<Image>().color = new Color(.28f, .13f, .075f, 1f);
        RectTransform borderRect = border.GetComponent<RectTransform>();
        Stretch(borderRect);
        borderRect.offsetMin = new Vector2(-8, -8);
        borderRect.offsetMax = new Vector2(8, 8);
        border.transform.SetAsFirstSibling();

        Color titleColor = new Color(1f, .91f, .58f, 1f);
        Text(card.transform, victory ? "VITÓRIA!" : "DERROTA", 54, titleColor,
            new Vector2(0, 135), new Vector2(620, 82), true);
        Text(card.transform, victory ? "Você venceu esta jornada!" : "Sua aventura foi interrompida",
            27, new Color(1f, .98f, .88f, 1f), new Vector2(0, 55), new Vector2(620, 55), true);
        Text(card.transform, victory
            ? "O pântano celebra sua conquista. Uma nova aventura espera por você!"
            : "O pântano ficou em silêncio... mas toda jornada pode recomeçar.",
            20, new Color(1f, .98f, .90f, 1f), new Vector2(0, -18), new Vector2(570, 75), false);

        GameObject divider = Create("Divisor", card.transform);
        divider.AddComponent<Image>().color = new Color(.54f, .32f, .16f, .8f);
        RectTransform divRect = divider.GetComponent<RectTransform>();
        Center(divRect, new Vector2(340, 3));
        divRect.anchoredPosition = new Vector2(0, -85);

        Button(card.transform, "JOGAR NOVAMENTE", new Vector2(0, -150), new Vector2(330, 62),
            new Color(.12f, .29f, .08f), Restart);
        Button(card.transform, "VOLTAR AO MENU", new Vector2(0, -225), new Vector2(270, 48),
            new Color(.27f, .12f, .055f), Menu);
    }

    private GameObject Create(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        return go;
    }

    private void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private void Center(RectTransform rt, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f);
        rt.pivot = new Vector2(.5f, .5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
    }

    private void Text(Transform parent, string value, float size, Color color,
        Vector2 position, Vector2 dimensions, bool bold)
    {
        GameObject go = Create("Texto_" + value, parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        Center(rt, dimensions);
        rt.anchoredPosition = position;
        TMP_Text text = go.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.outlineWidth = 0.28f;
        text.outlineColor = new Color(.10f, .045f, .018f, 1f);
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.fontStyle = FontStyles.Bold;
        text.fontWeight = FontWeight.Bold;
        text.outlineWidth = 0.28f;
        text.outlineColor = new Color(.10f, .045f, .018f, 1f);
        text.raycastTarget = false;
    }

    private void Button(Transform parent, string label, Vector2 position, Vector2 dimensions,
        Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject go = Create("Botao_" + label, parent);
        RectTransform rt = go.GetComponent<RectTransform>();
        Center(rt, dimensions);
        rt.anchoredPosition = position;
        Image image = go.AddComponent<Image>();
        image.color = color;
        UnityEngine.UI.Button button = go.AddComponent<UnityEngine.UI.Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        GameObject labelGo = Create("Texto", go.transform);
        Stretch(labelGo.GetComponent<RectTransform>());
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

    private void Restart()
    {
        if (GameManager.Gman != null) GameManager.Gman.NovaRun();
        else SceneManager.LoadScene("Map", LoadSceneMode.Single);
    }

    private void Menu() => SceneManager.LoadScene("Menu", LoadSceneMode.Single);
}
