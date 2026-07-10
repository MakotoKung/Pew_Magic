using UnityEngine;

[CreateAssetMenu(fileName = "statusEffect", menuName = "StatusEffect/NewstatusEffect")]
public class statusEffect : ScriptableObject
{
    //What is status have it;
    /*
     1.Name;
     2.Duration; unit is  'second'
     3.Damage/Heal;
     4.Stack
     5.Type buff debuff // better than nothing;
     */

    public string statusName;
    public int status_ID;
    public float duration;
    public int damage;
    public int stack;
    
    
}
