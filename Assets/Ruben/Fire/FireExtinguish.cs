using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FireExtinguisher : MonoBehaviour
{
    private ParticleSystem extinguisherParticles;
    public TextMeshProUGUI foamIndicatorText;

    [Header("Foam Settings")]
    public float maxFoamAmount = 100f;
    private float currentFoamAmount;

    public float foamDepletionRate = 10f;

    private void Start()
    {
        currentFoamAmount = maxFoamAmount;

        extinguisherParticles = GetComponent<ParticleSystem>();
        if (extinguisherParticles == null)
        {
            Debug.LogWarning("No ParticleSystem found on FireExtinguisher!");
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
            }

            currentFoamAmount -= foamDepletionRate * Time.deltaTime;
            currentFoamAmount = Mathf.Clamp(currentFoamAmount, 0, maxFoamAmount);

            UpdateFoamIndicator();

            if (currentFoamAmount <= 0)
            {
                extinguisherParticles.Stop();
                Debug.Log("Foam is depleted!");
            }
        }
        else
        {
            if (extinguisherParticles.isPlaying)
            {
                extinguisherParticles.Stop();
            }
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Fire") && currentFoamAmount > 0)
        {
            FireSpread fire = other.GetComponent<FireSpread>();
            if (fire != null)
            {
                fire.Extinguish();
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
