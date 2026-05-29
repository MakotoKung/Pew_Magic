using UnityEngine;

//skillData = catagory
[CreateAssetMenu(fileName= "SkillableObject" , menuName = "skillData/ActiveSkill")]
public class SkillObjectable : ScriptableObject
{
    public int skill_Id;
    public string skillName;
    public float damage;
    public int manaCost;
    public float cooldown;
    public float castSpeed; 
    public GameObject Prefab;

}
