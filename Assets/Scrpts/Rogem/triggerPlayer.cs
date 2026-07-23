using UnityEngine;

public class triggerPlayer : BossControl
{
    
    void Start()
    {
        

    }
    
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Player"))
        {
            _Player.Add(player);
            actionState = true;
            Debug.Log($"Player entered the trigger zone. {player}");
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Player"))
        {
            _Player.Remove(player);
            Debug.Log($"Player exited the trigger zone. {player}");
           
        }
    }
}
