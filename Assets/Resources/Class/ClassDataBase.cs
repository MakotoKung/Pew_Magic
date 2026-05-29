using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ClassDataBase", menuName = "Class/classList")]
public class ClassDataBase : ScriptableObject
{
    public List<ClassScriptableObject> classList;

    public ClassScriptableObject GetClassSkillByID(int id)
    {
        foreach (ClassScriptableObject CLASS in classList)
        {
            if (CLASS.id == id)
            {
                return CLASS;
            }
        }

        return null;
    }
    
}
