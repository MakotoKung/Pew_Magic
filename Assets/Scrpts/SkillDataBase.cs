using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Database/Skill Database")]
public class SkillDatabase : ScriptableObject
{
    public List<SkillObjectable> skills;

    public SkillObjectable GetSkillByID(int id)
    {
        foreach (SkillObjectable skill in skills)
        {
            if (skill.skill_Id == id)
            {
                return skill;
            }
        }

        return null;
    }
}