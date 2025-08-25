using UnityEngine;
using UnityEngine.UI;

    public class Class : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        public string name;

        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {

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

                    break;
                case 1:
                    Debug.Log("Class : Aegis Warden");
                    name = "Aegis Warden";
                    break;
                case 2:
                    Debug.Log("Class : BloodCaster");
                    name = "BloodCaster";
                    break;
                case 3:
                    Debug.Log("Class : Wizard");
                    name = "Wizard";
                    break;
                case 4:
                Debug.Log("ClickTest");
                    break;
            }
        }
    }
