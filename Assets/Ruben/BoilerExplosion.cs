using UnityEngine;

public class BoilerExplosion : MonoBehaviour
{
    private ParticleSystem explosionEffect;
    private AudioSource explosionSound;

    void Awake()
    {
        Transform bigExplosionTransform = transform.Find("BigExplosion");
        if (bigExplosionTransform != null)
        {
            explosionEffect = bigExplosionTransform.GetComponent<ParticleSystem>();
            explosionSound = bigExplosionTransform.GetComponent<AudioSource>();
        }
    }

    public void TriggerExplosion()
    {
        if (explosionEffect != null)
        {
            //loskoppelen van parent zodat die direct vernietigd kan worden
            explosionEffect.transform.parent = null;
            explosionEffect.Play();
        }
        if (explosionSound != null)
        {
            explosionSound.Play();
        }

        Destroy(gameObject);

        //afgespeelde explosion particle system vernietigen just in case
        if (explosionEffect != null)
        {
            float explosionDuration = explosionEffect.main.duration;
            Destroy(explosionEffect.gameObject, explosionDuration);
        }
    }
}