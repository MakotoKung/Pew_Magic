using UnityEngine;
using FishNet.Object;
using System.Collections.Generic;

public class skillBoss : NetworkBehaviour
{
    //This script is Spawn skill bosss only not control skill How to skill has move
    //1.laser,,3.MetorRain,4.Fireball follow player
    public List<GameObject> Object; //#0 = Laser
    private BossControl bossControl;
    private void Awake() {
        bossControl = GetComponent<BossControl>();
    }

     private void Update() { }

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
    public void laserSpawn()//Skill 1
    {
        //Add cooldown for skill 
        //How to spawn 
        //#1
        GameObject obj = Instantiate(Object[0], bossControl.laserPoint[0].position, bossControl.laserPoint[0].rotation );
        obj.transform.position = new Vector3(0f,-1.2f, 0f);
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
        


    }
    private void healingSpawn()//Skill 2
    {

    }
    private void magicCircleSpawn()//skill 3
    {

    }
    private void hommingSpawn(Transform target)//Skill 4
    {
        //Use List of player to get target position and send to fireball
        //By _Player[].transform.position this is pos of player reference(realtime pos)
    }
}
