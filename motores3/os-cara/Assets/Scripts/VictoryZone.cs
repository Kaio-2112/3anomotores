using UnityEngine;

[RequireComponent(typeof(Collider))]
public class VictoryZone : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && FaseManager.Instance != null)
        {
            FaseManager.Instance.CompletarFase();
        }
    }
}