using Core;
using UnityEngine;

public class DefeatUI : MonoBehaviour
{
    [Header("Painel de Derrota")]
    [SerializeField] private GameObject defeatCanvas;

    private void Start()
    {
        escondeDefeat();
    }

    public void MostraDefeat()
    {
        if (defeatCanvas == null)
        {
            Debug.LogError("Painel de derrota não configurado!");
            return;
        }

        defeatCanvas.SetActive(true);
    }

    public void escondeDefeat()
    {
        if (defeatCanvas != null)
            defeatCanvas.SetActive(false);
    }

    public void RetornaMenu()
    {
        if (GameManager.Gman != null)
            GameManager.Gman.NovaRun2();
    }
}