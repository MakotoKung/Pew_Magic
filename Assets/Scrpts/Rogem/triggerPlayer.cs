using UnityEngine;

public class triggerPlayer : BossControl
{
    BoxCollider boxCollider;
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();

    }
    
    void Update()
    {
        
    }
    //onTriggerStay has high spec because recall func every frame
    private void OnTriggerEnter(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Player"))
        {
            _Player.Add(player);
            //boxCollider.size = new Vector3(1.5f,1.05f,1.5f); //defualt 60,1.5,70
            //CheckPlayer(boxCollider);
            Debug.Log($"Player entered the trigger zone. {player}");
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Player"))
        {
            _Player.Remove(player);
            //CheckPlayer(boxCollider);
            //boxCollider.size = new Vector3(1.2f, 1.05f, 1.2f); //defualt 1.2, 1.05, 1.2
            Debug.Log($"Player exited the trigger zone. {player}");
           
        }
    }
}
