using Unity.VisualScripting;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    public bool isGrounded;
    [SerializeField] private CapsuleCollider playerBody;
    [SerializeField] private LayerMask whatIsFloor;

    // serialized for tuning
    // the max distance you can be from the ground to be considered grounded
    [SerializeField] private float maxDistanceFromGround;

    void FixedUpdate()
    {
        // playerBody.bounds.size.y is different from playerBody.height because playerBody.height is a capsulecollider property, not the actual world-space bounds of the collider
        isGrounded = Physics.Raycast(playerBody.transform.position - Vector3.up * ((playerBody.bounds.size.y * 0.5f) - .1f), playerBody.transform.up * -1f, maxDistanceFromGround, whatIsFloor);
        // if(!isGrounded) Debug.Log("NOT GROUNDED! From position: " + (playerBody.transform.position - Vector3.up*((playerBody.bounds.size.y*0.5f)-.1f)));
    }
}