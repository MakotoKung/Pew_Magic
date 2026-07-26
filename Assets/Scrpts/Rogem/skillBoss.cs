using UnityEngine;
using FishNet.Object;

public class skillBoss : NetworkBehaviour
{
    //This script is Spawn skill bosss only not control skill How to skill has move
    private void Awake() { }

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
    private void laserSpawn()//Skill 1
    {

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
