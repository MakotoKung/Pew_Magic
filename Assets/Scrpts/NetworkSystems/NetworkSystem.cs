using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting;



public class NetworkSystem : NetworkBehaviour
{
    public NetworkManager networkManager;

    private void Awake() { }

     private void Update() { }
     
   
     public void SendMessage2HostServerRpc(string message)
     {
        Debug.Log($"[Host] ได้รับข้อความจาก Client: {message}");
     }
     public void CallHost(string msg)
     {
        SendMessage2HostServerRpc(msg);
     }

    
    public void SendMessage2ClientTargetRpc(string message)
    {
        Debug.Log($"[Client] ได้รับข้อความจาก Host: {message}");
    }
    public void ToClient(string msg)
    {
        SendMessage2ClientTargetRpc(msg);
    }
    public void update()
    {
        
    }
    

}
