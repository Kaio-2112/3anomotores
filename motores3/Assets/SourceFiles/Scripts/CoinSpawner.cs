using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Configurações de Spawn")]
    [Tooltip("Prefab da moeda com o script Moeda e Collider IsTrigger")]
    [SerializeField] private GameObject moedaPrefab;
    [Tooltip("Tempo em segundos entre cada tentativa de gerar moeda")]
    [SerializeField] private float intervaloSpawn = 3.0f;
    [Tooltip("Quantidade máxima de moedas ao mesmo tempo na arena")]
    [SerializeField] private int maxMoedasSimultaneas = 6;
    [Tooltip("Quantas moedas já nascem logo no início do round")]
    [SerializeField] private int moedasIniciais = 3;

    [Header("Área da Arena")]
    [Tooltip("Largura (X) e Profundidade (Z) da área de sorteio centrada neste objeto")]
    [SerializeField] private Vector2 tamanhoAreaSpawn = new Vector2(18f, 18f);
    [Tooltip("Altura acima do piso onde a moeda vai flutuar")]
    [SerializeField] private float alturaDoChao = 0.8f;
    [Tooltip("Layers consideradas como piso válido da arena")]
    [SerializeField] private LayerMask layerChao = ~0;

    private readonly List<GameObject> _moedasAtivas = new List<GameObject>();
    private float _timerSpawn;

    private void OnEnable()
    {
        PlayerOM.OnRoundScoreChanged += AoMudarRound;
    }

    private void OnDisable()
    {
        PlayerOM.OnRoundScoreChanged -= AoMudarRound;
    }

    private void Start()
    {
        GerarMoedasIniciais();
    }

    private void Update()
    {
        if (moedaPrefab == null) return;

        // Remove da lista as moedas que já foram coletadas/destruídas
        _moedasAtivas.RemoveAll(item => item == null);

        if (_moedasAtivas.Count >= maxMoedasSimultaneas) return;

        _timerSpawn += Time.deltaTime;
        if (_timerSpawn >= intervaloSpawn)
        {
            _timerSpawn = 0f;
            TentarSpawnarMoeda();
        }
    }

    private void AoMudarRound(int roundsP1, int roundsP2)
    {
        LimparTodasAsMoedas();
        _timerSpawn = 0f;
        GerarMoedasIniciais();
    }

    private void GerarMoedasIniciais()
    {
        for (int i = 0; i < moedasIniciais; i++)
        {
            TentarSpawnarMoeda();
        }
    }

    public void TentarSpawnarMoeda()
    {
        if (moedaPrefab == null) return;

        // Tenta até 15 vezes achar um ponto válido sobre o piso da arena
        for (int tentativa = 0; tentativa < 15; tentativa++)
        {
            float randomX = Random.Range(-tamanhoAreaSpawn.x * 0.5f, tamanhoAreaSpawn.x * 0.5f);
            float randomZ = Random.Range(-tamanhoAreaSpawn.y * 0.5f, tamanhoAreaSpawn.y * 0.5f);

            Vector3 origemRaio = new Vector3(
                transform.position.x + randomX,
                transform.position.y + 10f,
                transform.position.z + randomZ
            );

            // Verifica se existe piso abaixo do ponto sorteado (evita spawnar fora da arena)
            if (Physics.Raycast(origemRaio, Vector3.down, out RaycastHit hit, 25f, layerChao, QueryTriggerInteraction.Ignore))
            {
                Vector3 posicaoSpawn = hit.point + Vector3.up * alturaDoChao;
                GameObject novaMoeda = Instantiate(moedaPrefab, posicaoSpawn, moedaPrefab.transform.rotation);
                _moedasAtivas.Add(novaMoeda);
                return;
            }
        }
    }
    public void LimparTodasAsMoedas()
    {
        foreach (GameObject moeda in _moedasAtivas)
        {
            if (moeda != null)
            {
                Destroy(moeda);
            }
        }
        _moedasAtivas.Clear();
    }

    // Desenha a área de spawn em dourado na aba Scene para facilitar o ajuste
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.35f);
        Vector3 centro = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
        Vector3 tamanho = new Vector3(tamanhoAreaSpawn.x, 1f, tamanhoAreaSpawn.y);
        Gizmos.DrawCube(centro, tamanho);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(centro, tamanho);
    }
}