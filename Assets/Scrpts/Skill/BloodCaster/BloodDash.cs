using UnityEngine;
using FishNet.Object;

public class BloodDash : NetworkBehaviour
{

    public  Vector3 position;
    public bool isSet = false;
    private float timer =0;

    public override void OnStartClient()
    {
        base.OnStartClient();
        Debug.Log(this.transform.localScale);
        

    }
    private void Update()
    {
        if (!IsServer) return;
        if (position != null)
        {
            Debug.Log("BloodDash position: " + position);
            Debug.Log("BloodDash transform.position: " + transform.position);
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
        
        transform.position = pos;
        position = pos;
        transform.SetParent(null);
    }


    public  void SetPosition(Vector3 pos)
    {
        if (IsServer )
        {
            rpcSetPosition(pos);
        }
    }
    
    
    public  Vector3 getPosition()
    {
        return position;
    }

    




}
