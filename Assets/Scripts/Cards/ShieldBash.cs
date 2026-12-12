using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/ShieldBash")]
public class ShieldBash : CardEffect
{

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        
        alvo.ReceberDano(usuario.bloqueio);
    }
}