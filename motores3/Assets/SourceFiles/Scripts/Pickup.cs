using UnityEngine;
using StarterAssets;

public class Pickup : MonoBehaviour
{
    [Header("Effects")]
    public GameObject particleEffectPrefab;

    [Header("Motion Settings")]
    public float rotationSpeed = 100f;
    public float bobbingAmount = 0.1f;
    public float bobbingSpeed = 1f;

    private Vector3 startPosition;
    private float timer;
    private bool _jaColetado = false;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        timer += Time.deltaTime * bobbingSpeed;
        float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        ProcessarColeta(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        ProcessarColeta(collision.gameObject);
    }

    private void ProcessarColeta(GameObject objetoColidido)
    {
        if (_jaColetado) return;

        ThirdPersonController player = objetoColidido.GetComponent<ThirdPersonController>();
        if (player == null)
        {
            player = objetoColidido.GetComponentInParent<ThirdPersonController>();
        }

        if (player != null)
        {
            _jaColetado = true;

            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers) r.enabled = false;

            Collider[] colliders = GetComponentsInChildren<Collider>();
            foreach (Collider c in colliders) c.enabled = false;

            player.ColetarMoeda();

            if (particleEffectPrefab != null)
            {
                Instantiate(particleEffectPrefab, transform.position, Quaternion.identity);
            }

            Destroy(transform.root.gameObject);
        }
    }
}