using UnityEngine;
using FishNet.Object;

public class DropMeteor : NetworkBehaviour
{
    
    public float speed = 10f;
    public int damage;

    private void Update()
    {
        if(!IsServer) return;
        transform.position += Vector3.down * speed * Time.deltaTime;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Object"))
        {
            NetworkObject.Despawn();

        }else if (other.CompareTag("Player"))
        {
            player.HP.Value -= damage; 
        }
        
        
    }
    
}
