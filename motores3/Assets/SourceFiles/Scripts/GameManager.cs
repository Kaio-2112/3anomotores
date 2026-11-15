using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int RoundsP1 => _roundsP1;
    public int RoundsP2 => _roundsP2;

    [Header("Configurações de Cena")]
    public string SelecaoSceneName = "SelecaoRobo";
    public string GameplaySceneName = "Gameplay";
    public string GUISceneName = "GUI";
    public string VitoriaSceneName = "Vitoria";

    [Header("Robôs Selecionados na Partida")]
    public RoboData RoboSelecionadoP1;
    public RoboData RoboSelecionadoP2;
    public bool P2UsaCorSecundaria { get; private set; }

    [Header("Dados do Vencedor (Lidos pela Cena de Vitória)")]
    public string MensagemVitoria { get; private set; }
    public RoboData RoboVencedor { get; private set; }
    public bool VencedorUsaCorSecundaria { get; private set; }

    [Header("Regras de Rounds (Melhor de 3)")]
    public int RoundsParaVencer = 2;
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
        IrParaSelecaoRobos();
    }

    public void IrParaSelecaoRobos()
    {
        _jogoFinalizado = false;
        _roundEmTransicao = false;
        _roundsP1 = 0;
        _roundsP2 = 0;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SelecaoSceneName, LoadSceneMode.Single);
    }

    public void IniciarPartidaComRobos(RoboData roboP1, RoboData roboP2, bool p2CorSecundaria)
    {
        RoboSelecionadoP1 = roboP1;
        RoboSelecionadoP2 = roboP2;
        P2UsaCorSecundaria = p2CorSecundaria;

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
        Debug.Log($"[GameManager] Queda recebida! PlayerID={playerIDQueCaiu} | Transicao={_roundEmTransicao} | Finalizado={_jogoFinalizado}");

        if (_jogoFinalizado || _roundEmTransicao) return;

        _roundEmTransicao = true;

        if (playerIDQueCaiu == 1)
            _roundsP2++;
        else if (playerIDQueCaiu == 2)
            _roundsP1++;
        else
            Debug.LogWarning($"[GameManager] PlayerID inválido ({playerIDQueCaiu})! Defina 1 ou 2 no ThirdPersonController.");

        Debug.Log($"[GameManager] Novo Placar -> P1: {_roundsP1}/{RoundsParaVencer} | P2: {_roundsP2}/{RoundsParaVencer}");
        PlayerOM.OnRoundScoreChanged?.Invoke(_roundsP1, _roundsP2);

        if (_roundsP1 >= RoundsParaVencer)
        {
            RoboVencedor = RoboSelecionadoP1;
            VencedorUsaCorSecundaria = false;
            string nomeRobo = (RoboSelecionadoP1 != null) ? RoboSelecionadoP1.nomeRobo : "Robô 1";
            FinalizarPartida($"JOGADOR 1 VENCEU!\n({nomeRobo})");
        }
        else if (_roundsP2 >= RoundsParaVencer)
        {
            RoboVencedor = RoboSelecionadoP2;
            VencedorUsaCorSecundaria = P2UsaCorSecundaria;
            string nomeRobo = (RoboSelecionadoP2 != null) ? RoboSelecionadoP2.nomeRobo : "Robô 2";
            FinalizarPartida($"JOGADOR 2 VENCEU!\n({nomeRobo})");
        }
        else
        {
            StartCoroutine(IniciarProximoRound());
        }
    }    private IEnumerator IniciarProximoRound()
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
        MensagemVitoria = mensagem;

        ThirdPersonController[] players = FindObjectsByType<ThirdPersonController>(FindObjectsSortMode.None);
        foreach (ThirdPersonController player in players)
        {
            player.enabled = false;
        }

        PlayerOM.OnGameOver?.Invoke(mensagem);
        StartCoroutine(CarregarCenaVitoriaComDelay());
    }

    private IEnumerator CarregarCenaVitoriaComDelay()
    {
        yield return new WaitForSeconds(TempoEntreRounds);
        Time.timeScale = 1f;
        SceneManager.LoadScene(VitoriaSceneName, LoadSceneMode.Single);
    }
}