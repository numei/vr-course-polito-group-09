using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ProximityDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    public SphereCollider sensor;
    public LayerMask interactableLayer;

    private readonly HashSet<HighlightController> currentTargets = new HashSet<HighlightController>();
    private readonly HashSet<HighlightController> overlappingTargets = new HashSet<HighlightController>();

    private void Update()
    {
        overlappingTargets.Clear();
        CollectOverlappingTargets();

        foreach (HighlightController target in currentTargets)
        {
            if (target != null && !overlappingTargets.Contains(target))
                target.ExitRange();
        }

        foreach (HighlightController target in overlappingTargets)
        {
            if (!currentTargets.Contains(target))
                target.EnterRange();
        }

        currentTargets.Clear();
        currentTargets.UnionWith(overlappingTargets);
    }

    private void CollectOverlappingTargets()
    {
        if (sensor == null)
            return;

        Vector3 scale = sensor.transform.lossyScale;
        float radius = sensor.radius * Mathf.Max(scale.x, scale.y, scale.z);

        Collider[] detectedObjects = Physics.OverlapSphere(
            sensor.transform.position,
            radius,
            interactableLayer,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider collider in detectedObjects)
        {
            if (collider == null)
                continue;

            HighlightController target = collider.GetComponentInParent<HighlightController>();
            if (target != null && target.isActiveAndEnabled &&
                target.TryGetComponent(out XRBaseInteractable interactable) && interactable.isActiveAndEnabled)
            {
                overlappingTargets.Add(target);
            }
        }
    }

    private void OnDisable()
    {
        foreach (HighlightController target in currentTargets)
        {
            if (target != null)
                target.ExitRange();
        }

        currentTargets.Clear();
        overlappingTargets.Clear();
    }
}
