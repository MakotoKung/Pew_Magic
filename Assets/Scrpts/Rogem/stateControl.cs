using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;

//This class is a condition for select skill
//Set state in bossControl
public class stateControl : NetworkBehaviour
{
    private BossControl bossControl;
    private List<Player_Move> _Player = new List<Player_Move>();

    void Start()
    {
        bossControl = GetComponent<BossControl>();
        _Player = bossControl.getPlayerList();
    }


    void Update()
    {
        if (!IsServer) return;
        //Debug.Log("stateControl.cs Player in range: " + _Player.Count);
        if (bossControl.getAction() == false)
        {
            
            calDistance();
        }
        berSerkMode();


    }
    //When this is run once times can't run again
    void calDistance()
    {
        if (_Player == null) return;
        foreach (var p in _Player)
        {
            float distance  = Vector3.Distance(transform.position, p.transform.position);
            Debug.Log($"POS: {distance}");
            if(distance < 25)
            {
                bossControl.setState("Laser");
            }
            //Debug.Log($"POS: {p.transform.position}");

        }
    }

    void berSerkMode()
    {
        if(bossControl == null) return;
        if ((bossControl.getHp() / 100) <= 0.4f)
        {
            bossControl.setState("Berserk");
        }
        

    }
}
