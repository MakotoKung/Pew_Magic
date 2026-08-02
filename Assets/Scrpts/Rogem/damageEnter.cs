using UnityEngine;
using FishNet.Object;

public class damageEnter : NetworkBehaviour
{
    public int damage;

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        
        Player_Move player = other.GetComponent<Player_Move>();
        NetworkObject nob = GetComponent<NetworkObject>();
        if (player == null) return;
        if (other.CompareTag("Player"))
        {
            player.HP.Value -= damage;
            nob.Despawn();

        }
        if(other.CompareTag("Object"))
        {
            nob.Despawn();
        }
        
    }

}
