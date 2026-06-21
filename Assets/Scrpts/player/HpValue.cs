using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Managing.Server;

public class HpValue : NetworkBehaviour
{
    //This Script for show Hp value in UI On client only
    private TextMeshProUGUI textHp;
    private Player_Move player;
    int lastHp;

    void Start()
    {
        
        textHp = GetComponent<TextMeshProUGUI>();
        player = GetComponentInParent<Player_Move>();
        lastHp = player.HP.Value;
        textHp.text =lastHp.ToString();


    }

    
    void Update()
    {
        if (!IsOwner)
        {
            textHp.gameObject.SetActive(false);
        }

        if (lastHp != player.HP.Value)
        {
            textHp.text = player.HP.Value.ToString();
            lastHp = player.HP.Value;
        }

        

    }
}
