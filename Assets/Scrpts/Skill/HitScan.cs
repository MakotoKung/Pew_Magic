using UnityEngine;
using FishNet.Object;
using FishNet.Managing.Server;
using FishNet.Object.Synchronizing;
using System.Collections.Generic;


public class HitScan : NetworkBehaviour
{
    private static bool action = false;
    private static GameObject skill;
    private Vector3 Direction; 

    private void Start()
    {
        //Direction = ; // Set the direction of movement
    }
    private void Update()
    {
        if (action)
        {
            skill.transform.position += skill.transform.forward * 0.5f * Time.deltaTime;
            if (skill.transform.position.z > 100)
            {
                NetworkObject nob = skill.GetComponent<NetworkObject>();
                nob.Despawn();
                action = false;
            }
        }
    }

    //How to make hit scan on skillSystem 
    public static void shootHit(GameObject obj)
    {
        Debug.Log("HitScan shootHit");
        action = true;
        skill = obj;
        skill.transform.SetParent(null);

    }


    public static void deSpawn()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("HitScan OnTriggerEnter");
        if (other.CompareTag("Object"))
        {
            Debug.Log("HitScan OnTriggerEnter Object");
            NetworkObject nob = other.GetComponent<NetworkObject>();
            nob.Despawn();
            action = false;
            // Do something when the player is hit
        }
    }
}
