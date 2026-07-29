using UnityEngine;
using FishNet.Object;
using System.Collections.Generic;
using System.Linq;

public class findPlayer : NetworkBehaviour
{
    private BossControl bossControl;
    private Player_Move Target;
    private Vector3 dic;
    private void Start()
    {
        bossControl = GetComponent<BossControl>();
    }

    private void Update()
    {
        if (!IsServer) return;
        findByDamage();

    }

    private void findByDamage()
    {
        Debug.Log($"followPlayer called:");
        if (bossControl == null) return;
        var dict = bossControl.getDamageTaken();
        var maxDamagePlayer = dict.OrderByDescending(x => x.Value).FirstOrDefault().Key;
        Target = maxDamagePlayer;
        Debug.Log($"HighDamge : {dict.Values.Max()}");
        
        transform.position = Vector3.MoveTowards(
            transform.position,
            Target.transform.position,
            4.5f * Time.deltaTime);
    }
}
