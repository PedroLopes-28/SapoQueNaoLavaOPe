using Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controla as telas finais da run (vitória ou derrota).
/// Coloque este componente em um objeto da cena final e associe
/// os textos e botões pelo Inspector.
/// </summary>
public class EndGameScreen : MonoBehaviour
{
    [Header("Configuração da tela")]
    [SerializeField] private TMP_Text tituloText;
    [SerializeField] private TMP_Text mensagemText;
    [SerializeField] private Button reiniciarButton;
    [SerializeField] private Button menuButton;

    [Header("Textos")]
    [SerializeField] private string tituloVitoria = "VITÓRIA!";
    [SerializeField] private string mensagemVitoria = "Você venceu o chefe e concluiu sua jornada!";
    [SerializeField] private string tituloDerrota = "FIM DE JOGO";
    [SerializeField] private string mensagemDerrota = "Sua jornada chegou ao fim. Tente novamente!";

    [Header("Tipo da tela")]
    [SerializeField] private bool telaDeVitoria = true;

    private void Start()
    {
        AtualizarTextos();

        if (reiniciarButton != null)
            reiniciarButton.onClick.AddListener(ReiniciarRun);

        if (menuButton != null)
            menuButton.onClick.AddListener(VoltarAoMenu);
    }

    private void OnDestroy()
    {
        if (reiniciarButton != null)
            reiniciarButton.onClick.RemoveListener(ReiniciarRun);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(VoltarAoMenu);
    }

    public void ConfigurarVitoria()
    {
        telaDeVitoria = true;
        AtualizarTextos();
    }

    public void ConfigurarDerrota()
    {
        telaDeVitoria = false;
        AtualizarTextos();
    }

    private void AtualizarTextos()
    {
        if (tituloText != null)
            tituloText.text = telaDeVitoria ? tituloVitoria : tituloDerrota;

        if (mensagemText != null)
            mensagemText.text = telaDeVitoria ? mensagemVitoria : mensagemDerrota;
    }

    public void ReiniciarRun()
    {
        if (GameManager.Gman != null)
            GameManager.Gman.NovaRun();
        else
            SceneManager.LoadScene("Map", LoadSceneMode.Single);
    }

    public void VoltarAoMenu()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }
}
