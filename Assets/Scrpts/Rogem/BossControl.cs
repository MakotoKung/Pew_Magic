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
    private findPlayer findPlayer;
    private bool Berserk = false;
    /*laserPoint
     1.Frontside -z
     2.BackSide +z
     3.LeftSide +x
     4.RightSide -x*/
    private Animator animation;
    private string state; //Lase,Meteor, Healing, Berserk
    private bool action;
    private int hp;

    private void Start()
    {
        animation = GetComponent<Animator>();
        nob = GetComponent<NetworkObject>();
        skillBoss = GetComponent<skillBoss>();
        findPlayer = GetComponent<findPlayer>();
        //Set laserpoint a liitle forward
        action = false;
        hp = 1000;

    }

    private void Update()
    {
        //AI agent
        //Done a add damage taken by player When Player in range can damage
        if (!IsServer) return;
        if (_Player.Count > 0)
        {
            //Debug.Log("Player in range: " + _Player[0].name);
            Debug.Log($"Follow:{findPlayer.speed}, spinSpeed:{skillBoss.speed}");
            foreach (var pair in damageTaken)
            {
                Debug.Log(pair.Key.name + " : " + pair.Value);
            }
            //Flow of skill boss stateControl -> BossControl -> skillBoss
            Debug.Log($"state: {state} action: {action}");
            if (!action) 
            {
                
                switch (state)
                {
                    case "Laser":
                        skillBoss.laserSpawn();
                        
                        break;
                    case "Meteor":
                        skillBoss.meteorSpawn();
                        setAction(false);
                        break;
                    case "Homing":
                        skillBoss.hommingSpawn();
                        setAction(false);
                        break;
                    case "Berserk":
                        Debug.Log("Berserk Mode");
                        skillBoss.berserkMode(20f,5.5f);
                        //skillBoss.setSpinSpeed(20f);//Default 12.5f
                        //findPlayer.setSpeed(5.5f);//Default 3.8f
                        
                        break;
                    default:
                        break;
                }
            }
            if(getHp() <=55 && !Berserk)
            {
                skillBoss.berserkMode(40f, 8f);
                Berserk = true;
            }
        }
        //test();
    }
    [Server]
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
    [Server]
    public void AddPlayer(Player_Move player)
    {
        if (!_Player.Contains(player))
        {
            _Player.Add(player);
        }
    }
    [Server]
    public void RemovePlayer(Player_Move player)
    {
        if (_Player.Contains(player))
        {
            _Player.Remove(player);
        }
    }
    [Server]
    public Dictionary<Player_Move,int> getDamageTaken()
    {
        return damageTaken;
    }
    [Server]
    public List<Player_Move> getPlayerList()
    {
        return _Player;
    }
    [Server]
    public void setState(string newState)
    {
        state = newState;
    }
    [Server]
    public void setAction(bool newAction)
    {
        action = newAction;
    }
    [Server]
    public bool getAction()
    {
        return action;
    }
    [Server]
    public int  getHp()
    {
        return hp;
    }
    //Next to Skill Boss Take action By keycode()
    private void test()
    {
        //Can done Maybe because IsOwner not have in update()
        if (Input.GetKeyDown(KeyCode.L))
        {
            GameObject obj = Instantiate(skillBoss.Object[0], transform.position + new Vector3(0f,20f,0f), Quaternion.identity);
            ServerManager.Spawn(obj); //canSpawn & sync
            //animation.SetTrigger("isAttack");//Success
            Debug.Log("Boss Attack 2");
        }
    }
}
