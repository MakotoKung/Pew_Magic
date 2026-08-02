using UnityEngine;
using FishNet.Object;

public class homming : NetworkBehaviour
{

    private Player_Move target;
    public float lifetime;
    public float Speed;



    private void Update()
    {
        if (!IsServer) return;
        if (target == null) return;
        if (lifetime > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, Speed * Time.deltaTime);
            lifetime -= Time.deltaTime;
        }
        else
        {
            NetworkObject.Despawn();
            Debug.Log("homming.cs Update called"+target);
        }
    }
    [Server]
    public void setTarget(Player_Move newTarget)
    {
        target = newTarget;
    }
}
