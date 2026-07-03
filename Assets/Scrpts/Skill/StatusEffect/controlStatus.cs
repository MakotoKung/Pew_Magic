using UnityEngine;
using System.Collections.Generic;
using FishNet.Object;


public class controlStatus : MonoBehaviour
{
     public Dictionary<statusEffect, float> status = new Dictionary<statusEffect, float>();
    public statusEffect e; 
    public float durations = 0f;



    private void Update() {
        if(status == null) return;
        //Loop countDown time of status
        foreach(var effect in status)
        {
            //Effect has key is fileEffect , value is duration 
            //Loop foreach is a effect as Variable as Pair Key on Dictionary;
            Debug.Log($"Has status Effect:{effect}, {effect.Key.statusName}, Duration: {effect.Value}, ");
            //effect.Value -= Time.deltaTime; 
        }
        
        //Loop for update duration
        foreach(var effect in status)
        {
           // effect. -= Time.deltaTime;

        }

     }

    public void ApplyStatusEffect(Collider other, statusEffect effect, float duration)
    {
        // Implementation for applying a status effect to the target
        //Working
        controlStatus anothor = other.GetComponent<controlStatus>();
        
        
        anothor.status.Add(effect, duration);
        e = effect;
        durations = duration;
        /*
        if (another.status.ContainsKey(effect))
        {
            another.status[effect] += duration;
            return;
        }
        another.status.Add(effect, duration);
        */
        


    }
}
