using UnityEngine;
using System.Collections.Generic;

public class HighlightEffect : MonoBehaviour
{
    [Header("Outline Settings")]
    public Material outlineMaterial;

    private bool isHighlighted = false;

    private class OutlineMesh
    {
        public Mesh mesh;
        public Transform meshTransform;
    }

    private readonly List<OutlineMesh> outlineMeshes =
        new List<OutlineMesh>();

    private void Awake()
    {
        CollectMeshes();
    }

    private void CollectMeshes()
    {
        outlineMeshes.Clear();

        MeshFilter[] meshFilters =
            GetComponentsInChildren<MeshFilter>(true);

        foreach (MeshFilter filter in meshFilters)
        {
            MeshRenderer renderer =
                filter.GetComponent<MeshRenderer>();

            if (renderer == null || filter.sharedMesh == null)
                continue;

            outlineMeshes.Add(new OutlineMesh
            {
                mesh = filter.sharedMesh,
                meshTransform = filter.transform
            });
        }
    }

    public void SetHighlight(bool active)
    {
        isHighlighted = active;
    }

    private void LateUpdate()
    {
        if (!isHighlighted || outlineMaterial == null)
            return;

        foreach (OutlineMesh item in outlineMeshes)
        {
            if (item.mesh == null ||
                item.meshTransform == null ||
                !item.meshTransform.gameObject.activeInHierarchy)
                continue;

            Graphics.DrawMesh(
                item.mesh,
                item.meshTransform.localToWorldMatrix,
                outlineMaterial,
                gameObject.layer
            );
        }
    }

    private void OnDisable()
    {
        isHighlighted = false;
    }
}
