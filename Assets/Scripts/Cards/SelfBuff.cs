using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/SelfBuff")]
public class SelfBuff : CardEffect
{
    [SerializeField] public DebuffEffect debuff;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        DebuffEffect d = debuff;
        usuario.AdicionarDebuff(d);
        
    }
}