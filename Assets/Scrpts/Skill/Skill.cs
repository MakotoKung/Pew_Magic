using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;
using System.Collections.Generic;

public class Skill : NetworkBehaviour
{
    private Player_Move cam;
    private Vector3 Position;
    public short skillAction = -1;
    private float timer = 0f;
    private Player_Move player;
    //public SkillDatabase Database;
    private int currentSkillID;
    private ClassScriptableObject classSO;
    private linkSkills link;


    void Start()
    {
        cam = GetComponent<Player_Move>();
        player = GetComponent<Player_Move>();


    }

    void Update()
    {

        //Position += transform.forward + 20f * Time.deltaTime;
        
    }

    [ServerRpc]
    private void DestroyToServer(Transform ob)
    {
        DestroyToClient(ob);
    }
    [ObserversRpc]
    private void DestroyToClient(Transform ob)
    {
        Destroy(ob.gameObject);
    }


    /*
    [ServerRpc]
    public void fireBall(Vector3 position)
    {
        double damage = 10;
        position.y += 3;

        GameObject cube = Instantiate(CubePrefab, position, Quaternion.identity);
        cube.transform.SetParent(transform);
        ServerManager.Spawn(cube);
        Position = position;
        FireballToClient(cube, position);


    }

    [ObserversRpc(BufferLast = true)]
    public void FireballToClient(GameObject cube, Vector3 position)
    {

        cube.transform.SetParent(transform);
        cube.transform.position = position;


    }

    [ServerRpc]
    public void shootFireBall(bool action)
    {

        Transform child = transform.Find("Cube(Clone)");
        ShootFireballToClient(child, action);
        //child.position += transform.forward * skillSpeed * Time.deltaTime;

    }
    [ObserversRpc(BufferLast = true)]
    public void ShootFireballToClient(Transform cube, bool action)
    {

        if (player.handHold && action && timer * Time.deltaTime != 0.96f)
        {
            cube.position += transform.forward * 10f * Time.deltaTime;
            timer += 1;
            if (timer == 60)
            {

                DestroyToServer(cube);
                timer = 0;
                player.action = false;
                player.handHold = false;

            }
        }
    */

        //cube + rigibody เกิดฟิสิกส์ block ตก 2พื้นไม่เป็น Rigibody ไม่รับblock ที่ตรง
        void OnTriggerEvent(Collider other)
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
                timer = 0;
                player.action = false;
                player.handHold = false;
            }
            else if (other.CompareTag("Player"))
            {
                player.HP -= 10;
                Transform child = transform.Find("Cube(Clone)");
                DestroyToServer(child);
                timer = 0;
                player.action = false;
                player.handHold = false;
            }
        }



        /*
        cube.transform.position = position;
        cube.position += transform.forward * skillSpeed * Time.deltaTime;
        timer += 1;
        if (timer == 60)
        {
            Destroy(child.gameObject);
            handHold = false;
            number = -1;
            timer = 0;

        }*/
    

    [ServerRpc]
    public void castSkill(int id, Vector3 pos)
    {

        //SkillObjectable skill = Database.GetSkillByID(id);
        ClassScriptableObject classSO = player.scriptClass.classScriptableObject;
        bool waiting = false;
        if(classSO == null)
        {
            Debug.Log("You haven't class Please Select Class");
            return;
        }
        //Debug.Log("Cast Skill: " + classSO.skill[id].name); อ้างอิง.name จากชื่อไฟล์
        pos.y += 1.6f;
        pos.x += 0.7f;
        if (!waiting) {
            GameObject obj = Instantiate(classSO.skill[id].Prefab, pos, Quaternion.identity);
            obj.transform.SetParent(transform);
            ServerManager.Spawn(obj);
            waiting = true;
            CastSkillToClient(obj, pos); 
        }
        
        //Done Next to Make sync server and can shoot
    }

    [ObserversRpc(BufferLast = true)]
    public void CastSkillToClient(GameObject obj, Vector3 pos)
    {
        obj.transform.SetParent(transform);
        obj.transform.position = pos;
        //activateSkill(obj);
    }

    [ServerRpc]
    public void activateSkill(GameObject obj)
    {
        //skill type see at SkillObjectable.cs
        linkSkills link = obj.GetComponent<linkSkills>();
        Debug.Log("What a Type : " + link.skillData.Type + "Name  :" + link.skillData.skillName);
        
        
        
            if (link.skillData.Type == 0)
            {
                //hitscan
                

            }
            else if (link.skillData.Type == 1)
            {
                //projectile
                
                
            Debug.Log("Fewwwww");

            }
            else if (link.skillData.Type == 2)
            {
                //buff || Area

            }


        
    }
        
}

