using UnityEngine;
using FishNet.Object;

public class BloodDash : NetworkBehaviour
{

    public  Vector3 position;
    public bool isSet = false;
    private float timer;

    public override void OnStartClient()
    {
        base.OnStartClient();
        

    }
    private void Update()
    {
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

        

    public  void SetPosition(Vector3 pos)
    {
        position = pos;
        
        
    }
    public  Vector3 getPosition()
    {
        return position;
    }

    




}
