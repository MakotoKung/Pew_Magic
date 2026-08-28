using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;
using FishNet.Managing.Server;

public class areaDespawn : NetworkBehaviour
{
    public float lifeTime;
    private float buffTimer;
    private bool buffing;
    private Player_Move Player;
    //private float timer = 0f;
    private Dictionary<Player_Move, float> playerTimers = new Dictionary<Player_Move, float>();
    [SerializeField] private SkillObjectable skillSO;

    
    private void Update()
    {
        if (!IsServer) return;

        lifeTime -= Time.deltaTime;

        if (lifeTime <= 0)
        {
            NetworkObject.Despawn();
            buffTimer = 0f;
            buffing = false;
            Player.moveSpeed = 5f;
            Player.maxStamina -= 20;

        }

        if (buffing)
        {
            buffTimer -= Time.deltaTime;
            Debug.Log("BuffingTime : " + buffTimer);
            if (buffing && buffTimer <= 0) { Player.moveSpeed = 5f; Player.maxStamina = 120; buffing = false; }
        }
        
//


        //Debug.Log("How to denied minus :" + Mathf.Sqrt(Mathf.Pow(-15,2)));
    }

    //Update change to stay before enter and Add timer to stay for 1 second then damage player
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("Hit : " + other.name + " Tag : " + other.tag);
        Player_Move player = other.GetComponent<Player_Move>();
        BossControl bossControl = other.GetComponent<BossControl>();
        if (skillSO == null) return;
        if (other.CompareTag("Object"))
        {
            Debug.Log($"damage: {skillSO.damage}");
        }
        if(player == null) return;
        if (bossControl == null) return;

        if (!playerTimers.ContainsKey(player))
        {
            playerTimers.Add(player, 0f);
        }
        playerTimers[player] += Time.deltaTime;
        if (other.CompareTag("Enemy"))
        {
            if (skillSO.damage > 0)
            {
                bossControl.applyDamagePlayer(player, skillSO.damage);
            }
        }
        if (other.CompareTag("Player"))
        {

            if (playerTimers[player] >= 0.8f)
            {
                if (skillSO.damage > 0)
                {
                    TakeDamage(player, skillSO.damage);
                    Debug.Log("Damage " + player.name);
                }
                else if(skillSO.damage == 0)
                {
                    player.moveSpeed = player.moveSpeed + 3;
                    player.maxStamina = player.maxStamina + 20;
                    buffTimer = 8f;
                    buffing = true;
                    
                    Player = player;
                }
                else
                {
                    Healing(player, skillSO.damage);
                }
                playerTimers[player] = 0f;

            }
           
        }

            //player.HP -= skillSO.damage;
            // Assuming 10 is the damage value
        
    }
    private void OnTriggerExit(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();

        if (player != null)
        {
            playerTimers.Remove(player);
            Debug.Log(player.name + " left area");
        }
    }
    // TakeDamage function for reduce player HP by damage value from skillSO
    void TakeDamage(Player_Move player ,int damage)
    {
        player.HP.Value -= damage;
    }

    void Healing(Player_Move player, int heal) 
    {

        int value = Mathf.Abs(heal);

        player.HP.Value += value;
        player.HP.Value = Mathf.Clamp(player.HP.Value, 0, player.maxHp);
        //Clamp the HP value to ensure it doesn't exceed the maximum or go below zero
    }
    void Buffing(Player_Move player)
    {
        buffTimer = 15f; 
        buffing = true;
        Debug.Log(player.name + " received a buff of " );

        buffTime(player);
    }

    private void buffTime(Player_Move player)
    {

        
        player.moveSpeed *= 0.3f;
        player.maxStamina += 20;
        Debug.Log("BuffingTime : " + buffTimer);
        if(buffTimer <= 0f)
        {
            player.moveSpeed /= 0.3f;
            player.maxStamina -= 20;
            buffing = false;
            buffTimer = 0f;
        }
    }
    private void Debuff()
    {
        
    }


}
