using UnityEngine;
using StarterAssets;

public class Pickup : MonoBehaviour
{
    public enum TipoColetavel { Estrela, Moeda }

    [Header("Tipo de Coletável")]
    public TipoColetavel tipo = TipoColetavel.Estrela;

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
        // Se já foi coletado, ignora novos toques
        if (_jaColetado) return;

        // Procura o controller no próprio objeto colidido ou nos pais diretos
        ThirdPersonController player = other.GetComponent<ThirdPersonController>();
        if (player == null)
        {
            player = other.GetComponentInParent<ThirdPersonController>();
        }

        if (player != null)
        {
            _jaColetado = true; // Marca como coletado imediatamente

            // Desativa o colisor para evitar qualquer colisão dupla no mesmo frame
            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            if (tipo == TipoColetavel.Estrela)
            {
                player.ColetarEstrela();
            }
            else if (tipo == TipoColetavel.Moeda)
            {
                player.ColetarMoeda();
            }

            if (particleEffectPrefab != null)
            {
                Instantiate(particleEffectPrefab, transform.position, Quaternion.identity);
            }

            // Destrói o objeto da cena
            Destroy(gameObject);
        }
    }
}