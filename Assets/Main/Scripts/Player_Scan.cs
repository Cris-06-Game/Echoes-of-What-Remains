using System.Collections.Generic;
using UnityEngine;

public class Player_Scan : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Material highlightMaterial;

    private Dictionary<Renderer, Material[]> originalMaterials = new Dictionary<Renderer, Material[]>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Scannable"))
        {
            Renderer objectRenderer = other.GetComponent<Renderer>();

            if (objectRenderer == null) return;

            if (!originalMaterials.ContainsKey(objectRenderer))
            {
                originalMaterials.Add(objectRenderer, objectRenderer.materials);
            }

            Material[] highlightedMaterials = new Material[objectRenderer.materials.Length];

            for (int i = 0; i < highlightedMaterials.Length; i++)
            {
                highlightedMaterials[i] = highlightMaterial;
            }

            objectRenderer.materials = highlightedMaterials;

            Debug.Log("Scannable detected: " + other.gameObject.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Scannable"))
        {
            Renderer objectRenderer = other.GetComponent<Renderer>();

            if (objectRenderer == null) return;

            if (originalMaterials.TryGetValue(objectRenderer, out Material[] materials))
            {
                objectRenderer.materials = materials;
                originalMaterials.Remove(objectRenderer);
            }

            Debug.Log("Scannable left: " + other.gameObject.name);
        }
    }
}