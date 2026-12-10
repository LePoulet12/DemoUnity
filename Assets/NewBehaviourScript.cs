using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private BoxCollider colliderSolide;

    public bool traversable = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && traversable)
        {
            colliderSolide.enabled = false;
        }
    }

    public void ConfigurerVitre(bool peutTraverser)
    {
        traversable = peutTraverser;
        colliderSolide.enabled = true;
    }
}