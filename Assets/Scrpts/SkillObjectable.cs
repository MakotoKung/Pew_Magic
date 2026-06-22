using UnityEngine;
using UnityEngine.UI;

//skillData = catagory
[CreateAssetMenu(fileName= "SkillableObject" , menuName = "skillData/ActiveSkill")]
public class SkillObjectable : ScriptableObject
{
    public int skill_Id;
    public string skillName;
    public int damage;
    public int manaCost;
    public float cooldown;
    public float castSpeed; //=time for animation (Hand to target ) !!z.position
    public float castTime; //time for use skill
    public short Type; //0= hitscam , 1= projectile , 2= buff||Area
    public GameObject Prefab;
    public GameObject effectPrefab;
    public Sprite icon;

}
