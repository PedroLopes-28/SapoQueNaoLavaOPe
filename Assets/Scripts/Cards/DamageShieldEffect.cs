using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/DamageShield")]
public class DamageShieldEffect : CardEffect
{
    public int quantidadeDano;
    public int quantidadeEscudo;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        usuario.GanharBloqueio(quantidadeEscudo);
        alvo.ReceberDano(quantidadeDano);
    }
}