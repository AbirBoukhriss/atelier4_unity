using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    public TiltGravity manager;

    private void OnTriggerEnter(Collider other)
    {
        // Vérifie si c'est la balle (tag Player)
        if (other.attachedRigidbody && other.CompareTag("Player"))
        {
            // Afficher "Perdu !"
            if (manager != null)
                manager.SetState("Perdu !");

            // Stopper la balle
            other.attachedRigidbody.isKinematic = true;
        }
    }
}

