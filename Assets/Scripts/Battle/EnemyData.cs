using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Inimigo", menuName = "Inimigo/EnemyData")]
public class EnemyData : ScriptableObject
{

    public string id;
    public string name;
    public int HP;
    public int maxHP;
    
    
    public Sprite sprite;
    public RuntimeAnimatorController animatorController;
    
    [SerializeField] public List<CardEffect> actions;

}
    

