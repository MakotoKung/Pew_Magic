using UnityEngine;
using FishNet.Object;

public class meteorSpawn : NetworkBehaviour
{
    public GameObject prefabToSpawn;
    public int spawnCount = 5;
    public float radius = 10f;
    public int randomSeed = 1234; // กำหนด seed เพื่อให้สุ่มเหมือนเดิมทุกครั้ง

    void Start()
    {
        Random.InitState(randomSeed); // ตั้งค่า seed

        for (int i = 0; i < spawnCount; i++)
        {
            // สุ่มตำแหน่งในวงกลม (บนพื้นราบ)
            Vector2 randomCircle = Random.insideUnitCircle * radius;
            Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            /*Change ServermanagerSpawn ->*/ Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

            //ToGround.cs have in meteor prefab, it will move to ground when spawn//
        }
    }
}