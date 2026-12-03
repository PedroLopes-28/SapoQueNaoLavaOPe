using System;
using Core;
using UnityEngine;

[CreateAssetMenu(menuName = "Events/Options/DanoOuro")]
public class DanoOuro : OptionData
{
    [SerializeField] private int ouro;
    [SerializeField] private int reduz;
    public override void execute(GameManager manager)
    {
      GameManager.Run.gold+=ouro;
      GameManager.Run.MaxHP-=reduz;
      if (GameManager.Run.HP > GameManager.Run.MaxHP)
      {
          GameManager.Run.HP = GameManager.Run.MaxHP;
      }
    }
}