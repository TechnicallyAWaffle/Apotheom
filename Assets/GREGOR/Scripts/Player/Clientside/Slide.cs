using System;
using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;


public class Slide : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField][Tooltip("The minimum speed you can have to start a slide")] 
    private float minimumSlideSpeed;

    [SerializeField][Tooltip("The time our slide is considered to be in low friction")] 
    private float lowFrictionTime;

    [SerializeField][Range(0f,1f)][Tooltip("The % of speed lost per second while sliding in low friction")] 
    private float lowFrictionSpeedDecayRatio;

    [SerializeField][Tooltip("The flat speed lost per second while sliding in low friction")] 
    private float lowFrictionSpeedDecayFlat;


    [SerializeField][Tooltip("Add a burst of speed when we're sliding")] 
    private float slideSpeedBurst;
    
    [SerializeField][Tooltip("The speed our burst will go up to, but never above")] 
    private float slideSpeedMax;

    [SerializeField][Range(0f,1f)][Tooltip("The % of speed lost per second while sliding in high friction")] 
    private float highFrictionSpeedDecayRatio;

    [SerializeField][Tooltip("The flat speed lost per second while sliding in high friction")] 
    private float highFrictionSpeedDecayFlat;
    
    // limited to .5f at lower end because capsule colliders become sphere colliders below that
    [SerializeField][Range(0.5f,1f)][Tooltip("How tall we are when we slide")] 
    private float slideHeight;

    // reference variables
    private GroundChecker groundChecker;
    private Rigidbody rb;

    // actual variables
    private bool sliding;
    private bool slideButton;
    private float speedDecayFlat;
    private float speedDecayRatio;

    void Awake()
    {
        groundChecker = GetComponent<GroundChecker>();
        rb = GetComponent<Rigidbody>();
        sliding = false;

        // these are fine for defaults
        speedDecayFlat = lowFrictionSpeedDecayFlat;
        speedDecayRatio = lowFrictionSpeedDecayRatio;
    }

    public bool IsSliding()
    {
        return sliding;
    }
    void FixedUpdate()
    {
        // start sliding if we're grounded AND the slide button is pressed
        if(GetComponent<PlayerDeath>().playerState.value == PlayerDeath.PlayerState.Body && slideButton && groundChecker.isGrounded && !sliding && GetHorizontalVelocity().magnitude > minimumSlideSpeed)
            StartSlide();
        // stop sliding if we release slide OR we are no longer grounded
        else if((!slideButton || !groundChecker.isGrounded) && sliding)
            StopSlide();

        // actual deceleration logic: only apply when sliding
        if(!sliding) return;
        Vector3 horizontalVelocity = GetHorizontalVelocity();
        rb.AddForce(horizontalVelocity*-1f*speedDecayRatio, ForceMode.Force);
        rb.AddForce(horizontalVelocity.normalized*-1f * speedDecayFlat, ForceMode.Force);
    }

    // this allows buffering!
    public void SlideInputHandler(bool active)
    {
        slideButton = active;
    }

    // gets... the horizontal velocity
    Vector3 GetHorizontalVelocity()
    {
        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0;
        return horizontalVelocity;
    }

    private void StartSlide()
    {
        transform.localScale = new Vector3(1f, slideHeight, 1f);
        // add the speed burst, up to slidespeedburst but limited by slideSpeedMax
        sliding = true;
        transform.position -= Vector3.up * (1f-slideHeight);
        float speedBurstAmount = Mathf.Min(slideSpeedMax - GetHorizontalVelocity().magnitude, slideSpeedBurst);
        speedBurstAmount = Mathf.Clamp(speedBurstAmount, 0, slideSpeedBurst); // clamp negative bursts to 0
        rb.AddForce(GetHorizontalVelocity().normalized * speedBurstAmount, ForceMode.Impulse);
        StartCoroutine(SlideFrictionTimer());
    }

    // changes the speedDecayFlat and speedDecayRatio variables according to the friction state we're in
    private IEnumerator SlideFrictionTimer()
    {
        yield return new WaitForSeconds(lowFrictionTime);
        speedDecayFlat = highFrictionSpeedDecayFlat;
        speedDecayRatio = highFrictionSpeedDecayRatio;
    }

    private void StopSlide()
    {
        transform.localScale = Vector3.one;
        speedDecayFlat = lowFrictionSpeedDecayFlat;
        speedDecayRatio = lowFrictionSpeedDecayRatio;
        sliding = false;
        transform.position += Vector3.up * (1f-slideHeight);
    }
}
