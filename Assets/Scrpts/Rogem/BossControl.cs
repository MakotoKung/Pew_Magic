using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;

public class BossControl : NetworkBehaviour
{
    
    public List<Player_Move> _Player;
    public bool actionState;
    

    private void Update() 
    {

        if (actionState)
        {

        }
    }

    private void CheckPlayer()
    {

    }
}
