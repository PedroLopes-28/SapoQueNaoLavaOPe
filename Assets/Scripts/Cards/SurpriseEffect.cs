using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/Surprise")]
public class SurpriseEffect : CardEffect
{
    [SerializeField] public DebuffEffect debuff;
    [SerializeField] private int qtd;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        usuario.GanharBloqueio(qtd);
        DebuffEffect d = debuff;
        alvo.AdicionarDebuff(d);
        
    }
}