using UnityEngine;
using UnityEngine.UI;

public class ProgressiveCrackEffect : MonoBehaviour
{
    public Image[] crackImages;          // Assign the crack images in the Unity editor (7 images)
    public float fadeSpeed = 0.5f;       // Speed at which cracks appear and disappear
    public PlayerHealth1 playerHealth;   // Reference to the player health script

    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth1>();
        }

        // Initialize all cracks to be invisible
        foreach (var image in crackImages)
        {
            SetAlpha(image, 0f);
        }
    }

    void Update()
    {
        if (playerHealth != null)
        {
            // Calculate current health percentage (between 0 and 1)
            float healthPercentage = playerHealth.currentHealth / playerHealth.maxHealth;

            // Update crack visibility based on health
            UpdateCracks(healthPercentage);
        }
    }

    // Update crack visibility based on 8 intervals (12.5% each)
    private void UpdateCracks(float healthPercentage)
    {
        int totalIntervals = crackImages.Length + 1; // 8 intervals: 7 cracks + 1 no-crack interval
        float healthStep = 1f / totalIntervals; // Each interval is 12.5% health

        // Loop through crack images to set visibility based on current health
        for (int i = 0; i < crackImages.Length; i++)
        {
            // Calculate the threshold below which each crack should appear
            float threshold = 1f - ((i + 1) * healthStep);
            float targetOpacity = (healthPercentage <= threshold) ? 1f : 0f;

            // Smoothly adjust opacity
            float currentAlpha = crackImages[i].color.a;
            float newAlpha = Mathf.MoveTowards(currentAlpha, targetOpacity, fadeSpeed * Time.deltaTime);
            SetAlpha(crackImages[i], newAlpha);
        }
    }

    // Helper function to set alpha for an Image
    private void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}
