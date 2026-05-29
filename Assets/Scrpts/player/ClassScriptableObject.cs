using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Class/className")]
public class ClassScriptableObject : ScriptableObject
{
    public int id;
    public string className;
    public List<SkillObjectable> skill;

}
