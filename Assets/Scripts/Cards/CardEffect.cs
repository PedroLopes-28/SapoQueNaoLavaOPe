using UnityEngine;

public abstract class CardEffect : ScriptableObject
{
    public Color cor;
    public string action;
    public abstract void execute(BattleManager battle, BattleUnit usuario, BattleUnit alvo);

}
