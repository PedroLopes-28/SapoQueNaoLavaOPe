using System.Collections.Generic;
using Core;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    [SerializeField] private List<EventData> eventosPossiveis;
    [SerializeField] private EventVisual eventVisual;
    public EventData eventoEscolhido { get; private set; }
    private GameManager Gman;
    private bool eventoFinalizado = false;
    private bool executandoOpcao = false;
    private bool interacaoPendente = false;
    
    [SerializeField] private AudioSource musicaSource;

    private void Awake()
    {
        Gman = GameManager.Gman;
    }

    private void Start()
    {
        SortearEvento();
    }

    private void SortearEvento()
    {
        if (eventosPossiveis == null || eventosPossiveis.Count == 0)
        {
            return;
        }

        int indice = Random.Range(0, eventosPossiveis.Count);

        eventoEscolhido = eventosPossiveis[indice];
        
        
        TocarMusicaEvento();
        eventVisual.ExibirEvento(eventoEscolhido, this);
    }

    public void EscolherOpcao(OptionData opcao)
    {
        if (eventoFinalizado || opcao == null)
            return;

        if (eventoEscolhido == null ||
            !eventoEscolhido.opcoes.Contains(opcao))
            return;

        eventoFinalizado = true;

        // Executa a opção normalmente
        opcao.execute(Gman);

        // Só retorna ao mapa se a opção
        // não tiver iniciado uma interação.
        if (!interacaoPendente)
            FinalizarEvento();
    }
    public void IniciarInteracao()
    {
        interacaoPendente = true;
    }

    public void ConcluirInteracao()
    {
        if (!interacaoPendente)
            return;

        interacaoPendente = false;
        FinalizarEvento();
    }

    private void FinalizarEvento()
    {
        Gman.FinalizaNo(
            GameManager.Run.noAtual,
            GameManager.Run.HP,
            GameManager.Run.gold
        );
    }
    
    private void TocarMusicaEvento()
    {
        if (musicaSource == null)
            return;

        musicaSource.Stop();

        if (eventoEscolhido.musica == null)
            return;

        musicaSource.clip = eventoEscolhido.musica;
        musicaSource.loop = true;
        musicaSource.Play();
    }
}