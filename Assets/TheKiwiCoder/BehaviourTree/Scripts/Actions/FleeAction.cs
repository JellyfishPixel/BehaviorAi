using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class FleeAction : ActionNode
{
    public float fleeDistance = 5.0f;

    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.enemyTransform == null) {
            return State.Failure;
        }

        Vector3 directionToEnemy = blackboard.enemyTransform.position - context.transform.position;
        Vector3 fleeDirection = -directionToEnemy.normalized;
        Vector3 fleeTarget = context.transform.position + fleeDirection * fleeDistance;

        blackboard.moveToPosition = fleeTarget;
        return State.Success;
    }
}
