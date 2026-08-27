using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D birdRigid;
    [SerializeField] private float forceVal = 5f;
    private Vector2 forceDirection = Vector2.up;
    private InputActions inputActions;

    private void Awake()
    {
        birdRigid = GetComponentInParent<Rigidbody2D>();
        inputActions = new InputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void Update()
    {
        if (inputActions.Player.Jump.WasReleasedThisFrame())
        {
            birdRigid.velocity = Vector2.zero;
            birdRigid.AddForce(forceDirection * forceVal, ForceMode2D.Impulse);
        }
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
}
