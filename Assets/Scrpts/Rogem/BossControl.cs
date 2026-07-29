using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using FishNet.Object;

public class BossControl : NetworkBehaviour
{
    private NetworkObject nob;
    public List<Player_Move> _Player; //Can send transform reference of player to boss;
    private Dictionary<Player_Move, int> damageTaken = new Dictionary<Player_Move, int>(); //<_player,damage>
    public Transform[] laserPoint;
    private skillBoss skillBoss;
    /*laserPoint
     1.Frontside -z
     2.BackSide +z
     3.LeftSide +x
     4.RightSide -x*/
    private Animator animation;
    public bool actionState;
    private int hp;

    private void Start()
    {
        animation = GetComponent<Animator>();
        nob = GetComponent<NetworkObject>();
        skillBoss = GetComponent<skillBoss>();
        //Set laserpoint a liitle forward
        
        hp = 100;

    }

    private void Update()
    {
        //AI agent
        //Done a add damage taken by player When Player in range can damage

        if (_Player.Count > 0)
        {
            Debug.Log("Player in range: " + _Player[0].name);
            foreach (var pair in damageTaken)
            {
                Debug.Log(pair.Key.name + " : " + pair.Value);
            }

        }
        //Debug.Log($"PlayerPOS: {_Player[0].transform.position}");
        test();
    }

    //Check everytimes is triggerExit
    public void CheckPlayer(BoxCollider box)
    {
        if (_Player.Count <= 0)
        {

            animation.SetTrigger("idle");

        }
        else
        {
            //animation.SetTrigger("isAttack");
        }
    }

    public void applyDamagePlayer(Player_Move player, int damage)
    {
        if (player != null && _Player.Count > 0)
        {
            if (damageTaken.ContainsKey(player))
            {
                damageTaken[player] += damage;
            }
            else
            {
                damageTaken.Add(player, damage);
            }
        }
        hp -= damage;
        //Despawn Done
        if (hp <= 0)
        {
            nob.Despawn();
        }

        Debug.Log($"Boss_hp: {hp}");
    }

    public void AddPlayer(Player_Move player)
    {
        if (!_Player.Contains(player))
        {
            _Player.Add(player);
        }
    }
    public void RemovePlayer(Player_Move player)
    {
        if (_Player.Contains(player))
        {
            _Player.Remove(player);
        }
    }

    public Dictionary<Player_Move,int> getDamageTaken()
    {
        return damageTaken;
    }

    //Next to Skill Boss Take action By keycode()
    private void test()
    {
        //Can done Maybe because IsOwner not have in update()
        if (Input.GetKeyDown(KeyCode.L))
        {
            skillBoss.laserSpawn();
            //animation.SetTrigger("isAttack");//Success
            Debug.Log("Boss Attack 1");
        }
        /*
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            animation.SetTrigger("isAttack2");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            animation.SetTrigger("isAttack3");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            animation.SetTrigger("isAttack4");
        }
        */
    }
}
