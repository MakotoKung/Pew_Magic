using UnityEngine;

public class damageEnter : MonoBehaviour
{
    public int damage;


    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (player == null) return;
        if (other.CompareTag("Player"))
        {
            player.HP.Value -= damage;
            

        }
        Debug.Log($"Trigger: {player.HP.Value}");
    }
}
