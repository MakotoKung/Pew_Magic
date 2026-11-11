using UnityEngine;
using UnityEngine.UI; // หรือใช้ TMPro ถ้าใช้ TextMeshPro
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class InteractableObject : NetworkBehaviour
{
    [Header("UI Settings")]
    [SerializeField] private GameObject prefabToSpawn;      // ลาก Prefab ที่ต้องการ Spawn มาใส่ (ต้องมี NetworkObject Component)
    private Vector3 spawnOffset = new Vector3(20f, 10f, 20f);
    [SerializeField] private GameObject pressFUI; // ลาก UI ปุ่ม Press F มาใส่ตรงนี้

    private bool isPlayerInRange = false;
    private GameObject localPlayerObject;

    private void Start()
    {
        
        // ปิด UI ตั้งแต่เริ่มต้น
        if (pressFUI != null)
            pressFUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. เช็คว่าเป็น Player หรือไม่ (ดูจาก Tag หรือ Component)
        if (other.CompareTag("Player"))
        {
            // 2. เช็คว่าเป็น Player ของ "Client ตัวเอง" จริงๆ หรือไม่ (กรณี Multiplayer)
            // ตัวอย่างนี้สมมติว่าใช้ Netcode เช็ค NetworkObject ของตัวเอง
            NetworkObject nob = other.GetComponent<NetworkObject>();
            if (nob != null && !nob.IsOwner)
            {
                return; // ถ้าไม่ใช่ Player ของเราเอง ให้ข้ามไปเลย ปุ่มจะไม่ขึ้นฝั่งคนอื่น
            }

            isPlayerInRange = true;
            localPlayerObject = other.gameObject;

            // แสดง UI เฉพาะเครื่องนี้
            if (pressFUI != null)
                pressFUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.gameObject == localPlayerObject)
        {
            isPlayerInRange = false;
            localPlayerObject = null;

            // ซ่อน UI เมื่อเดินออกจาก Zone
            if (pressFUI != null)
                pressFUI.SetActive(false);
        }
    }

    private void Update()
    {
        // ถ้าอยู่ในระยะ และกดปุ่ม F ให้ทำงาน
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            PerformInteraction();
            CmdRequestSpawn();
        }
    }

    private void PerformInteraction()
    {
        Debug.Log("Interacted with " + gameObject.name);
        // เขียน Code สิ่งที่จะเกิดขึ้น เช่น เปิดประตู, เก็บของ

        // ถ้าเป็น Multiplayer อาจจะต้องส่ง ServerRpc ไปบอก Server ต่อตรงนี้
    }
    [ServerRpc(RequireOwnership = false)]
    private void CmdRequestSpawn()
    {
        if (prefabToSpawn == null) return;

        // คำนวณตำแหน่ง Spawn จากตำแหน่งปัจจุบันของ Object + Vector3 Offset ที่ตั้งไว้
        // transform.TransformDirection ช่วยให้ Offset หมุนไปตามทิศทางของ Object ด้วย (ถ้าไม่อยากให้หมุนตาม ใช้ transform.position + spawnOffset ปกติได้เลย)
        Vector3 spawnPos = transform.position + spawnOffset;
        Quaternion spawnRot = transform.rotation;
        
        GameObject spawnedObj = Instantiate(prefabToSpawn, spawnPos, spawnRot);

        NetworkObject netObj = spawnedObj.GetComponent<NetworkObject>();
        if (netObj != null)
        {
            ServerManager.Spawn(netObj);
        }
    }
}