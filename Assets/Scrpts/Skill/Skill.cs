using UnityEngine;
using UnityEngine.UI;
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
    private float[] coolDownTime;
    private int[] tmp;
    [SerializeField] private Image[] slot;



    void Start()
    {
        cam = GetComponent<Player_Move>();
        player = GetComponent<Player_Move>();
        classSO = player.scriptClass.classScriptableObject;
        coolDownTime = new float[4];
        tmp = new int[4];



    }

    void Update()
    {

        //Position += transform.forward + 20f * Time.deltaTime;
        //coolDownTime[tmp] = Mathf.Max(0f,coolDownTime[tmp] - Time.deltaTime);
        for (int i = 0; i < 4; i++)
        {
            //Maybe make function for change color for Cooldown skill Or ready 
            if (coolDownTime[i] > 0)
            {
                coolDownTime[i] =
                    Mathf.Max(0f, coolDownTime[i] - Time.deltaTime);
                //Debug.Log("cooldown : " + coolDownTime[i]);

            }
            else if (coolDownTime[i] <= 0)
            {
                slot[i].color = new Color(255, 255, 255, 255);
            }



            //Debug.Log("cooldown : " + coolDownTime[tmp]);
        }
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

            player.handHold = false;
        }
        else if (other.CompareTag("Player"))
        {
            //player.HP -= 10;
            Transform child = transform.Find("Cube(Clone)");
            DestroyToServer(child);
            timer = 0;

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

    /*Mark spawn sync but position not sync 
    2.client can't spawn*/


    [ServerRpc]
    public void castSkill(int id, Vector3 pos)
    {
        //SkillObjectable skill = Database.GetSkillByID(id);
        ClassScriptableObject classSO = player.scriptClass.classScriptableObject;

        //Maybe use array of classSO skill for Reload timing for another skill on a class and then use void update skill for run cooldown 
        Debug.Log("Cast Skill");
        if (classSO == null)
        {
            Debug.Log("You haven't class Please Select Class");
            return;
        }
        //Debug.Log("Cast Skill: " + classSO.skill[id].name); อ้างอิง.name จากชื่อไฟล์

        pos.y += 1.6f;
        pos.x += 0.7f;

        if (player.handHold)
        {
            Debug.Log("You can't cast skill because you have hand hold");
            return;
        }
        if (coolDownTime[id] > 0)
        {
            //tmp = id;
            Debug.Log("You can't cast skill because you have cooldown : " + coolDownTime[id]);
            return;
        }

        if (classSO.skill[id].Prefab != null)
        {
            GameObject obj = Instantiate(classSO.skill[id].Prefab, pos, transform.rotation);
            obj.transform.SetParent(transform);
            ServerManager.Spawn(obj);
            CastSkillToClient(obj, pos,id);
        } 
        
        player.HP.Value -= classSO.skill[id].manaCost;
        player.handHold = true;
        player.skillID = id;
        tmp[id] = id;
        coolDownTime[id] = classSO.skill[id].cooldown;
        Debug.Log("cooldown : " + classSO.skill[id].cooldown);
        slot[id].color = new Color32(70, 67, 67, 255);

    }

    [ObserversRpc(BufferLast = true)]
    public void CastSkillToClient(GameObject obj, Vector3 pos, int id)
    {
        obj.transform.SetParent(transform);
        obj.transform.position = pos;
        player.handHold = true;
        player.skillID = id;


        //activateSkill(obj);
    }


}

