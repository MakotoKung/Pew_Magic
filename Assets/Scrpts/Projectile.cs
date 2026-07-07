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
    private ClassScriptableObject classSO;
    private Player_Move player;
    private controlStatus playerStatus;
    private Vector3 velocity;
    private float timer;
    private bool isFired = false;
    private bool islinear = false;


    void Start()
    {
        link = GetComponent<linkSkills>();
        player = GetComponentInParent<Player_Move>(); //Done
        playerStatus = GetComponentInParent<controlStatus>();
        classSO = player.scriptClass.classScriptableObject;
        //Debug.Log("class"+ classSO.className + "skillPrefab" + classSO.skill[0].effectPrefab + "SkillID: "+ player.skillID);
        timer = 0f;

    }

    /* Problem
     Optimize the projectile movement and synchronization to reduce latency and improve performance.
     */

    void Update()
    {

        //if (!IsServer) return;
        
        if (isFired)
        {
            velocity.y -= 9.81f * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            timer += Time.deltaTime;
          
            if(transform.position.y < 0)
            {
                NetworkObject nob = GetComponent<NetworkObject>();
                nob.Despawn();
                transform.position = new Vector3(transform.position.x, 0.01f, transform.position.z);
                GameObject obj = Instantiate(classSO.skill[player.skillID].effectPrefab, transform.position, transform.rotation);
                ServerManager.Spawn(obj);
                player.handHold = false;
                isFired = false;
                timer = 0;
            }


        }

        if (islinear)
        {
            transform.position += velocity * Time.deltaTime;
            timer += Time.deltaTime;

            if (timer > 3f )
            {
                NetworkObject nob = GetComponent<NetworkObject>();
                nob.Despawn();
                player.handHold = false;
                islinear = false;
                timer = 0;
            }
        }
        

    }

    
    public void TrueFired()
    {
        
        velocity = transform.forward * link.skillData.castSpeed;
        velocity += Vector3.up * 7f;
        isFired = true;
        player.handHold = false; 
        transform.SetParent(null); //This is to push out obj on Parent and make it move on its own
        //Add more When use twice skill after left click before skill can more jump 
        
    }

    public void linearMovement()
    {
        
        
        islinear = true;
        velocity = transform.forward * classSO.skill[player.skillID].castSpeed;
        player.handHold = false;
        transform.SetParent(null);
    }


    [ObserversRpc]
    private void positionToClient(Vector3 pos)
    {
        transform.position = pos;
    }


    private void OnTriggerEnter(Collider other)
    {
        
        dataStatus data = GetComponent<dataStatus>();
        if (other.CompareTag("Object"))
        {
            // Apply damage to the enemy in Future
            /*
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(10); // Assuming 10 is the damage value
            }*/
            // Destroy the fireball after hitting an enemy
           
            NetworkObject nob = GetComponent<NetworkObject>();
            transform.position = new Vector3(transform.position.x, 0.01f, transform.position.z);
            
            //Projectile not at all because linearMovent is a Projectile
            //StatusApply  
            if(data != null)
            {
                controlStatus Controlstatus = GetComponent<controlStatus>();
                controlStatus controlAnother = other.GetComponent<controlStatus>();
                Debug.Log("Status Apply" + data.status.name);//Done 
                controlAnother.ApplyStatusEffect(other, data.status, data.status.duration,playerStatus);//Done

                
            }

            if (classSO.skill[player.skillID].Type == 1)//This conditional for Alchemy class Spawn area damage when trggir
            {
                GameObject obj = Instantiate(classSO.skill[player.skillID].effectPrefab, transform.position, transform.rotation);
                ServerManager.Spawn(obj);
            }
            //GameObject obj = Instantiate(classSO.skill[player.skillID].effectPrefab, transform.position, transform.rotation);
            //ServerManager.Spawn(obj);
            nob.Despawn();
            player.handHold = false;
            timer = 0;


        }

    }
    
}