using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using FishNet.Connection;
using FishNet.Demo.AdditiveScenes;
using FishNet.Object.Synchronizing;
using Unity.VisualScripting;
using System;

public class Meld : NetworkBehaviour
{
    [SerializeField] [Tooltip("(aimassist angle) How far the angle can be from the object we're targeting and still be targeting it")] private float meldAngle;
    [SerializeField] [Tooltip("Max meld range")] private float meldRange;
    [SerializeField] [Tooltip("Layer to check for meldable things")] private LayerMask meldable;
    // keeps track of which meldable we're hovering over
    private Meldable currentMeldHighlight = null;
    // keeps track of which meldable we're melded to
    private Meldable currentMeld = null;
    private Sight sight;

    void Start()
    {
        sight = GetComponent<Sight>();
    }

    void Update()
    {
        if(!HasAuthority) return;
        if (!sight.isSighting) return; 

        Meldable nearestMeldHighlight = GetNearestMeldHighlight(sight.radius);
        if(nearestMeldHighlight == currentMeldHighlight) return;
        // disable old + enable new
        ReleaseMeldHighlightIfExists();
        currentMeldHighlight = nearestMeldHighlight;
        SetIfExists(currentMeldHighlight, true);
    }

    // also used by Sight to tell us to stop doing the highlight on whatever we're currently on
    public void ReleaseMeldHighlightIfExists()
    {
        SetIfExists(currentMeldHighlight, false);
        currentMeldHighlight = null;
    }

    // sets highlight to @higlight if it is not null
    void SetIfExists(Meldable meldHighlight, bool highlight)
    {
        if(meldHighlight != null)
            meldHighlight.SetHighlight(highlight);
    }

    // changed implementation to a simple raycast because i'm pretty sure that's all it really has to be
    /**
     * Gets the MeldHighlight script of the meldable object most within the angle
     */
    Meldable GetNearestMeldHighlight(float radius)
    {
        Transform cameraTransform = ReferenceManager.GetInstance().cameraTransform;
        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, radius, meldable))
            return hit.transform.GetComponentInParent<Meldable>();
        
        return null;
    }

    public void DoMeld(bool started)
    {
        if (!started) return;
        if (currentMeldHighlight == null) return;
        currentMeldHighlight.AddMeld(NetworkObject);

        GetComponent<PlayerDeath>().SendMeldSignal();
        ParentConstraint constraint = gameObject.AddComponent<ParentConstraint>();
        constraint.AddSource(new ConstraintSource() { sourceTransform = currentMeldHighlight.transform, weight = 1 });
        constraint.constraintActive = true;
        currentMeld = currentMeldHighlight;
    }

    // there are two ways we can exit a meld
    // 1. our meld target dies
    // 2. we dash during our alive meld
    // the only difference is that in target dies we gain our health back (handled in Meldable)
    // or in dash we do the dash as well (handled in PLAYER_INPUT_HANDLER)
    public void StopMeld(bool started)
    {
        if (!started) return;
        GetComponent<PlayerDeath>().SetToBody();
        RemoveConstraint(Owner); // tell ourselves to remove the constraint
    }

    [TargetRpc]
    public void RemoveConstraint(NetworkConnection conn)
    {
        ParentConstraint constraint = gameObject.GetComponent<ParentConstraint>();
        if (currentMeld.gameObject.activeInHierarchy) currentMeld.RemoveMeld(NetworkObject);
        // maybe remove the effect of the melded one here 
        if (constraint != null)
            Destroy(constraint);
    }
}
