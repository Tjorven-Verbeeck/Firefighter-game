using System.Collections;
using UnityEngine;

public class CharacterCoughing : MonoBehaviour
{
    private AudioSource coughAudioSource;
    private Coroutine coughingCoroutine;

    private void Start()
    {
        coughAudioSource = GetComponent<AudioSource>();

        // Start the coughing sound with delay and loop it
        coughingCoroutine = StartCoroutine(PlayCoughSoundWithDelay());
    }

    private IEnumerator PlayCoughSoundWithDelay()
    {
        // Initial 5-second delay before first cough
        yield return new WaitForSeconds(5f);

        while (true)
        {
            // Play the coughing sound
            coughAudioSource.Play();

            // Wait until the sound finishes playing
            yield return new WaitForSeconds(coughAudioSource.clip.length);

            // Additional 5-second delay before the next cough
            yield return new WaitForSeconds(5f);
        }
    }

    public void StopCoughing()
    {
        // Stop the coughing coroutine
        if (coughingCoroutine != null)
        {
            StopCoroutine(coughingCoroutine);
            coughingCoroutine = null;
        }

        // Stop the audio if it's currently playing
        if (coughAudioSource.isPlaying)
        {
            coughAudioSource.Stop();
        }
    }
}
