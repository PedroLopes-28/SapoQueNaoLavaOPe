using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/DamageHurt")]
public class DamageHurtEffect : CardEffect
{
    public int quantidadeDano;
    public int quantidadeVida;

    public override void execute(
        BattleManager battle,
        BattleUnit usuario,
        BattleUnit alvo
    )
    {
        if (usuario.vidaAtual <= quantidadeDano)
        {
            alvo.ReceberDano(quantidadeDano/2);
        }
        else
        {
            alvo.ReceberDano(quantidadeDano);
            usuario.ReceberDano(quantidadeVida);
        }
    }
}