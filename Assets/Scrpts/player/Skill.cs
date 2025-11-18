using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;

public class Skill : NetworkBehaviour
{
    private Player_Move cam;
    [SerializeField] private GameObject CubePrefab;

    void Start()
    {
        cam = GetComponent<Player_Move>();
        
    }
    [ServerRpc]
    public void fireBall(Vector3 position)
    {
        double damage = 10;
        position.y += 3;
        
        GameObject cube = Instantiate(CubePrefab, position, Quaternion.identity);
        cube.transform.SetParent(transform);
        ServerManager.Spawn(cube);

        
    }
    /*[ObserverRpc]
    public void test(Vector3 ps)
    {
        Spawn(cube)
    }*/
}
