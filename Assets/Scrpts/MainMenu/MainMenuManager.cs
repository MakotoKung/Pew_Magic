using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using FishNet.Managing;
using FishNet.Transporting.Tugboat;
using FishNet.Object;
using FishNet.Transporting;


public class MainMenuManager : NetworkBehaviour
{
    public NetworkManager networkManager;
    public TMP_InputField ipInput;
    public TMP_InputField NameInput;
    public TextMeshProUGUI nameText;

    public static string PlayerName;
   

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

        Debug.Log("Hosting Game...");
        
        SceneManager.LoadScene("Lobby");



    }

    public void JoinGame()
    {

        var ip = ipInput.text;
        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress(ip);

        networkManager.ClientManager.StartConnection(); //ระบุว่าเป็น Client 

        Debug.Log($"Joining game at {ip}");
        SceneManager.LoadScene("Lobby");
        

    }
    public override void OnStartNetwork()
    {
        if (IsHost)
            Debug.Log("This is the Host (Server + Client)");
        else if (IsClientOnly)
            Debug.Log("This is a Client");
    }


}
