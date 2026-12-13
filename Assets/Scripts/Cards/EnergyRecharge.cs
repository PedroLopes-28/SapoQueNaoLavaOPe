using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/Energy")]
public class EnergyRecharge : CardEffect
{
    public int quantidade;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {

        battle.VelocidadeAtual += quantidade;
    }
}