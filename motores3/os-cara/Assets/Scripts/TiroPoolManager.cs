using System;
using UnityEngine;
using UnityEngine.Pool;

public class TiroPoolManager : MonoBehaviour
{
    public static TiroPoolManager Instance;

    [NonSerialized] public ObjectPool<TiroController> TiroPool;
    public GameObject TiroPrefab;

    public int defaultCapacity = 30;
    public int maxSize = 200;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        TiroPool = new ObjectPool<TiroController>(
            CreateTiro,
            GetTiro,
            ReleaseTiro,
            DestroyTiro,
            true,
            defaultCapacity,
            maxSize
        );
    }

    private TiroController CreateTiro()
    {
        GameObject tiro = Instantiate(TiroPrefab, transform);
        return tiro.GetComponent<TiroController>();
    }

    public void GetTiro(TiroController tiro)
    {
        tiro.gameObject.SetActive(true);
    }

    public void ReleaseTiro(TiroController tiro)
    {
        tiro.gameObject.SetActive(false);
    }

    public void DestroyTiro(TiroController tiro)
    {
        Destroy(tiro.gameObject);
    }
}