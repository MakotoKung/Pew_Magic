using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;

public class Displayname : NetworkBehaviour
{

    public string playerName;
    public TMP_InputField NameInput;

    //[ServerRpc(RequireOwnership = false)]
    public void SetPlayerName(string Name)
    {
        playerName = Name;
    }
   

    
}
