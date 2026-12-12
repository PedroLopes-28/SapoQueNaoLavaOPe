using System;
using Core;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Options/CuraReduz")]
public class CuraReduz : OptionData
{
    [SerializeField] private int vida;
    [SerializeField] private int reduz;
    public override void execute(GameManager manager)
    {
        GameManager.Run.MaxHP -= reduz;
        GameManager.Run.HP += vida;
        if (GameManager.Run.HP > GameManager.Run.MaxHP)
        {
            GameManager.Run.HP = GameManager.Run.MaxHP;
        }
    }
}