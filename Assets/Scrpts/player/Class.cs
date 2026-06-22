using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;
using System.Collections.Generic;

public class Class : NetworkBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string name;
    public ClassScriptableObject classScriptableObject;
    [SerializeField] Image slot1;
    [SerializeField] Image slot2;
    [SerializeField] Image slot3;
    [SerializeField] Image slot4;
    //กลับมาทำเลือกClass แล้วGet ไฟล์ ScriptableObject มาใส่ในตัวแปรนี้เพื่อเอาไปใช้ต่อ อิงจากCopilot ได้เลย

    /* List bug 
     1.cliet can't load resource from client  but can load in server
     2.When can laod resource position of skill can not update on client  
    Suscess 
     */
    [ServerRpc]
    public void Click(int id)
    {
        Debug.Log("ปุ่มที่กดคือ: " + id);

        // แยกการทำงานตามปุ่ม
        switch (id)
        {
            case 0:
                Debug.Log("Class : Alchemy");
                name = "Alchemy";
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Alchemy");
                UpdateClassToClient("Alchemy");
                LoadClassSkillIcon();

                break;
            case 1:
                Debug.Log("Class : Aegis Warden");
                name = "Aegis Warden";
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Aegiswarden");
                UpdateClassToClient("Aegis Warden");
                break;
            case 2:
                Debug.Log("Class : BloodCaster");
                name = "BloodCaster";
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/BloodCaster");
                UpdateClassToClient("BloodCaster");
                break;
            case 3:
                Debug.Log("Class : Wizard");
                name = "Wizard";
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Wizard");
                UpdateClassToClient("Wizard");
                break;

        }
    }

    [ObserversRpc]
    public void UpdateClassToClient(string className)
    {
        name = className;
        classScriptableObject = Resources.Load<ClassScriptableObject>("Class/" + className);
    }

    [ObserversRpc]
    private void LoadClassSkillIcon()
    {
        if(classScriptableObject == null) return;
        slot1.sprite = classScriptableObject.skill[0].icon;
        slot2.sprite = classScriptableObject.skill[1].icon;
        slot3.sprite = classScriptableObject.skill[2].icon;
        slot4.sprite = classScriptableObject.skill[3].icon;
    }


}
