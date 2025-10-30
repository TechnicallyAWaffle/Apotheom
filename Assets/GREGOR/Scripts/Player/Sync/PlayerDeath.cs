using System.Collections;
using System.Collections.Generic;
using PurrNet;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;

public class PlayerDeath : NetworkIdentity
{
    [Header("Settings")]
    [SerializeField]
    [Tooltip("After you become a ball, the duration of your inputs being disabled")]
    private float becomeBallDisableTime;
    [SerializeField]
    [Tooltip("After you become a body, the duration of your inputs being disabled")]
    private float becomeBodyDisableTime;
    [SerializeField]
    [Tooltip("The range of the slow revive over time")]
    private float reviveRange;
    [SerializeField]
    [Tooltip("The time it takes to proximity revive a player")]
    private float reviveTime;

    [Header("Reference variables")]
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject rangeIndicator;
    [SerializeField]
    [Tooltip("Names of every InputAction we want to keep while we're a ball")]
    private string[] actionsDuringBall;
    [SerializeField]
    [Tooltip("Every gameObject we want to disable while we're a ball")]
    private GameObject[] objectsDisableDuringBall;

    // actual variables
    public enum PlayerState
    {
        Body,
        Ball,
        Melded
    }
    public readonly SyncVar<PlayerState> playerState = new SyncVar<PlayerState>();

    public delegate void PlayerDied();
    // notifies gameobjects when the player dies
    // specifically, enemies must find a different target when player dies, so they need to know
    public event PlayerDied onPlayerDeath;

    private Dictionary<PlayerDeath, float> playerReviveTimes = new Dictionary<PlayerDeath, float>();

    // referenced by the input handler when checking if we're locked out of actions still (e.g. just revived, just died)
    public bool inputsLocked = false;
}
