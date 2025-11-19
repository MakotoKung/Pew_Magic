using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;

public class Skill : NetworkBehaviour
{
    private Player_Move cam;
    [SerializeField] private GameObject CubePrefab;
    private Vector3 Position;
    private int SkillAction = -1;
    private int timer = 0;

    void Start()
    {
        cam = GetComponent<Player_Move>();
        
        
    }
    
    void Update()
    {
        
       //Position += transform.forward + 20f * Time.deltaTime;   
    }
    [ServerRpc]
    public void fireBall(Vector3 position)
    {
        double damage = 10;
        position.y += 3;
        
        GameObject cube = Instantiate(CubePrefab, position, Quaternion.identity);
        cube.transform.SetParent(transform);
        ServerManager.Spawn(cube);
        Position = position;
        
        //Spawn(cube);
    }

    
    public int shootFireball()
    {
        int distance = 20;

        return distance;
    }
    
    public int SelectTimer()
    {
        int distance =-1;
        switch(SkillAction){
            case 0:
                distance = shootFireball();
                Debug.Log($"Distanec {shootFireball()}");
                break;
        }
        return distance;
    }
    
    
    public int SendSkillToServer(int id)
    {
        SkillAction = id;
        return SkillAction;
    }
   
}
