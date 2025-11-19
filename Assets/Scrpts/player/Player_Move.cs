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
    protected CharacterController controller;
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
    private Skill skill;
    private bool handHold = false;
    private int number = -1;
    public float skillSpeed = 10.0f;
    int timer = 0;
    bool a =false ;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        //Find Script Class from another object to get variable in site
        canvas = GameObject.Find("Select_Classs").transform;
        panel = canvas.Find("Class");
        scriptClass = panel.GetComponent<Class>(); //รับค่าของObject นั้นจากScript Class
        skill = GetComponent<Skill>();
        

        if (panel != null)
        {
            panel.gameObject.SetActive(false);
        }
        if (NameText.text != null)
        {
            NameText.text = _playerName.Value;
        }
        

    }

    void Update()
    {

        //Debug.Log("name = " + _ClassName.Value); 0/ perfect for check classname save
        //-----------------------------

        //ShootCube && have Frame Animation    
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            //Time.deltaTime = 0.016
            a = true;
            
        }
        //0.96 = timer  * Time.deltaTime = 60fps
        else if (a && timer * Time.deltaTime != 0.96f && handHold )
        {
            Transform child = transform.Find("Cube(Clone)");
            child.position += transform.forward * skillSpeed * Time.deltaTime;
            timer += 1;
            if(timer == 60)
            {
                Destroy(child.gameObject);
                handHold = false;
                number = -1;
                timer = 0;
                a = false; 
            }
        }
        


        if (!IsOwner)
        {
            cam.gameObject.SetActive(false);
        }
        
        if (IsOwner )
        {
            cam.gameObject.SetActive(true);


            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            bool jump = Input.GetButtonDown("Jump");
            ProcessMovementInput(x, z, jump);

            LookAround();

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
            //SetClassName On above player
            else if (Input.GetKeyDown(KeyCode.J) && ClassPanel == true || Input.GetKeyDown(KeyCode.Escape) && ClassPanel == true)
            {
                panel.gameObject.SetActive(false);
                ClassPanel = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                ClasstoServer(scriptClass.name);


            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                //transform.position = Position object (x,z) only 
                skill.fireBall(transform.position + transform.forward * 3.2f);
                handHold = true;
                number = -1; // defualt =0 

                
            }
            if (handHold && Input.GetKeyDown(KeyCode.Mouse0))
            {
                switch (number)
                {
                    case 0:
                        //pew pew cube
                        Transform child = transform.Find("Cube(Clone)");
                        child.position +=  transform.forward * skillSpeed * Time.deltaTime;
                        Debug.Log($"Position {child.position} + {transform.forward * skillSpeed * Time.deltaTime}");
                        timer += 1;
                        
                        //skill.SendSkillToServer(number);
                        break;
                }
            }
            if (Input.GetKeyDown(KeyCode.Alpha0)){
                Destroy(transform.Find("Cube(Clone)").gameObject);
                handHold = false;
                number = -1;
                timer = 0;
                a = false;
            }
            
            
            

        }
    }
    void test(bool a )
    {
        Transform child = transform.Find("Cube(Clone)");
        if (a)
        {
            if (timer != 24)
            {
                child.position += transform.forward * 20f * Time.deltaTime;
                timer += 1;
            }
            else { Destroy(child.gameObject); }
            //child.position += transform.forward * 20f * Time.deltaTime;
        }
    }
    
    void ProcessMovementInput(float x,float z, bool y)
    {
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);
        
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        if(y == true && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        PositionToServer(transform.position);

    }
    /*
    void Move()
    {
        // เช็คว่าตัวละครอยู่บนพื้นไหม
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

      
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
    */
    
    void LookAround()
    {
        if (!IsOwner) return;


        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f); // จำกัดมุมกล้อง

        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        Vector3 cam = Vector3.up * mouseX;

        transform.Rotate(cam);
       
        
        if(ClassPanel == false)
        {
            CamtoServer(cam);
        }
    }

    //go down Server&Clinet function
    [ServerRpc]
    void PositionToServer(Vector3 pos)
    {
        transform.position = pos;
    }

    [ObserversRpc(BufferLast = true)]
    void PositionToClient(Vector3 pos)
    { 
        if (IsOwner) return; //don't override owner movement
        
        controller.enabled = false;
        transform.position = pos;
        controller.enabled = true;

    }

    [ServerRpc]
    void CamtoServer(Vector3 cam)
    {
        transform.Rotate(cam);
        CamtoClient(cam);
    }

    [ObserversRpc(BufferLast = true)]
    void CamtoClient(Vector3 cam)
    {
        if (IsOwner) return;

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