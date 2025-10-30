using UnityEngine;

// the internal data structure for status effects
// nobody but this class will access it
 
[System.Serializable]
public class StatusEffect
{
    public StatusEffectConfig.StatusEffectEnum effectType;
    public float duration;
    public virtual void OnActivate() {}
    public virtual void OnDeactivate() {}
}