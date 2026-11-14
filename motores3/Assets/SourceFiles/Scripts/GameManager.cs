using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configurações de Cena")]
    public string GameplaySceneName = "Gameplay";
    public string GUISceneName = "GUI";

    [Header("Regras de Rounds (Melhor de 3)")]
    [Tooltip("Quantidade de rounds necessários para vencer a partida (2 = Melhor de 3)")]
    public int RoundsParaVencer = 2;
    [Tooltip("Tempo de espera após a queda antes de iniciar o próximo round")]
    public float TempoEntreRounds = 1.5f;

    private int _roundsP1 = 0;
    private int _roundsP2 = 0;
    private bool _roundEmTransicao = false;
    private bool _jogoFinalizado = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        PlayerOM.OnPlayerFell += OnRoboCaiu;
    }

    private void OnDisable()
    {
        PlayerOM.OnPlayerFell -= OnRoboCaiu;
    }

    private void Start()
    {
        CarregarJogo();
    }

    public void CarregarJogo()
    {
        _jogoFinalizado = false;
        _roundEmTransicao = false;
        _roundsP1 = 0;
        _roundsP2 = 0;
        Time.timeScale = 1f;

        SceneManager.LoadScene(GameplaySceneName, LoadSceneMode.Single);
        SceneManager.LoadScene(GUISceneName, LoadSceneMode.Additive);
    }

    private void OnRoboCaiu(int playerIDQueCaiu)
    {
        if (_jogoFinalizado || _roundEmTransicao) return;

        _roundEmTransicao = true;

        // Quem não caiu vence o round
        if (playerIDQueCaiu == 1)
            _roundsP2++;
        else if (playerIDQueCaiu == 2)
            _roundsP1++;

        PlayerOM.OnRoundScoreChanged?.Invoke(_roundsP1, _roundsP2);

        // Verifica se alguém ganhou 2 rounds (Melhor de 3)
        if (_roundsP1 >= RoundsParaVencer)
        {
            FinalizarPartida("JOGADOR 1 VENCEU A PARTIDA!");
        }
        else if (_roundsP2 >= RoundsParaVencer)
        {
            FinalizarPartida("JOGADOR 2 VENCEU A PARTIDA!");
        }
        else
        {
            StartCoroutine(IniciarProximoRound());
        }
    }

    private IEnumerator IniciarProximoRound()
    {
        yield return new WaitForSeconds(TempoEntreRounds);

        ThirdPersonController[] players = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);
        foreach (ThirdPersonController player in players)
        {
            player.ResetarParaNovoRound();
        }

        _roundEmTransicao = false;
    }

    public void FinalizarPartida(string mensagem)
    {
        if (_jogoFinalizado) return;
        _jogoFinalizado = true;

        ThirdPersonController[] players = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);
        foreach (ThirdPersonController player in players)
        {
            player.enabled = false;
        }

        PlayerOM.OnGameOver?.Invoke(mensagem);
    }
}