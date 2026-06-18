using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HpValue : MonoBehaviour
{
    //This Script for show Hp value in UI On client only
    private TextMeshProUGUI textHp;
    private Player_Move player;
    int lastHp;

    void Start()
    {
        textHp = GetComponent<TextMeshProUGUI>();
        player = GetComponentInParent<Player_Move>();
        lastHp = player.HP;
        
    }

    
    void Update()
    {
        if(lastHp != player.HP)
        {
            textHp.text = player.HP.ToString();
            lastHp = player.HP;
        }

        

    }
}
