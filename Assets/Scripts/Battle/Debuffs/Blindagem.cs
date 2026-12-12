using UnityEngine;

[CreateAssetMenu(menuName = "Debuffs/Blindagem")]
public class ArmorEffect : DebuffEffect
{
    public int bloqueio;

    public override void Aplicar(BattleUnit unidade)
    {
        
        unidade.GanharBloqueio(bloqueio);
        this.duracao--;
        this.bloqueio = duracao;
    }
}