using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;

using System.Collections.Generic;

public class Projectile : NetworkBehaviour
{
    private linkSkills link;
    private Vector3 velocity;
    private float timer;
    private bool isFired = false;


    void Start()
    {
        link = GetComponent<linkSkills>();
        velocity = transform.forward * link.skillData.castSpeed;
        velocity.y = 4f;
        timer = 0f;

    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            TrueFired();
            
        }


        if (isFired)
        {

            velocity.y -= 9.81f * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            timer += Time.deltaTime;
            if (timer >= 1.2f) //Fix to despawn after take on tag 
            {
                NetworkObject nob = GetComponent<NetworkObject>();
                nob.Despawn();
                timer = 0;
                isFired = false;

            }
            else;

        }

    }


    public void TrueFired()
    {
        isFired = true;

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
            timer = 0;

        }

    }
}