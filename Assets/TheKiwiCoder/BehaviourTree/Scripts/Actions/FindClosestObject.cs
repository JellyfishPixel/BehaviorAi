using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class FindClosestObject : ActionNode
{
    public string tagToFind;
    public float radius = 10.0f;
    public bool isEnemy = true; // If true, store in enemyTransform, else store in itemTransform

    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tagToFind);
        GameObject closest = null;
        float closestDistance = radius;

        foreach (var obj in objects) {
            float dist = Vector3.Distance(context.transform.position, obj.transform.position);
            if (dist < closestDistance) {
                closestDistance = dist;
                closest = obj;
            }
        }

        if (closest != null) {
            if (isEnemy) {
                blackboard.enemyTransform = closest.transform;
            } else {
                blackboard.itemTransform = closest.transform;
            }
            return State.Success;
        }

        if (isEnemy) {
            blackboard.enemyTransform = null;
        } else {
            blackboard.itemTransform = null;
        }
        return State.Failure;
    }
}
