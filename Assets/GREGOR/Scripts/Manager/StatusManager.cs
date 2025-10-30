using PurrNet;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

// todo: decide if we want to move ALL status logic here, including the effects of the statuses
// i think for now not
public class StatusManager : NetworkIdentity
{
    public class StatusEffectTimer
    {
        public StatusEffect statusEffect;
        public float timeEnd;
        // todo: what if onActivate() behavior depends on stacks? not accessible...
        public int stacks;
    }

    [Header("Reference")]
    [SerializeField] private GameObject statusItemPrefab;
    [SerializeField] private float statusBarSizeLocal;
    private readonly SyncList<StatusEffectTimer> statusEffects = new(true);

    protected override void OnSpawned()
    {
        base.OnSpawned();
        statusEffects.onChanged += RebuildStatusBar;
    }


    void FixedUpdate()
    {
        if(!IsServer) return;

        // Iterate over a copy of the collection to avoid modifying it during iteration
        List<StatusEffectTimer> effectsToRemove = new List<StatusEffectTimer>();
        foreach (StatusEffectTimer effect in statusEffects.Collection)
        {
            if (effect.timeEnd < Time.time)
                effectsToRemove.Add(effect);
        }

        // Remove the expired effects after iteration
        foreach (StatusEffectTimer effect in effectsToRemove)
        {
            statusEffects.Remove(effect);
        }
    }

    // it's slightly inefficient to rebuild the status bar every time it updates.
    // however, i think we'll definitely have other optimizations to make first
    void RebuildStatusBar(SyncListOperation op, int index, StatusEffectTimer oldItem, StatusEffectTimer newItem, bool asServer)
    {
        transform.DestroyChildren();

        // build the dictionary of enum to count
        // this is so we can display the number of stacks of each status effect
        Dictionary<StatusEffectConfig.StatusEffectEnum, int> statusCount = new Dictionary<StatusEffectConfig.StatusEffectEnum, int>();
        foreach(StatusEffectTimer effect in statusEffects.Collection)
        {
            if(statusCount.ContainsKey(effect.statusEffect.effectType))
                statusCount[effect.statusEffect.effectType] += effect.stacks;
            else
                statusCount.Add(effect.statusEffect.effectType, 1);
        }

        // now, actually display it
        foreach(StatusEffectConfig.StatusEffectEnum key in statusCount.Keys)
        {
            GameObject statusItem = Instantiate(statusItemPrefab, transform);
            if(StatusEffectConfig.GetSprite(key) == null)
                Debug.LogError("Status effect " + key + " has no sprite assigned");
            statusItem.GetComponent<StatusItem>().SetImage(StatusEffectConfig.GetSprite(key) == null ? null : StatusEffectConfig.GetSprite(key));
            statusItem.GetComponent<StatusItem>().SetCount(statusCount[key]);
            if(IsOwner) statusItem.GetComponent<StatusItem>().MultiplySize(statusBarSizeLocal);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    // there are two behaviors for this: refresh, and individual apply
    // refresh will refresh the duration of the effect to its max length (defined in StatusEffectConfig)
    // individual apply will treat status effects as individual, and they will individually run out
    public void AddEffect(StatusEffect effect)
    {
        if(StatusEffectConfig.GetConsumable(effect.effectType))
        {
            StatusEffectTimer currentEffect = GetEffect(effect.effectType);
            if(currentEffect == null)
                statusEffects.Add(new StatusEffectTimer() { statusEffect = effect, timeEnd = Time.time + effect.duration, stacks = 1 });
            else
            {
                currentEffect.timeEnd = Time.time + effect.duration;
                currentEffect.stacks += 1;
            }
        }
        else
        {
            // apply independently
            statusEffects.Add(new StatusEffectTimer() { statusEffect = effect, timeEnd = Time.time + effect.duration, stacks = 1 });
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void RemoveEffect(StatusEffectConfig.StatusEffectEnum effect)
    {
        StatusEffectTimer statusEffect = GetEffect(effect);
        if(statusEffect == null)
            return;   
        statusEffect.stacks -= 1;
        if(statusEffect.stacks <= 0)
            statusEffects.Remove(statusEffect);
    }

    [ServerRpc(RequireOwnership = false)]
    public void RemoveAllStacks(StatusEffectConfig.StatusEffectEnum effect)
    {
        foreach(StatusEffectTimer statusEffectTimer in statusEffects.Collection)
        {
            if(statusEffectTimer.statusEffect.effectType == effect)
                statusEffects.Remove(statusEffectTimer);
        }
    }

    private StatusEffectTimer GetEffect(StatusEffectConfig.StatusEffectEnum effect)
    {
        foreach(StatusEffectTimer listEffect in statusEffects.Collection)
        {
            if(listEffect.statusEffect.effectType == effect)
                return listEffect;
        }
        return null;
    }

    // helper for CanMove and CanFire
    // true if we have any status effect specified in blocksMove & blocksFire
    // false otherwise
    private bool ContainsAnyOfEffects(StatusEffectConfig.StatusEffectEnum[] effects)
    {
        foreach(StatusEffectTimer listEffect in statusEffects.Collection)
        {
            if(effects.Contains(listEffect.statusEffect.effectType)) return true;
        }
        return false;
    }

    // true if the player has no status effects that restrict movement
    // false otherwise
    public bool CanMove()
    {
        return !ContainsAnyOfEffects(StatusEffectConfig.blocksMovementStatic);
    }

    // true if the player has no status effects that restrict firing
    // false otherwise
    public bool CanFire()
    {
        return !ContainsAnyOfEffects(StatusEffectConfig.blocksFiringStatic);
    }
}
