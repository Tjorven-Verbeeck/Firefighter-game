using UnityEngine;

public class SetLayerCullDistance : MonoBehaviour
{
    public Camera mainCamera; // Assign your main camera here
    public string targetLayer = "ParticlesLayer"; // Set this to the name of your particle layer
    public float maxRenderDistance = 50f; // Set the maximum distance for rendering

    private int layerIndex;

    void Start()
    {
        ApplyCullingDistance();
    }

    // This method applies the culling distance to the camera
    private void ApplyCullingDistance()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        // Get the layer index based on the name
        layerIndex = LayerMask.NameToLayer(targetLayer);
        if (layerIndex == -1)
        {
            Debug.LogWarning("Layer not found! Make sure the target layer is set up in the Tags & Layers.");
            return;
        }

        // Apply the culling distance
        float[] distances = new float[32];
        distances[layerIndex] = maxRenderDistance;
        mainCamera.layerCullDistances = distances;
    }

    // Automatically apply changes when maxRenderDistance is modified in the Inspector
    void OnValidate()
    {
        ApplyCullingDistance();
    }
}
