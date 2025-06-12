using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Transporting;
using FishNet.Managing.Server;
using FishNet.Connection;
using FishNet;
using System.Collections.Generic;



public class LobbySystem : NetworkBehaviour
{
    public NetworkManager networkManager;
    
    public void Start()
    {
       
    }
    public override void OnStartServer()
    {
        // ฝั่ง Server: เพิ่มข้อมูล
        
    }


    private void Update() {

        
    }

    void ClientConnection()
    {

    }
     
   
     
    

}
