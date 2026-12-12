using System;
using Core;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Options/CuraOption")]
public class CuraOption : OptionData
{
    [SerializeField] private int vida;
    public override void execute(GameManager manager)
    {
        GameManager.Run.HP += vida;
        if (GameManager.Run.HP > GameManager.Run.MaxHP)
        {
            GameManager.Run.HP = GameManager.Run.MaxHP;
        }
    }
}