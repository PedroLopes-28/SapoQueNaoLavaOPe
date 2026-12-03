
using System.Collections;
using Core;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Options/FusaoOption")]
public class FusaoOption : OptionData
{
    [Header("Interface de fusão")]
    [SerializeField] private FusionPanelUI fusionPanelPrefab;

    public override void execute(GameManager manager)
    {
        EventManager eventManager =
            FindFirstObjectByType<EventManager>();

        if (eventManager == null)
        {
            Debug.LogError("EventManager não encontrado!");
            return;
        }

        if (fusionPanelPrefab == null)
        {
            Debug.LogError("Prefab de fusão não configurado!");
            return;
        }

        // Impede uma fusão impossível
        if (manager.deckJogador.Count < 2)
        {
            Debug.LogWarning(
                "Não existem cartas suficientes para a fusão."
            );

            return;
        }

        // Procura o Canvas da cena de evento
        Canvas canvas = FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.LogError("Canvas não encontrado!");
            return;
        }

        
        eventManager.IniciarInteracao();

        // Cria a interface dentro do Canvas
        FusionPanelUI painel = Instantiate(
            fusionPanelPrefab,
            canvas.transform
        );
        fusionPanelPrefab.permitirFechar = false;

        // Configura a fusão como obrigatória e gratuita
        painel.ConfigurarModo(
            FusionPanelUI.ModoFusao.EventoObrigatorio
        );

        // Aguarda a inicialização do Prefab
        eventManager.StartCoroutine(
            AbrirFusao(painel, eventManager)
        );
    }

    private IEnumerator AbrirFusao(
        FusionPanelUI painel,
        EventManager eventManager)
    {
        yield return null;

        if (painel == null || eventManager == null)
            yield break;

        System.Action aoConcluir = null;

        aoConcluir = () =>
        {
            painel.OnFusaoConcluida -= aoConcluir;

            Debug.Log("Fusão do evento concluída!");

    
            eventManager.ConcluirInteracao();
        };

        painel.OnFusaoConcluida += aoConcluir;

        // Exibe o painel para o jogador
        painel.AbrirPainel();
    }
}
