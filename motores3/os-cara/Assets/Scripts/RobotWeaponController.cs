using UnityEngine;
using UnityEngine.InputSystem;

public class RobotWeaponController : MonoBehaviour
{
    [Header("Configurações da Arma")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float fireCooldown = 0.22f;
    [SerializeField] private float detectionRadius = 25f;

    private float _cooldownTimer;

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        _cooldownTimer -= Time.deltaTime;

        bool firePressed = (Mouse.current != null && Mouse.current.rightButton.isPressed) ||
                           (Keyboard.current != null && Keyboard.current.eKey.isPressed);

        if (firePressed && _cooldownTimer <= 0f)
        {
            Transform nearestTarget = FindNearestCoinInRange();
            if (nearestTarget != null && ProjectilePoolManager.Instance != null)
            {
                _cooldownTimer = fireCooldown;

                Vector3 spawnPos = muzzlePoint != null
                    ? muzzlePoint.position
                    : transform.position + Vector3.up * 0.8f;

                ProjectileBehavior projectile = ProjectilePoolManager.Instance.AcquireProjectile();
                projectile.Launch(spawnPos, nearestTarget);
            }
        }
    }

    private Transform FindNearestCoinInRange()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        Transform closestTarget = null;
        float shortestDistanceSqr = detectionRadius * detectionRadius;

        for (int i = 0; i < hits.Length; i++)
        {
            MoedaAlvo coin = hits[i].GetComponentInParent<MoedaAlvo>();
            if (coin == null || !coin.gameObject.activeInHierarchy || coin.FoiColetada)
                continue;

            float distSqr = (coin.transform.position - transform.position).sqrMagnitude;
            if (distSqr < shortestDistanceSqr)
            {
                shortestDistanceSqr = distSqr;
                closestTarget = coin.transform;
            }
        }

        return closestTarget;
    }
}