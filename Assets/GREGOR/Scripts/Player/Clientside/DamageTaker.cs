using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

/**
 * Handles routing of damage-taking information
 * Notifies shield if we have taken damage, or health if our shield is inactive
 */
public class DamageTaker : MonoBehaviour
{
    public enum DamageType
    {
        Health,
        Shield,
        Parry
    }

    private Shield shield;
    private Health health;
    private bool invulnerable;

    void Start()
    {
        shield = GetComponent<Shield>();
        health = GetComponent<Health>();
        invulnerable = false;
    }

    // used for all times the player takes damage
    // returns the DamageType corresponding to the way we absorbed the damage
    public DamageType TakeDamage(float amount)
    {
        if (invulnerable) return DamageType.Shield;
        Debug.Log("Taking damage: " + amount);

        DamageType damageType = shield.TakeDamageIfActive(amount);
        if (damageType.Equals(DamageType.Health)) // if our shield didn't tank it, forward it to the health
            health.ChangeHealthServer(amount);
        return damageType;
    }

    public void SetInvulnerable(bool invulnerable)
    {
        this.invulnerable = invulnerable;
    }
}
