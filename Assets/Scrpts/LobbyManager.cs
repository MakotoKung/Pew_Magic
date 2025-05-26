using UnityEngine;
using TMPro;
using FishNet.Managing;
using FishNet.Transporting.Tugboat;



public class LobbyManager : MonoBehaviour
{
    public NetworkManager networkManager;
    public TMP_InputField ipInput;

    public void HostGame()
    {
        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress("127.0.0.1");

        networkManager.ServerManager.StartConnection();
        networkManager.ClientManager.StartConnection();

        Debug.Log("Hosting Game...");
    }

    public void JoinGame()
    {
        var ip = ipInput.text;
        var transport = (Tugboat)networkManager.TransportManager.Transport;
        transport.SetClientAddress(ip);

        networkManager.ClientManager.StartConnection();

        Debug.Log($"Joining game at {ip}");
    }
}
