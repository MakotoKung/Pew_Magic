using UnityEngine;
using UnityEngine.UI;

    public class Class : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        public string name;
        public ClassScriptableObject classScriptableObject;
    //กลับมาทำเลือกClass แล้วGet ไฟล์ ScriptableObject มาใส่ในตัวแปรนี้เพื่อเอาไปใช้ต่อ อิงจากCopilot ได้เลย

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
                    Debug.Log("Class skill " + classScriptableObject.skill[0]);

                break;
                case 1:
                    Debug.Log("Class : Aegis Warden");
                    name = "Aegis Warden";
                    classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Aegiswarden");
                break;
                case 2:
                    Debug.Log("Class : BloodCaster");
                    name = "BloodCaster";
                    classScriptableObject = Resources.Load<ClassScriptableObject>("Class/BloodCaster");
                break;
                case 3:
                    Debug.Log("Class : Wizard");
                    name = "Wizard";
                    classScriptableObject = Resources.Load<ClassScriptableObject>("Class/Wizard");
                break;
                
            }
        }
    }
