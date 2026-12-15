using UnityEngine;
using UnityEngine.SceneManagement;
using Core;

public class ReiniciarJogo : MonoBehaviour
{
    public void Reiniciar()
    {
        GameManager.Gman.NovaRun();
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }
}
