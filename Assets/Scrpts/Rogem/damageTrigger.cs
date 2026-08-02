using UnityEngine;
using FishNet.Object;
using System.Collections.Generic;

public class damageTrigger : NetworkBehaviour
{
    public int damage;
    private Dictionary<Player_Move, float> playerTimers = new Dictionary<Player_Move, float>();
    private void Awake() { }

    private void Update() { }

    private void OnTriggerStay(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (player == null) return;

        if (!playerTimers.ContainsKey(player))
        {
            playerTimers.Add(player, 0f);
        }
        playerTimers[player] += Time.deltaTime;
        if (other.CompareTag("Player"))
        {
            if(playerTimers[player] >= 0.8f)
            {
                player.HP.Value -= damage;
                playerTimers[player] -= 0.2f;
            }
            

        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();

        if (player != null)
        {
            playerTimers.Remove(player);
            //Debug.Log(player.name + " left area");
        }
    }
}
