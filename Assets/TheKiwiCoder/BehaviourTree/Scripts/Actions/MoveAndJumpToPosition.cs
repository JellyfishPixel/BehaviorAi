using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class MoveAndJumpToPosition : ActionNode
{
    public float speed = 5;
    public float stoppingDistance = 0.1f;
    public bool updateRotation = true;
    public float acceleration = 40.0f;
    public float tolerance = 1.0f;

    public float jumpHeight = 1.0f;
    public float jumpSpeed = 18.0f; // Much faster bounce
    public float squashAmount = 0.8f; // Slightly more subtle squash for high speed
    public float stretchAmount = 1.2f; // Slightly more subtle stretch for high speed

    private float jumpPhase = 0;
    private Vector3 initialScale;
    private float initialBaseOffset;

    protected override void OnStart() {
        context.agent.stoppingDistance = stoppingDistance;
        context.agent.speed = speed;
        context.agent.destination = blackboard.moveToPosition;
        context.agent.updateRotation = updateRotation;
        context.agent.acceleration = acceleration;
        
        initialScale = context.transform.localScale;
        initialBaseOffset = context.agent.baseOffset;
        jumpPhase = 0;
    }

    protected override void OnStop() {
        context.agent.baseOffset = initialBaseOffset;
        context.transform.localScale = initialScale;
    }

    protected override State OnUpdate() {
        if (context.agent.pathPending) {
            return State.Running;
        }

        if (context.agent.remainingDistance < tolerance) {
            return State.Success;
        }

        if (context.agent.pathStatus == UnityEngine.AI.NavMeshPathStatus.PathInvalid) {
            return State.Failure;
        }

        // Bouncing Animation Logic
        jumpPhase += Time.deltaTime * jumpSpeed;
        
        // Use a more energetic 'bounce' curve
        // Raw sin goes -1 to 1. 
        // We want 0 (ground) to 1 (peak jump) and then back to squash.
        float rawSin = Mathf.Sin(jumpPhase);
        
        // Calculate Scale
        Vector3 newScale = initialScale;
        if (rawSin < 0) {
            // SQUASH phase: Sin is -1 to 0. Map to 0 to 1 for Lerp.
            float t = -rawSin; 
            float squashFactor = Mathf.Lerp(1, squashAmount, t);
            newScale.y = initialScale.y * squashFactor;
            newScale.x = initialScale.x / Mathf.Sqrt(squashFactor);
            newScale.z = initialScale.z / Mathf.Sqrt(squashFactor);
        } else {
            // JUMP/STRETCH phase: Sin is 0 to 1.
            float t = rawSin;
            float stretchFactor = Mathf.Lerp(1, stretchAmount, t);
            newScale.y = initialScale.y * stretchFactor;
            newScale.x = initialScale.x / Mathf.Sqrt(stretchFactor);
            newScale.z = initialScale.z / Mathf.Sqrt(stretchFactor);
        }
        
        context.transform.localScale = newScale;

        // CALCULATE HEIGHT (baseOffset)
        // If the mesh pivot is at the center (Unity default Sphere/Cube), 
        // we must compensate for the scale change to keep the bottom on the floor.
        // Formula: initialOffset + currentJumpHeight + (heightAdjustment)
        
        float currentJumpHeight = Mathf.Max(0, rawSin) * jumpHeight;
        
        // Height adjustment to keep bottom at 0: (CurrentHeight - InitialHeight) / 2
        float scaleAdjustment = (newScale.y - initialScale.y) * 0.5f;
        
        context.agent.baseOffset = initialBaseOffset + currentJumpHeight + scaleAdjustment;

        return State.Running;
    }
}
