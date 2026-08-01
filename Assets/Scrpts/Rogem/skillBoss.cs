using UnityEngine;
using FishNet.Object;
using FishNet.Connection;
using System.Collections.Generic;

public class skillBoss : NetworkBehaviour
{
    //This script is Spawn skill bosss only not control skill How to skill has move
    //1.laser,,3.MetorRain,4.Fireball follow player
    public List<GameObject> Object; //#0 = Laser
    private BossControl bossControl;
    private float[] skillCooldown = new float[4];
    float skill1 = 20f;
    float skill2 = 5f;
    float skill3 = 0f;
    bool spin = false;
    float spinTime = 10f;

    private void Awake()
    {
        bossControl = GetComponent<BossControl>();

        skillCooldown[0] = skill1;
        skillCooldown[1] = skill2;
        skillCooldown[2] = skill3;
        skillCooldown[0] = 0f;
    }

    private void Update()
    {
        if (!IsServer) return;
        for (int cooldown = 0; cooldown < 4; cooldown++)
        {
            if (skillCooldown[cooldown] > 0f)
            {
                skillCooldown[cooldown] -= Time.deltaTime;
            }

        }

        if (spin && spinTime > 0)
        {
            transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y + 15f * Time.deltaTime, 0f);
            spinTime -= Time.deltaTime;
            if (spinTime <= 0)
            {
                spin = false;
                spinTime = 10f;
                bossControl.setAction(false);
            }
        }

    }

    //Skill 1,2,3,4
    /*
     1.Laser from FrontSide
     2.Healling
     3.Spawn Magic circle on ground and Bomb //a little Diffcult
     4.Fire a ball Follow player //Very Difficult because IDK How follow Player 
     How follow Player in Unity 3D
     Send transform position of player then Fireball move to player position because transform can update every frame;
     Call this send referecne ;
    */
    public float getSkillCooldown(int index)//index is skill number 0,1,2,3
    {
        return skillCooldown[index];
    }

    public void laserSpawn()//Skill 1
    {
        //Add cooldown for skill 
        //How to spawn 
        //#1
        if (skillCooldown[0] > 0f) return;

        GameObject obj = Instantiate(Object[0], bossControl.laserPoint[0].position, bossControl.laserPoint[0].rotation);
        obj.transform.position = new Vector3(0f, -1.2f, 0f);
        obj.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
        obj.transform.SetParent(bossControl.laserPoint[0], false); //Suscess
        //#2
        GameObject obj2 = Instantiate(Object[0], bossControl.laserPoint[1].position, bossControl.laserPoint[1].rotation);
        obj2.transform.position = new Vector3(0f, 0.6f, 0f);
        obj2.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        obj2.transform.SetParent(bossControl.laserPoint[1], false);
        //#3
        GameObject obj3 = Instantiate(Object[0], bossControl.laserPoint[2].position, bossControl.laserPoint[2].rotation);
        obj3.transform.position = new Vector3(0f, 0.6f, 0f);
        obj3.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        obj3.transform.SetParent(bossControl.laserPoint[2], false);
        //#4
        GameObject obj4 = Instantiate(Object[0], bossControl.laserPoint[3].position, bossControl.laserPoint[3].rotation);
        obj4.transform.position = new Vector3(0f, 0.6f, 0f);
        obj4.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        obj4.transform.SetParent(bossControl.laserPoint[3], false);
        ServerManager.Spawn(obj);
        ServerManager.Spawn(obj2);
        ServerManager.Spawn(obj3);
        ServerManager.Spawn(obj4);

        skillCooldown[0] = skill1;
        spin = true;
        bossControl.setAction(true);


    }
    public void meteorSpawn()//skill 3
    {
        if (skillCooldown[1] > 0f) return;
        int spawnCount = 15;
        float radius = 20f;
        int randomSeed = Random.Range(1, 3000);


        Random.InitState(randomSeed); // ตั้งค่า seed
        var playerList = bossControl.getPlayerList();
        if (playerList == null) return;
        for (int i = 0; i < spawnCount; i++)
        {
            // สุ่มตำแหน่งในวงกลม (บนพื้นราบ)
            Vector2 randomCircle = Random.insideUnitCircle * radius;
            int randomIndex = Random.Range(0, playerList.Count);
            Vector3 spawnPos = playerList[randomIndex].transform.position + new Vector3(randomCircle.x, 45, randomCircle.y);


            GameObject obj = Instantiate(Object[1], spawnPos, Quaternion.identity);
            ServerManager.Spawn(obj);


        }

        skillCooldown[1] = skill2;
    }
    /*
    public void hommingSpawn()//Skill 4
    {
        //Use List of player to get target position and send to fireball
        //By _Player[].transform.position this is pos of player reference(realtime pos) -> On obj prefab
        var _Player = bossControl.getPlayerList();
        List<int> randomPlayer = new List<int>();
        if (skillCooldown[2] > 0f) return;
        if (_Player == null || _Player.Count == 0) return;
        int randomIndex = Random.Range(0, _Player.Count); //Random index for target player
        if (_Player.Count >= 4) randomIndex = 4;
        Vector3 spawnPos = bossControl.laserPoint[0].position + new Vector3(2f, 0f, 5f);
        //Random Player lockon ;
        while (randomPlayer.Count < randomIndex)
        {
            int rand = Random.Range(0, _Player.Count);
            if (!randomPlayer.Contains(rand))
            {
                randomPlayer.Add(rand);
            }
        }
        for (int i = 0; i < randomIndex; i++)
        {
            GameObject obj = Instantiate(Object[2], spawnPos, Quaternion.identity);
            homming hommingScript = obj.GetComponent<homming>();
            hommingScript.setTarget(_Player[randomPlayer[i]].transform.position);
            ServerManager.Spawn(obj);
        }
    }
    */
     public void testSpawn()
     {


        var _Player = bossControl.getPlayerList();
        if (skillCooldown[2] > 0f) return;
        if (_Player == null || _Player.Count == 0) return;

        int maxSpawn = Mathf.Min(_Player.Count, 4); // จำกัดจำนวนสูงสุดที่ spawn ได้ (หรือปรับตามต้องการ)
        int randomIndex = (_Player.Count == 1) ? 1 : Random.Range(1, maxSpawn + 1); // ถ้ามีคนเดียวให้เป็น 1, ถ้ามากกว่าสุ่ม 1 ถึง maxSpawn

        List<int> randomPlayer = new List<int>();
        Vector3 spawnPos = bossControl.laserPoint[0].position + new Vector3(2f, 0f, 5f);

        // ถ้ามีผู้เล่นคนเดียว
        if (_Player.Count == 1)
        {
            GameObject obj = Instantiate(Object[2], spawnPos, Quaternion.identity);
            homming hommingScript = obj.GetComponent<homming>();
            hommingScript.setTarget(_Player[0]);
            ServerManager.Spawn(obj);
        }
        else
        {
            // สุ่ม index ไม่ซ้ำ
            while (randomPlayer.Count < randomIndex)
            {
                int rand = Random.Range(0, _Player.Count);
                if (!randomPlayer.Contains(rand))
                {
                    randomPlayer.Add(rand);
                }
            }
            // Spawn และ lock เป้าแต่ละคน
            for (int i = 0; i < randomPlayer.Count; i++)
            {
                GameObject obj = Instantiate(Object[2], spawnPos, Quaternion.identity);
                homming hommingScript = obj.GetComponent<homming>();
                hommingScript.setTarget(_Player[randomPlayer[i]]);
                ServerManager.Spawn(obj);
            }
        }
        skillCooldown[2] = skill3;
    }
}
