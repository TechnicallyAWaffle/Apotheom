using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.XR;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

/**
 * all of player inputs will route through here to make locking based on different states easier
 * i think this is good... probably
 * other classes keep the InputAction.CallbackContext header because a) it's still useful and b) i don't wnna change it
 * 
 * add to this class when a state from one script should affect the input-ability of another
 */
public class PLAYER_INPUT_HANDLER : MonoBehaviour
{
    // scripts that give us action routings
    private PlayerMovement playerMovement;
    private Meld meld;
    private Dash dash;
    private PlayerArmamentController playerArmamentController;
    private Shield shield;
    private Slide slide;
    private Sight sight;

    // scripts that control our actions
    private PlayerDeath playerDeath;
    private StatusManager statusManager;

    private bool canMove;
    private bool canFire;

    // these store the completely raw untouched state of the input, for buffering purposes
    private Vector2 trueMoveInput;
    private bool trueShieldInput;
    private bool trueSlideInput;
    private bool trueDashInput;
    private bool trueJumpInput;
    private bool trueFireInput;
    private bool trueSightInput;

    // Start is called before the first frame update
    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        meld = GetComponent<Meld>();
        dash = GetComponent<Dash>();
        playerArmamentController = GetComponent<PlayerArmamentController>();
        shield = GetComponent<Shield>();
        slide = GetComponent<Slide>();
        sight = GetComponent<Sight>();

        playerDeath = GetComponent<PlayerDeath>();
        statusManager = GetComponentInChildren<StatusManager>();
    }

    // ping these every physicsupdate instead of having classes call the force lockout methods
    // i think this is nicer, it's a 1-way communication instead of 2-way
    void FixedUpdate()
    {
        // our able to move state has changed
        if (CanMove() != canMove)
            UpdateMoveLock(CanMove());
        // our able to fire state has changed
        if (CanFire() != canFire)
            UpdateFireLock(CanFire());

        canMove = CanMove();
        canFire = CanFire();
    }

    public void UpdateMoveLock(bool canMove)
    {
        if (canMove)
        {
            // activate any buffered inputs
            playerMovement.UpdateMoveInput(trueMoveInput);
            playerMovement.Jump(trueJumpInput);
            slide.SlideInputHandler(trueSlideInput);
            dash.DashInput(trueDashInput);
            dash.JumpButton(trueJumpInput);
        }
        else
        {
            // forcibly release all actions associated with moving
            // necessary because otherwise if you just hold it down you'll keep doing it while you're locked
            playerMovement.UpdateMoveInput(Vector2.zero);
            playerMovement.Jump(false);
            slide.SlideInputHandler(false);
            dash.DashInput(false);
            dash.JumpButton(false);
        }
    }
    public void UpdateFireLock(bool canFire)
    {
        if (canFire)
        {
            // activate any buffered inputs
            shield.ShieldInputHandler(trueShieldInput);
            playerArmamentController.HoldFire(trueFireInput);
            sight.SightInputHandler(trueSightInput);
        }
        else
        {
            // forcibly release all actions associated with firing
            // necessary because otherwise if you just hold it down you'll keep doing it while you're locked
            shield.ShieldInputHandler(false);
            playerArmamentController.HoldFire(false);
            sight.SightInputHandler(false);
        }
    }

    // 
    // general "genres" of action locking
    // these aggregate all lockers from all other scripts
    // 
    private bool CanFire()
    {
        return (!playerDeath.inputsLocked)
            && statusManager.CanFire();
    }

    private bool CanLook()
    {
        // currently there is nothing that seems to lock looking, and no mechanism supports it as it's not an action map
        // good to have in the future though maybe
        return true;
    }
    private bool CanMove()
    {
        return (!playerDeath.inputsLocked)
            && statusManager.CanMove()
            && !sight.isSighting;
    }

    public void Move(InputAction.CallbackContext context)
    {
        trueMoveInput = context.ReadValue<Vector2>();
        if (!canMove) return;
        playerMovement.UpdateMoveInput(trueMoveInput);
    }

    public void FireOrMeld(InputAction.CallbackContext context)
    {
        if (context.performed) return; // ignore this input otherwise it doubles

        trueFireInput = !context.canceled;

        if (!canFire) return;
        else if (sight.isSighting) meld.DoMeld(context.started);
        else if (playerDeath.playerState.value.Equals(PlayerDeath.PlayerState.Body)) playerArmamentController.HoldFire(context.started);
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed) return; // ignore this input otherwise it doubles

        trueJumpInput = !context.canceled;
        if (!canMove) return;
        playerMovement.Jump(context.started);
        dash.JumpButton(context.started);
    }

    public void SwapToSlot1(InputAction.CallbackContext context)
    {
        playerArmamentController.SwapToSlot1(context);
    }
    public void SwapToSlot2(InputAction.CallbackContext context)
    {
        playerArmamentController.SwapToSlot2(context);
    }
    public void SwapToSlot3(InputAction.CallbackContext context)
    {
        playerArmamentController.SwapToSlot3(context);
    }
    public void SwapToSlot4(InputAction.CallbackContext context)
    {
        playerArmamentController.SwapToSlot4(context);
    }
    public void SwapToSlot5(InputAction.CallbackContext context)
    {
        playerArmamentController.SwapToSlot5(context);
    }

    public void Shield(InputAction.CallbackContext context)
    {
        if (context.performed) return; // ignore this input otherwise it doubles

        trueShieldInput = !context.canceled;
        if (!canFire) return; // implied i think?
        shield.ShieldInputHandler(context.started);
    }

    public void Slide(InputAction.CallbackContext context)
    {
        if (context.performed) return; // ignore this input otherwise it doubles

        trueSlideInput = !context.canceled;
        if (!canMove) return;
        slide.SlideInputHandler(context.started);
    }

    public void Dash(InputAction.CallbackContext context)
    {
        if (context.performed) return; // ignore this input otherwise it doubles

        trueDashInput = !context.canceled;
        if (!canMove) return;

        if(GetComponent<Health>().health.Value > 0f && playerDeath.playerState.value.Equals(PlayerDeath.PlayerState.Melded)) meld.StopMeld(context.started);
        dash.DashInput(context.started);
    }

    public void Sight(InputAction.CallbackContext context)
    {
        if (context.performed) return; // ignore this input otherwise it doubles

        trueSightInput = !context.canceled;
        if (!canFire) return;
        sight.SightInputHandler(context.started);
    }
}
