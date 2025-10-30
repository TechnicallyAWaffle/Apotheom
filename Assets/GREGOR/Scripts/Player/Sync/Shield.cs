using FishNet.Component.Spawning;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using GameKit.Dependencies.Utilities;
using System;
using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using PurrNet;

/**
 * Controls and syncs player healths across the network
 * Also sends events to the Image of the HealthBar on the InfoBar to update its graphic
 * 
 * To use this class, call Set/ChangeHealthServer() from any client, try not to touch anything else
 */
public class Shield : NetworkIdentity
{
    [Header("Settings")]
    // the arbitrary max "value" of your shield
    [SerializeField] private float maxShield;
    // the amount of time after shielding before you can shield again
    [SerializeField] private float shieldCooldown;
    // the amount of time after shielding that you are parrying
    [SerializeField] private float parryTime;
    // the amount of time after a first successful parry that you are still considered parrying
    [SerializeField] private float parryExtendTime;

    // colors: Inactive -> Parry -> Active
    [SerializeField] private Color[] colors;

    [Header("Reference")]
    [SerializeField] private MeshRenderer shieldVisual;
    [SerializeField] private Image shieldBar;
    
    // actual variables
    [Header("Debug (don't touch)")]
    [SerializeField] private ShieldState state;
    [SerializeField] private bool shieldButton;
    private readonly SyncVar<float> shield = new SyncVar<float>();
    private enum ShieldState { Ready, Cooldown, Active, Parry, ParryExtend }

    protected override void OnSpawned()
    {
        /*
        base.OnSpawned();
        shield.OnChange += UpdateShieldBar;
        if(!IsOwner) return;
        state = ShieldState.Ready;
        SetShield(maxShield);        
        */
    }

    private void UpdateShieldBar(float prev, float next, bool asServer)
    {
        // i think prev and next can be used to lerp in the future that'd be cool
        shieldBar.fillAmount = next / maxShield;
    }

    public void ShieldInputHandler(bool active)
    {
        shieldButton = active;
    }
    
    void Update()
    {
        if(!isOwner) return;

        // shield enter
        if(GetComponent<PlayerDeath>().playerState.value == PlayerDeath.PlayerState.Body && shieldButton && state == ShieldState.Ready && shield.Value > 0f)
        {
            StopCoroutine(EndShield());

            StartCoroutine(StartShield());
        }
        // normal shield exit
        else if(!shieldButton && state == ShieldState.Active)
        {
            StopCoroutine(StartShield());
            StopCoroutine(ParryExtend());

            StartCoroutine(EndShield());
        }
        // parried shield exit
        else if(!shieldButton && (state == ShieldState.Parry || state == ShieldState.ParryExtend))
        {
            StopCoroutine(StartShield());
            StopCoroutine(ParryExtend());

            SetShieldVisualServer(false);
            state = ShieldState.Ready;
        }

        UpdateColor();
    }

    private void UpdateColor()
    {
        switch(state)
        {
            case ShieldState.Cooldown:
            case ShieldState.Ready:
                shieldBar.color = colors[0];
                break;
            case ShieldState.Parry:
            case ShieldState.ParryExtend:
                shieldBar.color = colors[1];
                break;
            case ShieldState.Active:
                shieldBar.color = colors[2];
                break;
        }
    }

    // the very first thing DamageTaker calls when it receives damage
    // returns true if the shield is active, false otherwise
    public DamageTaker.DamageType TakeDamageIfActive(float amount)
    {
        switch(state)
        {
            // inactive states
            case ShieldState.Ready:
                return DamageTaker.DamageType.Health;
            case ShieldState.Cooldown:
                return DamageTaker.DamageType.Health;
            
            // active states
            case ShieldState.Parry:
                // parry successful
                StopCoroutine(StartShield());
                StartCoroutine(ParryExtend());
                goto case ShieldState.ParryExtend;
            case ShieldState.ParryExtend:
                return DamageTaker.DamageType.Parry;
            case ShieldState.Active:
                // shield active
                SetShield(shield.Value - amount);
                if(shield.Value <= 0)
                {
                    shield.Value = 0;
                    StartCoroutine(EndShield());
                }
                return DamageTaker.DamageType.Shield;
        }
        // should never happen, but we need this for it to compile
        return DamageTaker.DamageType.Health;
    }

    /*
     * actual shield logic
     */
    // what happens after dropping a shield
    // shield cooldown -> ready timer -> done
    IEnumerator EndShield()
    {
        SetShieldVisualServer(false);

        state = ShieldState.Cooldown;
        yield return new WaitForSeconds(shieldCooldown);
        state = ShieldState.Ready;
    }

    // what happens after raising a shield
    // parry (if parry, then parry extend) -> active
    IEnumerator StartShield()
    {
        SetShieldVisualServer(true);

        state = ShieldState.Parry;
        yield return new WaitForSeconds(parryTime);
        state = ShieldState.Active;
    }

    // what happens when parry is successful
    // parry extend -> active
    IEnumerator ParryExtend()
    {
        state = ShieldState.ParryExtend;
        yield return new WaitForSeconds(parryExtendTime);
        state = ShieldState.Active;
    }

    /**
     * Server shield visual sync things
     */
    [ServerRpc]
    public void SetShieldVisualServer(bool active)
    {
        SetShieldVisualObserver(active);
    }
    [ObserversRpc]
    private void SetShieldVisualObserver(bool active)
    {
        shieldVisual.enabled = active;
    }

    [ServerRpc] public void SetShield(float amount)
    {
        // Debug.Log("Reduce health SERVER RPC");
        shield.Value = amount;
    }
}
