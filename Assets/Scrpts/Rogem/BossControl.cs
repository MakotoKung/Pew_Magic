using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using FishNet.Object;

public class BossControl : NetworkBehaviour
{

    public List<Player_Move> _Player;
    private Dictionary<Player_Move, int> damageTaken = new Dictionary<Player_Move, int>(); //<_player,damage>
    private Animator animation;
    public bool actionState;
    private int hp;

    private void Start()
    {
        animation = GetComponent<Animator>();
        hp = 100;

    }

    private void Update()
    {
        //Make how to trigger and add damage to boss from player
        if (_Player.Count > 0)
        {
            //AI agent
            foreach (var p in damageTaken.Keys.ToList())
            {
                Debug.Log($"Damage: {damageTaken[p]}");
            }
        }
    }

    //Check everytimes is triggerExit
    public void CheckPlayer(BoxCollider box)
    {
        if (_Player.Count <= 0)
        {

            animation.SetTrigger("idle");

        }
        else
        {
            //animation.SetTrigger("isAttack");
        }
    }

    public void applyDamagePlayer(Player_Move player, int damage)
    {
        if (player != null)
        {
            if(damageTaken.ContainsKey(player))
            {
                damageTaken[player] += damage;
            }
            else
            {
                damageTaken.Add(player, damage);
            }
        }
        hp -= damage;
        Debug.Log($"Boss_hp: {hp}");
    }

    
}
