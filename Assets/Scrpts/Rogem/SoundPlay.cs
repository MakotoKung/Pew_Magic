using UnityEngine;

public class BossMusicPlayer : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip phase1Music;     // ไฟล์เพลง Phase 1
    [SerializeField] private AudioClip phase2Music;     // ไฟล์เพลง Phase 2
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 1f;   // ระดับความดัง
    [SerializeField] private bool spatialAudio = true; // เปิดใช้งานเสียงแบบ 3D หรือไม่

    [Header("Boss HP Reference (เชื่อมต่อกับระบบเลือดของบอส)")]
    

    private AudioSource audioSource;
    private bool isPhase2Started = false; // ตัวเช็คว่าเปลี่ยนเป็นเพลงเฟส 2 หรือยัง

    private BossControl BControl;
    private int MAXHP; // ค่าปัจจุบันของ HP ของบอส (ต้องอัปเดตจากระบบเลือดของบอส)

    private void Start()
    {
        // 1. ตรวจสอบและสร้าง AudioSource Component อัตโนมัติ
        BControl = GetComponent<BossControl>();
        MAXHP = BControl.getHp();
        Debug.Log($"BossMusicPlayer: MAXHP ของบอสคือ {MAXHP}");
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 2. ตั้งค่า AudioSource พื้นฐาน
        audioSource.volume = musicVolume;
        audioSource.loop = true;

        if (spatialAudio)
        {
            audioSource.spatialBlend = 1.0f; // 3D
            audioSource.minDistance = 5f;
            audioSource.maxDistance = 30f;
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        }
        else
        {
            audioSource.spatialBlend = 0.0f; // 2D
        }

        // 3. เริ่มเล่นเพลง Phase 1 ทันทีที่ Spawn
        if (phase1Music != null)
        {
            audioSource.clip = phase1Music;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("ยังไม่ได้ใส่ไฟล์เพลง Phase 1 ครับ!");
        }
    }

    private void Update()
    {
        // ถ้ายังไม่ได้เปลี่ยนเป็น Phase 2 ให้เช็คเงื่อนไขเลือด
        if (!isPhase2Started)
        {
            // ป้องกัน Error กรณีที่ BControl ยังไม่ถูกเชื่อมต่อ
            if (BControl == null) return;

            float currentHp = BControl.getHp();

            // เช็คเผื่อกรณี MAXHP เป็น 0 เพื่อป้องกันการหารด้วยศูนย์ (Division by Zero)
            if (MAXHP <= 0) return;

            float hpPercentage = (currentHp / MAXHP) * 100f;

            // [แนะนำ] ใส่ Debug ตัวนี้ไว้ดูค่าจริงใน Console ตอนเล่นเกม
            // Debug.Log($"Current HP: {currentHp} | Max HP: {maxHP} | HP %: {hpPercentage}%");

            // ถ้าเลือดลดลงเหลือ 65% หรือต่ำกว่า
            if (hpPercentage <= 65f)
            {
                SwitchToPhase2();
            }
        }
    }

    // ฟังก์ชันสำหรับเปลี่ยนไปเล่นเพลง Phase 2
    private void SwitchToPhase2()
    {
        isPhase2Started = true;

        // หยุดเพลง Phase 1 ทันที
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        // เปลี่ยน Clip เป็น Phase 2 แล้วกด Play ต่อเนื่อง (Loop)
        if (phase2Music != null)
        {
            audioSource.clip = phase2Music;
            audioSource.Play();
            Debug.Log("Boss เปลี่ยนเข้าสู่ Phase 2: เปลี่ยนเพลงเรียบร้อย!");
        }
        else
        {
            Debug.LogWarning("ยังไม่ได้ใส่ไฟล์เพลง Phase 2 ครับ!");
        }
    }


    private void OnDestroy()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}