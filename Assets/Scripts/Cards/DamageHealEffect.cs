using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/DamageHeal")]
public class DamageHealEffect : CardEffect
{
    public int quantidadeDano;
    public int quantidadeVida;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        
        alvo.ReceberDano(quantidadeDano);
        usuario.CuraVida(quantidadeVida);
    }
}