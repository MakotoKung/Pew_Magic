using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections.Generic;

public class Projectile : NetworkBehaviour
{
    private linkSkills link;
    private Player_Move player;
    private Vector3 velocity;
    private float timer;
    private bool isFired = false;


    void Start()
    {
        link = GetComponent<linkSkills>();
        player = GetComponentInParent<Player_Move>(); //Done
        timer = 0f;

    }

    /* Problem
     1.Client can't sync position when spawn
     2.Client can't despawn when hit object
     3.When skill go ahead it can't move it 's because not sync pos
     */

    void Update()
    {
        

        /*
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            TrueFired();
            Debug.Log("Fireball Fired!" + player.handHold);
        }
        */

        if (isFired)
        {
            velocity.y -= 9.81f * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            timer += Time.deltaTime;
            //Error but can move it to TrueFired() 
            if (timer >= 1.2f) //Fix to despawn after take on tag 
            {
                NetworkObject nob = GetComponent<NetworkObject>();
                nob.Despawn();
                timer = 0;
                isFired = false;
            }

        }

    }

    
    public void TrueFired()
    {
        velocity = transform.forward * link.skillData.castSpeed;
        velocity += Vector3.up * 4f;
        isFired = true;
        player.handHold = false; //
        transform.SetParent(null); //This is to push out obj on Parent and make it move on its own
        //Add more When use twice skill after left click before skill can more jump 
        
    }

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Object"))
        {
            // Apply damage to the enemy in Future
            /*
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(10); // Assuming 10 is the damage value
            }*/
            // Destroy the fireball after hitting an enemy
            Debug.Log(other.gameObject.name);
            NetworkObject nob = GetComponent<NetworkObject>();
            nob.Despawn();
            player.handHold = false;
            timer = 0;

        }

    }
}