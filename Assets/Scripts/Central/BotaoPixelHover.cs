using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Dá um "respiro" nos botões das telas finais: cresce ao passar o mouse
/// e encolhe um pouco ao clicar. Funciona mesmo com Time.timeScale = 0.
/// </summary>
public class BotaoPixelHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float escalaHover = 1.06f;
    [SerializeField] private float escalaClique = 0.94f;

    private Vector3 escalaBase = Vector3.one;
    private float alvo = 1f;
    private bool dentro;

    private void Awake()
    {
        escalaBase = transform.localScale;
    }

    private void OnDisable()
    {
        dentro = false;
        alvo = 1f;
        transform.localScale = escalaBase;
    }

    public void OnPointerEnter(PointerEventData e) { dentro = true;  alvo = escalaHover; }
    public void OnPointerExit(PointerEventData e)  { dentro = false; alvo = 1f; }
    public void OnPointerDown(PointerEventData e)  { alvo = escalaClique; }
    public void OnPointerUp(PointerEventData e)    { alvo = dentro ? escalaHover : 1f; }

    private void Update()
    {
        float k = 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, escalaBase * alvo, k);
    }
}
