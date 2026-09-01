using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class BloodDash : NetworkBehaviour
{

    public  Vector3 position;
    public bool isSet = false;
    private float timer =0;

    public override void OnStartClient()
    {
        base.OnStartClient();


    }
    private void Update()
    {
        if (!IsServer) return;
        if (position != null)
        {
            
        }
        if (timer > 15f)
        {
            NetworkObject nob = GetComponent<NetworkObject>();
            nob.Despawn();
            timer = 0;
            
        }
        timer += Time.deltaTime;
        

    }

    [ObserversRpc]
    public void rpcSetPosition(Vector3 pos)
    {
        position = pos;
        transform.position = pos;
        transform.SetParent(null);
        
        
    }


    public  void SetPosition(Vector3 pos)
    {
        transform.position = pos;
        rpcSetPosition(pos);
        

    }
    
    
    public  Vector3 getPosition()
    {
        return position;
    }

    




}
