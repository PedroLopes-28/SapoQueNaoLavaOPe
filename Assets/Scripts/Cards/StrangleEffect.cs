using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/Strangle")]
public class Strangleffect : CardEffect
{
    public int quantidade = 3;

    [Header("Cores")]
    [SerializeField] private Color corInicial = Color.white;
    [SerializeField] private Color corFinal = Color.red;
    [SerializeField] private int danoMaximoCor = 24;

    private int danoAtual = -1;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        if (danoAtual < 0)
        {
            danoAtual = quantidade;
            cor = corInicial;
        }

        alvo.ReceberDano(danoAtual);

 
        danoAtual *= 2;

        
        float progresso = Mathf.InverseLerp(
            quantidade,
            danoMaximoCor,
            danoAtual
        );

        cor = Color.Lerp(
            corInicial,
            corFinal,
            progresso
        );

        if (danoAtual >= 24)
        {
            this.action = "ESFREGAR";
        }
        else if (danoAtual >= 25)
        {
            this.action = "PURIFICAR" ;
        }

        {
            this.action = "ENSABOAR";
        }
    }
    
    public void Reiniciar()
    {
        danoAtual = quantidade;
        cor = corInicial;
    }
}