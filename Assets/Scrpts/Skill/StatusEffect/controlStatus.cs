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


    //A lot of that Hard for it
    public void Update()
    {
        if (status == null) return;
        //Loop countDown time of status
        if (status == null || remove == null) return;
        foreach (var effect in status.Keys.ToList())
        {
            //Effect has key is fileEffect , value is duration 
            Debug.Log($"has Effect: {effect}, Duration: {status[effect]}");
            status[effect] -= Time.deltaTime;
            if (status[effect] < 0f) remove.Add(effect);


        }
        foreach (statusEffect effect in remove)
        {
            status.Remove(effect);
            Stack.Remove(effect);

        }
        remove.Clear();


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

    public void ApplyStatusEffect(Collider other, statusEffect effect, float duration, controlStatus caster)
    {
        // Implementation for applying a status effect to the target
        //Working
        controlStatus anothor = other.GetComponent<controlStatus>();

        if (anothor.status.ContainsKey(effect))
        {
            anothor.status[effect] += duration;
            

        }
        else
        {
            anothor.status.Add(effect, duration);
            
        }
        //Can Up stack to Player when Trigger next let Make skill 3 for bloodCaster
        if (caster != null){
            if (caster.status.ContainsKey(effect)) caster.Stack[effect] += 1;
            else caster.Stack[effect] += 1;
        }
    }

}
