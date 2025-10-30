using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Assertions.Must;
public class Dash : MonoBehaviour
{
    [SerializeField] [Tooltip("The duration of the initial dash")]
    private float dashTime;
    [SerializeField] [Tooltip("The speed of the dash")]
    private float dashSpeed; 
    [SerializeField] [Tooltip("The cooldown of the dash")]
    private float dashCooldown;
    [SerializeField] [Tooltip("The exiting speed of the dash")]
    private float exitSpeed;

    // reference variables
    Rigidbody rb;
    PlayerMovement playerMovement;

    // actual variables
    private bool canDash;

    // reset momentum checks
    // turns true when we release the dash button (we should reset momentum)
    private bool dashWasReleased;
    // turns true when we press the jump button (we should not reset momentum)
    // trumps dashButtonCheck in the scenario that it is pressed
    private bool jumpWasPressed;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();
        canDash = true;
        jumpWasPressed = false;
        dashWasReleased = false;
    }

    // this time, it's not for buffering
    // this will be manually set to false after we do our second dash timer check to prevent players from accidentally dashing again
    public void DashInput(bool active)
    {
        if(active)
        {
            PlayerDeath.PlayerState playerState = GetComponent<PlayerDeath>().playerState.value; 
            // second part of this is technically equivalent to != PlayerDeath.PlayerState.Melded for now but may change in the future soooo
            if (canDash && (playerState == PlayerDeath.PlayerState.Body || playerState == PlayerDeath.PlayerState.Melded))
                StartCoroutine(DoDash());
        }
        else
            dashWasReleased = true;
    }

    // jumping also cancels the momentum reset
    public void JumpButton(bool active)
    {
        if(active) jumpWasPressed = true;
    }

    IEnumerator DoDash()
    {
        canDash = false;
        dashWasReleased = false;
        jumpWasPressed = false;
        // initial dash
        Vector3 dashDirection = playerMovement.GetMovementDirection();
        if (dashDirection.Equals(Vector3.zero))
        {
            // use the camera's horizontal instead
            Vector3 cameraFacing = ReferenceManager.GetInstance().cameraTransform.forward;
            Vector3 cameraHorizontal = new Vector3(cameraFacing.x, 0f, cameraFacing.z);
            dashDirection = cameraHorizontal.normalized;
        } 

        rb.linearVelocity = dashDirection.normalized * dashSpeed;
        yield return new WaitForSeconds(dashTime);
        
        // don't reset momentum EVER, if we pressed jump
        // if we didn't press jump, only reset momentum if dash was released

        // maybe eventually only effect horizontal velocity this way and keep vertical? unsure
        if(!jumpWasPressed && dashWasReleased)
            rb.linearVelocity = rb.linearVelocity.normalized * exitSpeed;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
