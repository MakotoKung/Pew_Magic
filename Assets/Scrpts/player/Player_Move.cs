using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;
using FishNet.Transporting.Tugboat;
using FishNet.Transporting;
using FishNet.Connection;
using TMPro;
using System.Linq;

public class Player_Move : NetworkBehaviour
{
    public float moveSpeed = 5.5f;             // ความเร็วในการเคลื่อนที่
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
    [SerializeField] private GameObject panel;

    //public string ClassName;
    public Class scriptClass;

    private Skill skill;
    public bool handHold = false;
    public int skillID;
    public float skillSpeed = 10.0f;
    [SerializeField]
    public int maxHp = 100; //For Hp another class maybe has a different maxHp
    public readonly SyncVar<int> HP = new();
    [SerializeField] private RectTransform staminaBar; //อยากเข้าถึงก็ใช้ [SerializeField] ลากใส่ได้เลยเข้าถึงได้ง่ายกว่า
    //Ex. Stamina.color = Color.green; //เปลี่ยนสีของ Stamina เป็นสีเขียว
    public float maxStamina = 120;
    public Vector3 point;
    public controlStatus controlStatus;


    public override void OnStartServer()
    {
        HP.Value = maxHp;
        
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = cam.transform;
        Cursor.lockState = CursorLockMode.Locked;
        //Find Script Class from another object to get variable in site
        //canvas = GameObject.Find("Select_Classs").transform; //
        scriptClass = panel.GetComponentInChildren<Class>(); //รับค่าของObject นั้นจากScript Class
        controlStatus = GetComponent<controlStatus>();
        skill = GetComponent<Skill>();
        staminaBar.offsetMax = new Vector2(10, 0.5f);
        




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
        /*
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
        */
        Debug.Log("handHold = " + handHold + "Player" + this);


        if (!IsOwner)
        {
            cam.gameObject.SetActive(false);
            return;
        }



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
            bool esc = true;
            if (esc)
            {
                esc = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
        //Debug.Log("Name : " + NameText.text + ",playername = " + _playerName);
        if (Camera.main != null && NameText != null)
        {
            NameText.transform.LookAt(Camera.main.transform);
            //NameText.transform.Rotate(0, 180, 0);
        }
        if (Input.GetKeyDown(KeyCode.J) && ClassPanel == false)
        {

            panel.gameObject.SetActive(true); //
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
            skill.castSkill(0, transform.position + transform.forward * 4.3f);

        }
        
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            skill.castSkill(1, transform.position + transform.forward * 4.3f);
            if (scriptClass.classScriptableObject.name == "BloodCaster")
            {
                handHold = false;
                point = transform.position;
            }

        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            //transform.position = Position object (x,z) only 
            if (scriptClass.classScriptableObject.name == "BloodCaster")
            {
                controlStatus.BC_Recieve("bloodsite", this);
                handHold = false;
            }
            else
            {
                skill.castSkill(2, transform.position + transform.forward * 4.3f);
            }
            


        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {

            
            if(scriptClass.classScriptableObject.name == "BloodCaster")
            {
                //Cast skill All control But when want use only cooldown can't do it;
                skill.castSkill(3, transform.position + transform.forward * 0.1f);
                controlStatus.BC_lord("bloodLord", this);
                SethandHold(false);
                Debug.Log($"moveSpeed: {moveSpeed} ,maxStamina: {maxStamina}");
            }
            else { skill.castSkill(3, transform.position + transform.forward * 4.3f); }


        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            handHold = false;
            if (point == null) { return; }
            Debug.Log("point is " + point);
            transform.position = point;

        }
        if (Input.GetKeyDown(KeyCode.F) && scriptClass.classScriptableObject.name == "BloodCaster")
        {
            handHold = false;
            HP.Value += 50;
            
        }

        //L245 , 266
        //scriptClass.classScriptableObject.skill[0].Use(transform.position + transform.forward * 2.8f);


        //Make Shoot form type of skill.type Ex. projectile , hit scan
        if (handHold && Input.GetKeyDown(KeyCode.Mouse0))
        {
            Debug.Log("Name" + _playerName.Value + "Player handHold" + handHold);
            Debug.Log("skillID = " + skillID + "skillType = " + scriptClass.classScriptableObject.skill[skillID].Type);
            switch (scriptClass.classScriptableObject.skill[skillID].Type)
            {
                case 0:
                    //shootHitScan();
                    //Debug.Log("Shoot Linear");

                    break;
                case 1:
                    shootProjectile();
                    Debug.Log("Shoot Projectile");
                    //Debug.Log(scriptClass.classScriptableObject.skill[skillID].Type);
                    break;
                case 2:
                    blooddashInput();
                    break;
            }

        }
        else if (scriptClass.classScriptableObject.skill[skillID].Type == 0)
        {
            shootHitScan();

        }
        else if (handHold && scriptClass.classScriptableObject.skill[skillID].Type == 2)
        {
            blooddashInput();
            Debug.Log("bloodDash fewfew");
        }
    }
    //first position not set on Client 
    //Client Can't Debug.Log();
    [ServerRpc]
    public void blooddashInput()
    {
        BloodDash bd = GetComponentInChildren<BloodDash>();
        if(bd == null) { Debug.Log("bd Error");  return;}
        bd.transform.SetParent(null);
        //bd.SetPosition(this.transform.position);
        handHold = false;
        blooddashClient(bd,transform.position);


        //Done for Host Clinet can't push parent to null

        /*
        Debug.Log("BloodDash Input Func");
        BloodDash bd = GetComponentInChildren<BloodDash>();
        bd.SetPosition(this.transform.position);
        point = this.transform.position;
        bd.transform.SetParent(null);
        SethandHold(false);
        blooddashClient(bd,this.transform.position);
        */
    }
    [ObserversRpc]
    void blooddashClient(BloodDash bd, Vector3 p)
    {
        //bd.SetPosition(p);
        point = p;
        bd.transform.SetParent(null);
        handHold = false;
        Debug.Log("handHold = false");

    }
    void ProcessMovementInput(float x, float z, bool y)
    {
        Vector3 move = transform.right * x + transform.forward * z;
        //Sprint

        if (Input.GetKey(KeyCode.LeftShift) && maxStamina >= 5)
        {
            controller.Move(move * (2.4f * moveSpeed) * Time.deltaTime);
            maxStamina -= 30 * Time.deltaTime;
            staminaBar.offsetMax = new Vector2((maxStamina * 3f) - 360, 0.5f);
            //float right = (-maxStamina * Time.deltaTime) * 2.85f;
            //345 is the width of stamina bar when limit sprint

        }
        else if (maxStamina <= 120)
        {
            maxStamina += 10 * Time.deltaTime;
            staminaBar.offsetMax = new Vector2((maxStamina * 3f) - 360, 0.5f);
        }

        controller.Move(move * moveSpeed * Time.deltaTime);

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        if (y == true && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
        PositionToServer(transform.position);


    }


    void LookAround()
    {
        if (!IsOwner) return;


        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -60f, 89f); // จำกัดมุมกล้อง

        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        Vector3 cam = Vector3.up * mouseX;

        transform.Rotate(cam);


        if (ClassPanel == false)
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
    void ClasstoClient(string name)
    {

        //_ClassName.Value = name;
        NameClass.text = name;
    }

    

    /*---------------------Control Skill-----------------------------*/
    [ServerRpc]
    void shootProjectile()
    {
        Projectile p = GetComponentInChildren<Projectile>();
        p.player = this;
        if (p == null) return;
        p.TrueFired();

    }
    [ServerRpc]
    void shootHitScan() 
    {
        Projectile p = GetComponentInChildren<Projectile>();
        if (p == null) return;
        p.linearMovement();
        p.player = this;
        Debug.Log("SHoot");
        //consumeMana();

    }

    [Server]
    void consumeMana()
    {
        HP.Value -= scriptClass.classScriptableObject.skill[skillID].manaCost;
    }

    [ServerRpc]
    void SethandHold(bool hand)
    {
        handHold = hand;
    }

    
}
