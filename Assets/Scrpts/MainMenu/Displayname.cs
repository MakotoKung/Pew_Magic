using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing;
using FishNet.Managing.Server;
using FishNet.Transporting.Tugboat;
using FishNet.Transporting;
using FishNet.Connection;
using System.Collections.Generic;
using TMPro;

public class Displayname : TEST
{

    private void Awake()
    {
        PlayerData[1] = "Mako";

       
    }
    public void Update()
    {
        Debug.Log("From Displayname.cs");
        GetPlayerName(0);
        foreach (var kvp in PlayerData)
        {

            Debug.Log($"PlayerData ID:  {kvp.Key},  Name :  {kvp.Value}");
        }
        Debug.Log($"PlayerData[1] = {PlayerData[1]}");
        
        //Debug.Log("Hello world");
    }
    [ObserversRpc]
    public void GetPlayerName(int id)
    {
        Debug.Log($"Playerdata[{id}] = {PlayerData[id]}");
    }
    
   

    
}
