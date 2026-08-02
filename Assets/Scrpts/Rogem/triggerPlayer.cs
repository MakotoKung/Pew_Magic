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
            Debug.Log($"Player entered trigger . {player.name}");
            //Debug.Log(other.transform.root.name);
            

        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player_Move player = other.GetComponent<Player_Move>();
        
        if (other.CompareTag("Player"))
        {
            bossControl.RemovePlayer(player);
            
            Debug.Log($"Player exited trigger . {player.name}");
            //Debug.Log(other.transform.root.name);

        }
    }


}
