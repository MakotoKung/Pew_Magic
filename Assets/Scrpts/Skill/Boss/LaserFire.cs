using UnityEngine;
using FishNet.Object;

public class LaserFire : NetworkBehaviour
{
    public float lifeTime;
    private void Start() { }

     private void Update() 
    {
        if (!IsServer) return;
        lifeTime -= Time.deltaTime;
        if(lifeTime <= 0)
        {
            NetworkObject.Despawn();
        }
    }
}
