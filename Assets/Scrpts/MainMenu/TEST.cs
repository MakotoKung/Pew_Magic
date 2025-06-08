using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet;
using FishNet.Managing;
using FishNet.Managing.Server;
using FishNet.Transporting.Tugboat;
using FishNet.Transporting;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Connection;         
using System.Collections.Generic;
using TMPro;

public class TEST : NetworkBehaviour
{
     public NetworkManager networkManager;
     [SerializeField] protected TMP_InputField ipInput;
     [SerializeField] protected TMP_InputField NameInput;
     [SerializeField] protected TextMeshProUGUI nameText;
     [SerializeField] private GameObject playerPrefab;

    [SerializeField] private string sceneName = "Room";
     private bool hasLoadScene = false;
     private bool HasSpawn =false ;
     private bool Spawn = false;
     private string LocalIP;
     public string PlayerName;
    //Save PlayerName & CLientID 
     
     protected Dictionary<int, string> PlayerData = new Dictionary<int, string>();

    private void Awake() { 
        LocalIP = GetLocalIPAddress();
        
     }
    //To getLocalIP for start server & join
    string GetLocalIPAddress()
    {
        string localIP = "Not found";
        try
        {
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }
        }
        catch { }

        return localIP;
    }
    public override void OnStartClient()
    {
        base.OnStartClient();

        ServerSpawn(InstanceFinder.ClientManager.Connection);
        
    }

    private void Update() 
    {
        if (IsServer)
        {
            Debug.Log("Open Server");
            Debug.Log("This is Server Name : " + PlayerName);
            
           
            /*if (Input.GetKeyDown(KeyCode.L)) {
                GameObject test = Instantiate(playerPrefab);
                Spawn(test);
            }*/
         
            //PrintClients();
        }
        else if (!IsServer)
        {
            Debug.Log("Stop");
            //Debug ไม่ออกเพราะไม่ได้ส่งไปให้Server เพราะงั้นเลยจะออกแค่ Debugของ SubmitNameServerRpcเท่านั้น 
            Debug.Log("Client Name : ");
            SubmitNameServerRpc(PlayerName);
            if (!HasSpawn) 
            { RequestSpawnServerRpc(InstanceFinder.ClientManager.Connection); HasSpawn = true; }

        }
        if(IsServer && !hasLoadScene)
        {
            LoadScene();
            hasLoadScene = true; 

        }
    }

    public void SaveName()
    {
        PlayerName = NameInput.text;
        Debug.Log("Saved player name: " + PlayerName);
        nameText.text = "Name : " + PlayerName;
    }

    public void HostGame()
    {

        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress(LocalIP);

        networkManager.ServerManager.StartConnection();//เป็นระบุ Host
        networkManager.ClientManager.StartConnection(); //เป็น Cilent เพราะHost = server + Client

        Debug.Log("Hosting Game... OK");
        

    }
    public void JoinGame()
    {

        var ip = ipInput.text;
        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress(ip);

        networkManager.ClientManager.StartConnection(); //ระบุว่าเป็น Client 

        Debug.Log($"Joining game at {ip}");
        
    }

    public void LoadScene()
    {
        SceneLoadData sld = new SceneLoadData(sceneName);
        //networkManager.SceneManager.LoadConnectionScenes(sld);
        networkManager.SceneManager.LoadGlobalScenes(sld);
        GameObject oldUI = GameObject.Find("Lobby_Canvas");
        if (oldUI != null)
            Destroy(oldUI);
    }
    
    [ServerRpc(RequireOwnership = false)]    
    public void RequestSpawnServerRpc(NetworkConnection conn)//NetworkConnection conn = null
    {
        GameObject playerObj = Instantiate(playerPrefab);
        Spawn(playerObj,conn);//มีอันนี้ก็ Spawn ละ
        
        Debug.Log("Has Use this ");
        
    }

    [ServerRpc(RequireOwnership = false)]
    public void ServerSpawn(NetworkConnection conn)
    {

        GameObject playerObj = Instantiate(playerPrefab);
        Spawn(playerObj,conn);
       
    }

    


    [ServerRpc(RequireOwnership = false)]
    public void SubmitNameServerRpc(string name, NetworkConnection sender = null)
    {
        
        // Host (ซึ่งทำหน้าที่เป็น Server) จะ "รับ" ตรงนี้
        Debug.Log("Server/Host ได้รับชื่อ: " + name);
        if (IsServer && sender != null) {
            
            PlayerData[sender.ClientId] = name;
            Debug.Log($"[SERVER] รับชื่อจาก ClientID : {sender.ClientId}, Name:  {name}");
        }
        foreach (var kvp in PlayerData)
        {
            Debug.Log($"[SERVER] Client {kvp.Key} = {kvp.Value}");
        }

    }


}


