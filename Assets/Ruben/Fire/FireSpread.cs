using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireSpread : MonoBehaviour
{
    [Header("Spread Settings")]
    public GameObject firePrefab;
    public float minSpreadInterval = 3f;
    public float maxSpreadInterval = 10f;
    private float spreadInterval;
    public float cellSize = 1.0f;
    public LayerMask obstacleLayer;

    [Header("Fire Intensity Settings")]
    public float startEmissionRate = 10f;
    public float maxEmissionRate = 400f;
    public float emissionRateMultiplier = 0.5f;

    public float startVelocity = 0.1f;
    public float maxVelocity = 1f;
    public float velocityMultiplier = 0.5f;

    private bool isSpreading = true;
    private bool isExtinguished = false;
    private Vector3 firePrefabScale;
    private Quaternion firePrefabRotation;
    private static HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();

    private AudioSource audioSource;

    [Header("Fire Source Settings")]
    public bool isOriginal = false;

    private void Start()
    {
        spreadInterval = Random.Range(minSpreadInterval, maxSpreadInterval);

        firePrefabScale = firePrefab.transform.localScale;
        firePrefabRotation = firePrefab.transform.rotation;

        Vector2Int initialPosition = WorldToGridPosition(transform.position);
        occupiedPositions.Add(initialPosition);

        if (isOriginal)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.loop = true;
                audioSource.Play();
            }
        }

        StartCoroutine(IncreaseFireIntensity(gameObject));
        StartCoroutine(SpreadFire());
    }

    private IEnumerator SpreadFire()
    {
        while (isSpreading && !isExtinguished)
        {
            yield return new WaitForSeconds(spreadInterval);

            if (isExtinguished) yield break;

            List<Vector2Int> availablePositions = GetAvailableSpreadPositions();

            if (availablePositions.Count == 0)
            {
                StopSpreading();
                yield break;
            }

            Vector2Int chosenPosition = availablePositions[Random.Range(0, availablePositions.Count)];
            occupiedPositions.Add(chosenPosition);

            Vector3 spawnPosition = GridToWorldPosition(chosenPosition);

            GameObject newFire = Instantiate(firePrefab, spawnPosition, firePrefabRotation);
            newFire.transform.localScale = firePrefabScale;
            FireSpread newFireSpread = newFire.GetComponent<FireSpread>();
            newFireSpread.isOriginal = false;

            StartCoroutine(IncreaseFireIntensity(newFire));
        }
    }

    private IEnumerator IncreaseFireIntensity(GameObject fire)
    {
        ParticleSystem fireParticleSystem = fire.GetComponent<ParticleSystem>();
        var emission = fireParticleSystem.emission;
        var velocity = fireParticleSystem.velocityOverLifetime;

        Light pointLight = fire.GetComponentInChildren<Light>();
        if (pointLight != null)
        {
            pointLight.intensity = 3f;
        }

        float maxLightIntensity = 50f;
        float elapsedTime = 0f;

        while (elapsedTime < spreadInterval && !isExtinguished)
        {
            elapsedTime += Time.deltaTime;
            float emissionProgress = Mathf.Clamp01(elapsedTime / (spreadInterval / emissionRateMultiplier));
            float velocityProgress = Mathf.Clamp01(elapsedTime / (spreadInterval / velocityMultiplier));
            float lightProgress = Mathf.Clamp01(elapsedTime / spreadInterval);

            emission.rateOverTime = Mathf.Lerp(startEmissionRate, maxEmissionRate, emissionProgress);
            velocity.speedModifier = Mathf.Lerp(startVelocity, maxVelocity, velocityProgress);

            if (pointLight != null)
            {
                pointLight.intensity = Mathf.Lerp(0f, maxLightIntensity, lightProgress);
            }

            yield return null;
        }

        if (isExtinguished) yield break;

        emission.rateOverTime = maxEmissionRate;
        velocity.speedModifier = maxVelocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Extinguisher") && !isExtinguished)
        {
            Extinguish();
        }
        if (other.CompareTag("Boiler"))
        {
            BoilerExplosion boilerExplosion = other.GetComponentInParent<BoilerExplosion>();
            if (boilerExplosion != null)
            {
                boilerExplosion.TriggerExplosion();

                SpreadFireInRadius(transform.position, 3);
            }
        }
    }

    public void SpreadFireInRadius(Vector3 center, int radius)
    {
        Vector2Int centerGridPosition = WorldToGridPosition(center);
        for (int x = -radius; x <= radius; x++)
        {
            for (int z = -radius; z <= radius; z++)
            {
                Vector2Int newGridPosition = centerGridPosition + new Vector2Int(x, z);

                if (occupiedPositions.Contains(newGridPosition))
                {
                    continue;
                }

                Vector3 spawnPosition = GridToWorldPosition(newGridPosition);

                Collider[] nearbyWalls = Physics.OverlapSphere(spawnPosition, cellSize / 2, obstacleLayer);
                if (nearbyWalls.Length > 0)
                {
                    continue;
                }

                occupiedPositions.Add(newGridPosition);

                GameObject newFire = Instantiate(firePrefab, spawnPosition, firePrefabRotation);
                newFire.transform.localScale = firePrefabScale;
                FireSpread newFireSpread = newFire.GetComponent<FireSpread>();
                newFireSpread.isOriginal = false;

                StartCoroutine(IncreaseFireIntensity(newFire));
            }
        }
    }

    public void Extinguish()
    {
        if (!isExtinguished)
        {
            isExtinguished = true;

            StopAllCoroutines();
            StartCoroutine(ExtinguishFire());
        }
    }

    private IEnumerator ExtinguishFire()
    {
        ParticleSystem fireParticleSystem = GetComponent<ParticleSystem>();
        var emission = fireParticleSystem.emission;
        var velocity = fireParticleSystem.velocityOverLifetime;

        Light pointLight = GetComponentInChildren<Light>();

        float extinguishDuration = 2f;
        float elapsedTime = 0f;

        while (elapsedTime < extinguishDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / extinguishDuration;

            emission.rateOverTime = Mathf.Lerp(maxEmissionRate, 0, progress);
            velocity.speedModifier = Mathf.Lerp(maxVelocity, 0, progress);

            if (pointLight != null)
            {
                pointLight.intensity = Mathf.Lerp(50f, 0f, progress);
            }

            yield return null;
        }

        if (isOriginal && audioSource != null)
        {
            audioSource.Stop();
        }

        Destroy(gameObject);
    }

    private List<Vector2Int> GetAvailableSpreadPositions()
    {
        Vector2Int currentPosition = WorldToGridPosition(transform.position);
        List<Vector2Int> availablePositions = new List<Vector2Int>();

        Vector2Int[] directions = {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

        foreach (Vector2Int direction in directions)
        {
            Vector2Int newPosition = currentPosition + direction;
            Vector3 newWorldPosition = GridToWorldPosition(newPosition);

            Vector3 rayDirection = newWorldPosition - transform.position;
            float rayDistance = rayDirection.magnitude;

            if (Physics.Raycast(transform.position, rayDirection, out RaycastHit doorHit, rayDistance, obstacleLayer))
            {
                Debug.Log(doorHit.collider.CompareTag("Door"));
                if (!doorHit.collider.CompareTag("Door"))
                {
                    continue;
                }
            }

            if (!occupiedPositions.Contains(newPosition))
            {
                availablePositions.Add(newPosition);
                Debug.Log("check");
            }
        }

        return availablePositions;
    }

    private Vector2Int WorldToGridPosition(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt(worldPosition.x / cellSize);
        int z = Mathf.RoundToInt(worldPosition.z / cellSize);
        return new Vector2Int(x, z);
    }

    private Vector3 GridToWorldPosition(Vector2Int gridPosition)
    {
        float x = gridPosition.x * cellSize;
        float z = gridPosition.y * cellSize;
        return new Vector3(x, transform.position.y, z);
    }

    public void StopSpreading()
    {
        isSpreading = false;
    }
}
