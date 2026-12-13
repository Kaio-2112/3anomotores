using UnityEngine;
using StarterAssets;

[RequireComponent(typeof(Collider))]
public class KillZone : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        ThirdPersonController player = other.GetComponentInParent<ThirdPersonController>();

        if (player != null && FaseManager.Instance != null)
        {
            FaseManager.Instance.MorrerERecarregarCheckpoint();
        }
    }
}