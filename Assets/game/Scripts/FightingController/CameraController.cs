using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraController : MonoBehaviour
{
    public Transform[] targets;
    public float smoothTime = 0.125f;   // Renamed from smoothSpeed to smoothTime
    public Vector3 offset;

    void LateUpdate()  // Fixed the method name
    {
        if (targets == null || targets.Length == 0)
        {
            return;
        }

        Transform activeTarget = FindActiveTarget();

        if (activeTarget == null)
        {
            return;
        }

        Vector3 desiredPosition = activeTarget.position + offset;
        desiredPosition.y = transform.position.y;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothTime);  // Used smoothTime
        transform.position = smoothedPosition;
    }

    Transform FindActiveTarget()
    {
        if (targets == null) return null;  // Null check before looping

        foreach (Transform target in targets)
        {
            if (target.gameObject.activeSelf)
            {
                return target;
            }
        }
        return null;
    }
}
