using UnityEngine;

public class HealingZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the zone has a CharacterCoughing component
        CharacterCoughing characterCoughing = other.GetComponent<CharacterCoughing>();

        if (characterCoughing != null)
        {
            // Disable coughing when the character enters the healing zone
            characterCoughing.StopCoughing();
        }
    }
}
