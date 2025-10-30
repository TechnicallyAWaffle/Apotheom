using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class StatusEffectConfig : MonoBehaviour
{
    [SerializeField] [Tooltip("Configuration for all status effects")] StatusEffectSetting[] statusEffectSettings;
    [SerializeField] [Tooltip("Every status effect that blocks movement")] StatusEffectEnum[] blocksMovement;
    [SerializeField] [Tooltip("Every status effect that blocks firing")] StatusEffectEnum[] blocksFiring;
    [SerializeField] private float consumableMaxDuration;
    
    public static StatusEffectEnum[] blocksMovementStatic;
    public static StatusEffectEnum[] blocksFiringStatic;
    static StatusEffectSetting[] statusEffectSettingsStatic;

    public static Sprite GetSprite(StatusEffectEnum statusEffect)
    {
        foreach (StatusEffectSetting setting in statusEffectSettingsStatic)
        {
            if (setting.statusEffect == statusEffect)
            {
                return setting.sprite;
            }
        }
        return null;
    }

    // return the consumable field if we found the effect
    // otherwise, return false (kinda bad)
    public static bool GetConsumable(StatusEffectEnum statusEffect)
    {
        foreach (StatusEffectSetting setting in statusEffectSettingsStatic)
        {
            if (setting.statusEffect == statusEffect)
                return setting.consumable;
        }
        Debug.LogWarning("StatusEffectConfig.GetConsumable: Status effect not found: " + statusEffect);
        return false;
    }

    public enum StatusEffectEnum
    {
        Taunt,
        Meld,
        Stun
    }

    [Serializable]
    class StatusEffectSetting
    {
        public StatusEffectEnum statusEffect;
        public Sprite sprite;
        [Tooltip("True if each application of this status effect is \"consumable\" (changes refresh behavior)")] public bool consumable;
    }

    void Awake()
    {
        statusEffectSettingsStatic = statusEffectSettings;
        blocksMovementStatic = blocksMovement;
        blocksFiringStatic = blocksFiring;
    }
}
