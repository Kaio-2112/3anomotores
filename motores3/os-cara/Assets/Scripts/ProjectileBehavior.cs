using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    [Header("Configurações do Projétil")]
    [SerializeField] private float moveSpeed = 24f;
    [SerializeField] private float lifeDuration = 2.5f;
    [SerializeField] private float turnSmoothness = 18f;

    private Transform _targetCoin;
    private float _elapsedLifeTime;
    private bool _isReturnedToPool;

    public void Launch(Vector3 spawnPoint, Transform target)
    {
        transform.position = spawnPoint;
        _targetCoin = target;
        _elapsedLifeTime = 0f;
        _isReturnedToPool = false;

        if (_targetCoin != null)
        {
            Vector3 initialDir = (_targetCoin.position - spawnPoint).normalized;
            if (initialDir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(initialDir);
        }
    }

    private void Update()
    {
        if (_isReturnedToPool) return;

        _elapsedLifeTime += Time.deltaTime;
        if (_elapsedLifeTime >= lifeDuration)
        {
            ReturnToPool();
            return;
        }

        if (_targetCoin != null && _targetCoin.gameObject.activeInHierarchy)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _targetCoin.position,
                moveSpeed * Time.deltaTime
            );

            Vector3 aimDirection = (_targetCoin.position - transform.position).normalized;
            if (aimDirection != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(aimDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSmoothness * Time.deltaTime);
            }
        }
        else
        {
            transform.Translate(Vector3.forward * (moveSpeed * Time.deltaTime), Space.Self);
        }
    }

    private void OnTriggerEnter(Collider hitCollider)
    {
        if (_isReturnedToPool) return;

        if (hitCollider.TryGetComponent(out MoedaAlvo coin) || hitCollider.GetComponentInParent<MoedaAlvo>() != null)
        {
            MoedaAlvo targetScript = coin != null ? coin : hitCollider.GetComponentInParent<MoedaAlvo>();
            targetScript.ReceberTiro();
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (_isReturnedToPool) return;
        _isReturnedToPool = true;

        if (ProjectilePoolManager.Instance != null)
            ProjectilePoolManager.Instance.RecycleProjectile(this);
        else
            gameObject.SetActive(false);
    }
}