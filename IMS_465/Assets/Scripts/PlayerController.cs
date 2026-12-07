using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading.Tasks;

public class PlayerController : MonoBehaviour
{
    // Component References
    private CharacterController cc;
    private Collider hitbox;
    private Animator animator;
    // Movement
    public float speed = 5f;
    private float moveX;
    private float moveZ;
    public bool canTakeDamage = true;
    public bool midDodge = false;
    public Vector3 lastMoveInput;
    public Vector3 dodgeMoveInput = new Vector3(0.0f, 0.0f, 1.0f);
    // Actions
    public static Action UITakeDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set up the listener for taking damage
        Weapon.TakeDamage += PTakeDamage;
        // Getting components
        cc = GetComponent<CharacterController>();
        // There are 2 colliders on the Player, this will get the first one
        // Since this is the hit detection collider, the one with 'isTrigger' needs to be first
        hitbox = GetComponent<CapsuleCollider>();
        animator = GetComponent<Animator>();
    }
    // Uses the built in Input System's 'jump' for the dodge trigger.
    void OnJump()
    {
        // Sets the dodge to move forward if the Player is standing still when they dodge
        if (lastMoveInput == Vector3.zero)
        {
            lastMoveInput = new Vector3(0.0f, 0.0f, 1.0f);
        }
        // Starts the dodge animation by setting the animation transition trigger 'Jump'
        // Look at the transition line in the Animation Tree to see it
        animator.SetTrigger("Jump");
        midDodge = true;
    }
    // Gets movement information
    // Movement was originally handled by the Input System, which triggers when the key is pressed,
    // - but I want it to trigger as long as the keys are down
    private void Update()
    {
        if (midDodge == false)
        {
            moveX = Input.GetAxisRaw("Horizontal");
            moveZ = Input.GetAxisRaw("Vertical");
            // Continually saves this to use the movement direction for the dodge
            lastMoveInput = new Vector3(moveX, 0.0f, moveZ);
        }
        
    }
    // Applies movement to the Player
    private void FixedUpdate()
    {
        if (midDodge && lastMoveInput == Vector3.zero)
        {
            lastMoveInput = new Vector3(0.0f, 0.0f, 1.0f);
        }
        Vector3 moveFacing = transform.TransformDirection(lastMoveInput).normalized;
        cc.Move(moveFacing * speed * Time.deltaTime);
    }
    public void PTakeDamage()
    {
        if (canTakeDamage)
        {
            UITakeDamage?.Invoke();
        }
    }
}
