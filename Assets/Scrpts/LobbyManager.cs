using UnityEngine;
using TMPro;
using FishNet.Managing;

public class LobbyManager : MonoBehaviour
{
    public TextMeshProUGUI ipText;

    void Start()
    {
        string localIP = GetLocalIPAddress();
        ipText.text = "Lobby IP: " + localIP;
    }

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
}
