using UnityEngine;
using FishNet.Object;
using FishNet.Managing.Server;

public class areaDespawn : NetworkBehaviour
{
    public float lifeTime;
    private float timer = 0f;
    [SerializeField] private SkillObjectable skillSO;

    
    private void Update()
    {
        if (!IsServer) return;

        lifeTime -= Time.deltaTime;

        if (lifeTime <= 0)
        {
            NetworkObject.Despawn();
        }
    }

    //Update change to stay before enter and Add timer to stay for 1 second then damage player
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("Hit : " + other.name + " Tag : " + other.tag);
        //Player_Move player = other.GetComponent<Player_Move>();
        if (skillSO == null) return;
        if (other.CompareTag("Object")) return;
        
        if (other.CompareTag("Player"))
        {
            
            timer += Time.deltaTime;

            if (timer >= 0.55f)
            {
                Player_Move player = other.GetComponent<Player_Move>();
                if (player != null)
                {
                    player.HP -= skillSO.damage;
                }

                timer = 0;
            }

            //player.HP -= skillSO.damage;
            // Assuming 10 is the damage value
        }
    }
}
