using UnityEngine;
using TMPro;

public class FireExtinguisher : MonoBehaviour
{
    private ParticleSystem extinguisherParticles;
    public TextMeshProUGUI foamIndicatorText;

    [Header("Foam Settings")]
    public float maxFoamAmount = 100f;
    private float currentFoamAmount;
    public float foamDepletionRate = 10f;

    private AudioSource extinguisherSound;
    private Collider sprayTriggerCollider;  // Reference to the collider

    private void Start()
    {
        currentFoamAmount = maxFoamAmount;

        extinguisherParticles = GetComponent<ParticleSystem>();
        if (extinguisherParticles == null)
        {
            Debug.LogWarning("No ParticleSystem found on FireExtinguisher!");
        }

        extinguisherSound = GetComponent<AudioSource>();
        if (extinguisherSound == null)
        {
            Debug.LogWarning("No AudioSource found on FireExtinguisher!");
        }

        sprayTriggerCollider = GetComponent<Collider>();
        if (sprayTriggerCollider == null)
        {
            Debug.LogWarning("No Collider found on FireExtinguisher!");
        }
        else
        {
            sprayTriggerCollider.enabled = false;
        }

        UpdateFoamIndicator();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0) && currentFoamAmount > 0)
        {
            if (!extinguisherParticles.isPlaying)
            {
                extinguisherParticles.Play();
                if (extinguisherSound != null && !extinguisherSound.isPlaying)
                {
                    extinguisherSound.Play();
                }
            }
            if (sprayTriggerCollider != null)
            {
                sprayTriggerCollider.enabled = true;
            }

            currentFoamAmount -= foamDepletionRate * Time.deltaTime;
            currentFoamAmount = Mathf.Clamp(currentFoamAmount, 0, maxFoamAmount);

            UpdateFoamIndicator();

            if (currentFoamAmount <= 0)
            {
                extinguisherParticles.Stop();
                if (extinguisherSound != null)
                {
                    extinguisherSound.Stop();
                }

                if (sprayTriggerCollider != null)
                {
                    sprayTriggerCollider.enabled = false;
                }

                Debug.Log("Foam is depleted!");
            }
        }
        else
        {
            if (extinguisherParticles.isPlaying)
            {
                extinguisherParticles.Stop();
            }
            if (extinguisherSound != null && extinguisherSound.isPlaying)
            {
                extinguisherSound.Stop();
            }

            // Disable the collider when not spraying
            if (sprayTriggerCollider != null)
            {
                sprayTriggerCollider.enabled = false;
            }
        }
    }

    private void UpdateFoamIndicator()
    {
        if (foamIndicatorText != null)
        {
            foamIndicatorText.text = $"Foam: {Mathf.RoundToInt((currentFoamAmount / maxFoamAmount) * 100)}%";
        }
    }
}
