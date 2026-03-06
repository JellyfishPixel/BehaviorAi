using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class CollectItemAction : ActionNode
{
    public float collectionDistance = 0.5f;

    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.itemTransform == null) {
            return State.Failure;
        }

        float dist = Vector3.Distance(context.transform.position, blackboard.itemTransform.position);
        if (dist < collectionDistance) {
            GameObject.Destroy(blackboard.itemTransform.gameObject);
            blackboard.itemTransform = null;
            return State.Success;
        }

        // Technically if we are using MoveTo, we might already be close.
        // If not close yet, we might want to return Failure or Running depending on tree structure.
        // In our plan, MoveTo happens before this, so we should be close.
        return State.Failure;
    }
}
