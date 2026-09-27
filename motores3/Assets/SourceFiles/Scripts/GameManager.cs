using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configurações de Cena")]
    public string GameplaySceneName = "Gameplay";
    public string GUISceneName = "GUI";

    [Header("Regras do Jogo (Vitória por Estrelas)")]
    public int EstrelasParaVencer = 5;
    public int TotalEstrelasNaFase = 7;

    private int _estrelasP1 = 0;
    private int _estrelasP2 = 0;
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

    // Inscrição apenas no evento de Estrelas
    private void OnEnable()
    {
        PlayerOM.OnStarCountChanged += OnStarCollected;
    }

    // Desinscrição para evitar vazamento de memória
    private void OnDisable()
    {
        PlayerOM.OnStarCountChanged -= OnStarCollected;
    }

    private void Start()
    {
        CarregarJogo();
    }

    public void CarregarJogo()
    {
        _jogoFinalizado = false;
        _estrelasP1 = 0;
        _estrelasP2 = 0;
        Time.timeScale = 1f;

        SceneManager.LoadScene(GameplaySceneName, LoadSceneMode.Single);
        SceneManager.LoadScene(GUISceneName, LoadSceneMode.Additive);
    }

    // Ouvinte acionado apenas quando uma Estrela é coletada
    private void OnStarCollected(int playerID, int totalEstrelasJogador)
    {
        if (_jogoFinalizado) return;

        if (playerID == 1) _estrelasP1 = totalEstrelasJogador;
        else if (playerID == 2) _estrelasP2 = totalEstrelasJogador;

        VerificarCondicoesDeVitoria();
    }

    private void VerificarCondicoesDeVitoria()
    {
        // 1. Vitória individual ao atingir a meta de estrelas
        if (_estrelasP1 >= EstrelasParaVencer)
        {
            FinalizarPartida("JOGADOR 1 VENCEU!");
        }
        else if (_estrelasP2 >= EstrelasParaVencer)
        {
            FinalizarPartida("JOGADOR 2 VENCEU!");
        }
        // 2. Vitória se todas as estrelas do mapa forem coletadas
        else if (_estrelasP1 + _estrelasP2 >= TotalEstrelasNaFase)
        {
            if (_estrelasP1 > _estrelasP2) FinalizarPartida("JOGADOR 1 VENCEU!");
            else if (_estrelasP2 > _estrelasP1) FinalizarPartida("JOGADOR 2 VENCEU!");
            else FinalizarPartida("EMPATE!");
        }
    }

    private void FinalizarPartida(string mensagem)
    {
        _jogoFinalizado = true;

        // Desativa o controle dos jogadores ao encerrar a partida
        ThirdPersonController[] players = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);
        foreach (ThirdPersonController player in players)
        {
            player.enabled = false;
        }

        // Dispara o evento de fim de jogo para a UI exibir a tela de vitória
        PlayerOM.OnGameOver?.Invoke(mensagem);
    }
}