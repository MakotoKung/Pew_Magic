using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;
using FishNet.Transporting.Tugboat;
using FishNet.Transporting;
using FishNet.Connection;
using TMPro;

public class Player_Move : NetworkBehaviour
{
    public float moveSpeed = 5f;             // ความเร็วในการเคลื่อนที่
    public float mouseSensitivity = 2f;      // ความไวของเมาส์
    public float gravity = -9.81f;           // แรงโน้มถ่วง
    public float jumpHeight = 1.5f;          // ความสูงของการกระโดด
    private CharacterController controller;
    public Camera cam;
    /*Make UIManager In player*/    
    public TextMeshProUGUI NameText;
    public TextMeshProUGUI NameClass;
    public readonly SyncVar<string> _playerName = new();
    public readonly SyncVar<string> _ClassName = new();
    private Transform playerCamera;
    private float cameraPitch = 0f;
    private Vector3 velocity;
    private bool isGrounded;
    private bool ClassPanel = false;
    private Transform canvas;
    private Transform panel;
    //public string ClassName;
    private Class scriptClass;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        canvas = GameObject.Find("Select_Classs").transform;
        panel = canvas.Find("Class");
        scriptClass = panel.GetComponent<Class>();
        
        
        if (panel != null)
        {
            panel.gameObject.SetActive(false);
        }
        if (NameText.text != null)
        {
            NameText.text = _playerName.Value;
        }
        
        
        // ล็อกเมาส์ไว้ตรงกลางหน้าจอ
    }

    void Update()
    {
        
        //Debug.Log("name = " + _ClassName.Value); 0/ perfect for check classname save
        //-----------------------------
        


        if (!IsOwner)
        {
            cam.gameObject.SetActive(false);

        }
        if (IsOwner)
        {
            
            Move();
            LookAround();
            cam.gameObject.SetActive(true);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            //Debug.Log("Name : " + NameText.text + ",playername = " + _playerName);
            if (Camera.main != null && NameText != null)
            {
                NameText.transform.LookAt(Camera.main.transform);
                //NameText.transform.Rotate(0, 180, 0);
            }
            if (Input.GetKeyDown(KeyCode.J) && ClassPanel == false)
            {
                
                panel.gameObject.SetActive(true);
                ClassPanel = true;

                //Set show cursor = true
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

            }
            else if (Input.GetKeyDown(KeyCode.J) && ClassPanel == true || Input.GetKeyDown(KeyCode.Escape) && ClassPanel == true)
            {
                panel.gameObject.SetActive(false);
                ClassPanel = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                ClasstoServer(scriptClass.name);


            }
            

            //SetClassName On above player

        }


    }
    


    void Move()
    {
        // เช็คว่าตัวละครอยู่บนพื้นไหม
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // รับค่าการกดปุ่ม W A S D
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        //controller.Move(move * moveSpeed * Time.deltaTime); //ให้ Client เคลื่อนที่
        Vector3 NewPos = move * moveSpeed * Time.deltaTime;
        PositonToServer(NewPos);



        // กระโดด
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // แรงโน้มถ่วง
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);


    }


    void LookAround()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f); // จำกัดมุมกล้อง

        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        //transform.Rotate(Vector3.up * mouseX);
        Vector3 Camera = Vector3.up * mouseX;
        if(ClassPanel == false)
        {
            CamtoServer(Camera);
        }
        

    }
    

    [ServerRpc]
    void PositonToServer(Vector3 pos)
    {
        //controller.Move(pos);
        PositionToClient(pos);
    }

    [ObserversRpc]
    void PositionToClient(Vector3 pos)
    {
        controller.Move(pos);

    }

    [ServerRpc]
    void CamtoServer(Vector3 cam)
    {
        transform.Rotate(cam);
        CamtoClient(cam);
    }

    [ObserversRpc]
    void CamtoClient(Vector3 cam)
    {

        transform.Rotate(cam);

    }

    [ServerRpc]
    void ClasstoServer(string name)
    {
        _ClassName.Value = name;
        ClasstoClient(_ClassName.Value);
        if (IsHost)
        {
            NameClass.text = name;
        }


    }
    [ObserversRpc]
    void ClasstoClient(string name) {

        //_ClassName.Value = name;
        NameClass.text = name;
        

    }
    

}