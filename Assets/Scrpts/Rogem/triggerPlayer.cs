using UnityEngine;

public class triggerPlayer : MonoBehaviour
{
    BoxCollider boxCollider;
    private BossControl bossControl;
    private findPlayer findPlayer;
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        bossControl = GetComponentInParent<BossControl>();

    }
    
    void Update()
    {
        
    }
    //onTriggerStay has high spec because recall func every frame
    //Fix can't List player is Null on BossControl
    private void OnTriggerEnter(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Player"))
        {
            bossControl.AddPlayer(player);
            //boxCollider.size = new Vector3(1.5f,1.05f,1.5f); //defualt 60,1.5,70
            //CheckPlayer(boxCollider);
            Debug.Log($"Player entered the trigger zone. {player.name}, Count:");
            Debug.Log(other.transform.root.name);
            //findPlayer.followPlayer();

        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        if (other.CompareTag("Player"))
        {
            bossControl.RemovePlayer(player);
            //CheckPlayer(boxCollider);
            //boxCollider.size = new Vector3(1.2f, 1.05f, 1.2f); //defualt 1.2, 1.05, 1.2
            Debug.Log($"Player exited the trigger zone. {player.name}");
            Debug.Log(other.transform.root.name);

        }
    }


}
