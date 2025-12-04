using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public TiltGravity manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (manager != null)
                manager.SetState("Gagné !");
        }
    }
}

