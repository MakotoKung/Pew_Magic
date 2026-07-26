using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;
using System.Linq;


public class controlStatus : MonoBehaviour
{
    public Dictionary<statusEffect, float> status = new Dictionary<statusEffect, float>();
    public Dictionary<statusEffect, int> Stack = new Dictionary<statusEffect, int>();
    public List<statusEffect> remove;
    public float durations = 0f;
    public bool buffing = false;
    private Player_Move Owner;

    public void Start()
    {
        
        
    }
    //A lot of that Hard for it
    public void Update()
    {
        
        //Loop countDown time of status
        if (status == null || remove == null) return;
        foreach (var effect in status.Keys.ToList())
        {
            //Effect has key is fileEffect , value is duration 
            //Debug.Log($"has Effect: {effect}, Duration: {status[effect]}");
            
            status[effect] -= Time.deltaTime;

            if (status[effect] < 0f)
            {
                remove.Add(effect);
            }
            


        }
        //Stack Not clear when duration timeout
        foreach (statusEffect effect in remove)
        {
           
            status.Remove(effect);
            Stack.Remove(effect);
            
        }
        remove.Clear();

        if(buffing)
        {
            durations -= Time.deltaTime;
            Debug.Log($"durations: {durations}");
        }
        if(buffing && durations <=0)
        {
            Owner.moveSpeed = 5.0f;
            Owner.maxStamina = 120f;
            buffing = false;
        }

        
        

        /*
        foreach (statusEffect effect in remove){
            if (status.ContainsKey(effect))
            {
                status.Remove(effect);
                Debug.Log("Remove!!");
            }
        }
        */

    }

    public void ApplyStatusEffect(Collider other, statusEffect effect, float duration, Player_Move caster)
    {
        // Implementation for applying a status effect to the target
        //Working
        controlStatus anothor = other.GetComponent<controlStatus>();
        controlStatus player = caster.GetComponent<controlStatus>();

        if (anothor.status.ContainsKey(effect))
        {
            anothor.status[effect] += duration;
            player.Stack[effect] += 1;
            Debug.Log("caster Stack: " + player.Stack[effect]);

        }
        else
        {
            anothor.status.Add(effect, duration);
            player.Stack.Add(effect,1);

        }
        //Can Up stack to Player when Trigger next let Make skill 3 for bloodCaster
        //Let use stack to use skill 3 for bloodCaster. Find how to send effect on GetStackCount;
        
    }

    public void BC_Recieve(string name, Player_Move player)
    {
        foreach (var effect in Stack.Keys)
        {
            if (effect.statusName == name)
            {
                player.HP.Value += (int)(Stack[effect] * 2.5f);
                remove.Add(effect);
            }
        }

    }
    
    public void BC_lord(string name, Player_Move player)
    {
        player.moveSpeed *= 1.20f;
        player.maxStamina *= 1.10f;
        durations = 15f;
        Owner = player;
        buffing = true;
        
    }

}
