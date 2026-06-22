using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;
using FishNet.Managing.Server;

public class areaDespawn : NetworkBehaviour
{
    public float lifeTime;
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
        }
        //Debug.Log("How to denied minus :" + Mathf.Sqrt(Mathf.Pow(-15,2)));
    }

    //Update change to stay before enter and Add timer to stay for 1 second then damage player
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("Hit : " + other.name + " Tag : " + other.tag);
        Player_Move player = other.GetComponent<Player_Move>();
        if (skillSO == null) return;
        if (other.CompareTag("Object")) return;
        if(player == null) return;

        if (!playerTimers.ContainsKey(player))
        {
            playerTimers.Add(player, 0f);
        }
        playerTimers[player] += Time.deltaTime;

        if (other.CompareTag("Player"))
        {

            if (playerTimers[player] >= 0.8f)
            {
                if (skillSO.damage >= 0)
                {
                    TakeDamage(player, skillSO.damage);
                    Debug.Log("Damage " + player.name);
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


}
