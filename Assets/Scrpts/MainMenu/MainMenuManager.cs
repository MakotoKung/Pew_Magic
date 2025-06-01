using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting.Tugboat;
using FishNet.Object;
using FishNet.Transporting;
using FishNet;

public class MainMenuManager : MonoBehaviour
{
    public NetworkManager networkManager;
    public TMP_InputField ipInput;
    public TMP_InputField NameInput;
    public TextMeshProUGUI nameText;

    public static string PlayerName;
    [SerializeField] private string sceneName = "Lobby";

    

    public void SaveName()
    {
        PlayerName = NameInput.text;
        Debug.Log("Saved player name: " + PlayerName);
        nameText.text = "Name : " + PlayerName;
    }
    
    public void HostGame()
    {

        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress("127.0.0.1");

        networkManager.ServerManager.StartConnection();//เป็นระบุ Host
        networkManager.ClientManager.StartConnection(); //เป็น Cilent เพราะHost = server + Client

        Debug.Log("Hosting Game...\nOK");

        //SceneLoadData sld = new SceneLoadData("Lobby");
        //InstanceFinder.SceneManager.LoadGlobalScenes(sld);
        //LoadScene();

    }

    public void JoinGame()
    {

        var ip = ipInput.text;
        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress(ip);

        networkManager.ClientManager.StartConnection(); //ระบุว่าเป็น Client 

        Debug.Log($"Joining game at {ip}");
        

    }
    public void start()
    {
        InstanceFinder.ServerManager.OnServerConnectionState += ServerConnectionStateChanged;
    }

    public void update()
    {
        
        if (InstanceFinder.IsServer)
        {
            Debug.Log("This is server");
            
        }
        else if (!InstanceFinder.IsServer) {
            Debug.Log("This is Client");
        }
        
    }
    private void ServerConnectionStateChanged(ServerConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Started)
        {
            Debug.Log("✅ Server/Host started successfully.");
            // เรียกโหลด Scene หรือ Spawn ได้ที่นี่
            LoadScene();
        }
        else if (args.ConnectionState == LocalConnectionState.Stopped)
        {
            Debug.Log("❌ Server stopped.");
        }
    }

    public void LoadScene()
    {
            SceneLoadData sld = new SceneLoadData(sceneName);
            InstanceFinder.SceneManager.LoadConnectionScenes(sld);
       
        /*else
        {
            Debug.LogError("SceneManager ยังไม่พร้อมหรือไม่มี NetworkManager ใน Scene");
        }*/
    }


}
