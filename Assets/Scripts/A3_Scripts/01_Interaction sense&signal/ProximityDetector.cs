
using UnityEngine;
using System.Collections.Generic;

public class ProximityDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    public SphereCollider sensor;
    public LayerMask interactableLayer;

    private HashSet<Collider> currentTargets = new HashSet<Collider>();

    void Update()
    {
        DetectObjects();
    }

    void DetectObjects()
    {
        if (sensor == null) return;

        float radius = sensor.radius *
            Mathf.Max(
                sensor.transform.lossyScale.x,
                sensor.transform.lossyScale.y,
                sensor.transform.lossyScale.z
            );

        Collider[] detectedObjects = Physics.OverlapSphere(
            sensor.transform.position,
            radius,
            interactableLayer,
            QueryTriggerInteraction.Collide
        );

        HashSet<Collider> newTargets = new HashSet<Collider>(detectedObjects);

        // Object enters proximity range
        foreach (Collider col in newTargets)
        {
            if (!currentTargets.Contains(col))
            {
                HighlightController controller =
                    col.GetComponentInParent<HighlightController>();

                if (controller != null)
                {
                    controller.EnterRange();
                    Debug.Log(gameObject.name + " detected: " + col.name);
                }
            }
        }

        // Object exits proximity range
        foreach (Collider col in currentTargets)
        {
            if (!newTargets.Contains(col))
            {
                HighlightController controller =
                    col.GetComponentInParent<HighlightController>();

                if (controller != null)
                {
                    controller.ExitRange();
                    Debug.Log(gameObject.name + " lost: " + col.name);
                }
            }
        }

        currentTargets = newTargets;
    }
}
