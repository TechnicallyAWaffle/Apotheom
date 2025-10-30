using PurrNet;
using System;
using System.Globalization;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/**
 * Controls and syncs player healths across the network
 * Also sends events to the Image of the HealthBar on the InfoBar to update its graphic
 * 
 * To use this class, call Set/ChangeHealthServer() from any client, try not to touch anything else
 */
public class Health : NetworkIdentity
{
    public readonly SyncVar<float> health = new SyncVar<float>();
    [SerializeField] private Image healthBar;
    [SerializeField] public float startingHealth;

    protected override void OnSpawned()
    {
        base.OnSpawned();
        health.onChanged += UpdateHealthBar;
        if (!isOwner) return;
        SetHealthServer(startingHealth);
    }

    private void UpdateHealthBar(float prev, float next, bool asServer)
    {
        // i think prev and next can be used to lerp in the future that'd be cool
        healthBar.fillAmount = next / 100f;
        if(IsOwner && next <= 0f) GetComponent<PlayerDeath>().Die();
    }

    [ServerRpc] public void ChangeHealthServer(float amount)
    {
        health.Value -= amount;
    }
    [ServerRpc(RequireOwnership = false)] public void SetHealthServer(float amount)
    {
        health.Value = amount;
    }
}
