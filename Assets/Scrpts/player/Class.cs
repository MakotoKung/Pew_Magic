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
    private int idClass;
    public Image slot1;
    public Image slot2;
    public Image slot3;
    public Image slot4;
    //กลับมาทำเลือกClass แล้วGet ไฟล์ ScriptableObject มาใส่ในตัวแปรนี้เพื่อเอาไปใช้ต่อ อิงจากCopilot ได้เลย

    /* List bug 
     1.cliet can't load resource from client  but can load in server
     2.When can laod resource position of skill can not update on client  
    Suscess 
     */
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!IsOwner)
        {
            slot1.gameObject.SetActive(false);
            slot2.gameObject.SetActive(false);
            slot3.gameObject.SetActive(false);
            slot4.gameObject.SetActive(false);
        }
    }

    public void Click(int id)
    {
        Debug.Log("ปุ่มที่กดคือ: " + id);

        // แยกการทำงานตามปุ่ม
        switch (id)
        {
            case 0:
                Debug.Log("Class : Alchemy");
                name = "Alchemy";
                idClass = 0;
                //classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Alchemy");
                UpdateClassToClient("Alchemy");
                
                break;
            case 1:
                Debug.Log("Class : Aegis Warden");
                name = "Aegis Warden";
                idClass = 1;
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Aegiswarden");
                UpdateClassToClient("Aegis Warden");
                break;
            case 2:
                Debug.Log("Class : BloodCaster");
                name = "BloodCaster";
                idClass = 2;
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/BloodCaster");
                UpdateClassToClient("BloodCaster");
                break;
            case 3:
                Debug.Log("Class : Wizard");
                name = "Wizard";
                idClass = 3;
                classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Wizard");
                UpdateClassToClient("Wizard");
                break;

        }
        


    }

    [ServerRpc]
    public void UpdateClassToClient(string className)
    {
        //name = className;
        classScriptableObject = Resources.Load<ClassScriptableObject>("Class/" + className);
        Class2Client(className);
        

    }
    [ObserversRpc]
    private void Class2Client(string className)
    {
        name = className;
        classScriptableObject = Resources.Load<ClassScriptableObject>("Class/" + className);
        loadImage(classScriptableObject);

    }

    private void loadImage(ClassScriptableObject classSO)
    {
        
        if (classSO == null) return;
        slot1.sprite = classSO.skill[0].icon;
        slot2.sprite = classSO.skill[1].icon;
        slot3.sprite = classSO.skill[2].icon;
        slot4.sprite = classSO.skill[3].icon;

        //slot1.color = new Color32(70, 67, 67, 255); Change color for image
        
    }

    

    
        



}
