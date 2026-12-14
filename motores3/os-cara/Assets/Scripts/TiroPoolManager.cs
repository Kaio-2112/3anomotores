using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePoolManager : MonoBehaviour
{
    public static ProjectilePoolManager Instance { get; private set; }

    [Header("Pool Settings")]
    [SerializeField] private ProjectileBehavior projectilePrefab;
    [SerializeField] private int initialCapacity = 25;
    [SerializeField] private int maxPoolSize = 150;

    private ObjectPool<ProjectileBehavior> _pool;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _pool = new ObjectPool<ProjectileBehavior>(
            createFunc: SpawnNewProjectile,
            actionOnGet: OnTakeFromPool,
            actionOnRelease: OnReturnedToPool,
            actionOnDestroy: OnDestroyPoolObject,
            collectionCheck: true,
            defaultCapacity: initialCapacity,
            maxSize: maxPoolSize
        );
    }

    public ProjectileBehavior AcquireProjectile() => _pool.Get();

    public void RecycleProjectile(ProjectileBehavior projectile) => _pool.Release(projectile);

    private ProjectileBehavior SpawnNewProjectile()
    {
        return Instantiate(projectilePrefab, transform);
    }

    private void OnTakeFromPool(ProjectileBehavior projectile)
    {
        projectile.gameObject.SetActive(true);
    }

    private void OnReturnedToPool(ProjectileBehavior projectile)
    {
        projectile.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(ProjectileBehavior projectile)
    {
        if (projectile != null)
            Destroy(projectile.gameObject);
    }
}