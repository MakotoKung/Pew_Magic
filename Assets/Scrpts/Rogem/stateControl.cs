using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;

//This class is a condition for select skill
//Set state in bossControl
public class stateControl : NetworkBehaviour
{
    private BossControl bossControl;
    private skillBoss skillBoss;
    private List<Player_Move> _Player = new List<Player_Move>();

    void Start()
    {
        bossControl = GetComponent<BossControl>();
        skillBoss = GetComponent<skillBoss>();
        _Player = bossControl.getPlayerList();
    }


    void Update()
    {
        if (!IsServer) return;
        //Debug.Log("stateControl.cs Player in range: " + _Player.Count);
        if (bossControl.getAction() == false)
        {
            callHomming();
            calDistance(); //First laser cooldown =0 so call Meteor is phase 2
            callMeteor();

        }
        berSerkMode();
    }
    //When this is run once times can't run again
    void calDistance()
    {
        if (_Player == null) return;
        foreach (var p in _Player)
        {
            float distance = Vector3.Distance(transform.position, p.transform.position);
            //Debug.Log($"POS: {distance}");
            if (distance < 25)
            {
                bossControl.setState("Laser");
            }
            //Debug.Log($"POS: {p.transform.position}");

        }
    }
    void callMeteor()
    {
        if (bossControl == null || _Player == null) return;

        float laserCooldown = skillBoss.getSkillCooldown(0);
        if (laserCooldown > 0)
        {
            foreach (var p in _Player)
            {
                float distance = Vector3.Distance(transform.position, p.transform.position);
                if (distance > 30)
                {
                    bossControl.setState("Meteor");
                }
            }
        }

    }
    void callHomming()
    {
        if (bossControl == null || _Player == null) return;
        if ((bossControl.getHp() / 100) <= 0.8)
        { 
            if (_Player.Count == 1 && Vector3.Distance(transform.position, _Player[0].transform.position) > 30)
            {
                bossControl.setState("Homing");
            }
            else if(_Player.Count > 1)
            {
                for (int i = 0; i < _Player.Count; i++)
                {
                    float distance = Vector3.Distance(_Player[i].transform.position, _Player[i + 1].transform.position);
                    if (distance < 15 || distance > 30)
                    {
                        bossControl.setState("Homing");
                    }
                }
            }

        }
        
    }//If callberserkMode change status permanantly
    void berSerkMode()
    {
        if (bossControl == null) return;
        if (bossControl.getHp()  <= 55)
        {
            bossControl.setState("Berserk");
        }else
        {
            return;
        }


    }
}
