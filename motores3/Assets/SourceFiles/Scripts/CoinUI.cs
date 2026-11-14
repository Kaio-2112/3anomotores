using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinUIController : MonoBehaviour
{
    [Header("Textos de Rounds Vitoriosos")]
    [SerializeField] private TextMeshProUGUI textoRoundsP1;
    [SerializeField] private TextMeshProUGUI textoRoundsP2;

    [Header("Textos das Moedas (UI Split-Screen)")]
    [SerializeField] private TextMeshProUGUI textoMoedasP1;
    [SerializeField] private TextMeshProUGUI textoMoedasP2;

    [Header("Barras de Recarga do Empurrão")]
    [SerializeField] private Image barraRecargaP1;
    [SerializeField] private Image barraRecargaP2;
    [SerializeField] private Color corBarraCarregando = new Color(1f, 0.55f, 0f, 1f);
    [SerializeField] private Color corBarraPronta = new Color(0.1f, 0.85f, 0.3f, 1f);

    [Header("Painel de Vitória")]
    [SerializeField] private GameObject painelVencedor;
    [SerializeField] private TextMeshProUGUI textoVencedor;

    private void Start()
    {
        Time.timeScale = 1f;

        if (painelVencedor != null)
        {
            painelVencedor.SetActive(false);
        }

        AtualizarPlacarRounds(0, 0);
        AtualizarTextoMoedas(1, 0);
        AtualizarTextoMoedas(2, 0);

        AtualizarBarraRecarga(1, 1f);
        AtualizarBarraRecarga(2, 1f);
    }

    private void OnEnable()
    {
        PlayerOM.OnCoinCountChanged += OnCoinCollected;
        PlayerOM.OnPushCooldownChanged += AtualizarBarraRecarga;
        PlayerOM.OnRoundScoreChanged += AtualizarPlacarRounds;
        PlayerOM.OnGameOver += ExibirVencedor;
    }

    private void OnDisable()
    {
        PlayerOM.OnCoinCountChanged -= OnCoinCollected;
        PlayerOM.OnPushCooldownChanged -= AtualizarBarraRecarga;
        PlayerOM.OnRoundScoreChanged -= AtualizarPlacarRounds;
        PlayerOM.OnGameOver -= ExibirVencedor;
    }

    private void AtualizarPlacarRounds(int roundsP1, int roundsP2)
    {
        if (textoRoundsP1 != null)
            textoRoundsP1.text = $"Rounds P1: {roundsP1}/2";

        if (textoRoundsP2 != null)
            textoRoundsP2.text = $"Rounds P2: {roundsP2}/2";
    }

    private void AtualizarBarraRecarga(int playerID, float progresso)
    {
        Image barraAlvo = (playerID == 1) ? barraRecargaP1 : barraRecargaP2;
        if (barraAlvo == null) return;

        float valorNormalizado = Mathf.Clamp01(progresso);
        barraAlvo.fillAmount = valorNormalizado;
        barraAlvo.color = (valorNormalizado >= 1f) ? corBarraPronta : corBarraCarregando;
    }

    private void OnCoinCollected(int playerID, int totalMoedas)
    {
        AtualizarTextoMoedas(playerID, totalMoedas);
    }

    private void AtualizarTextoMoedas(int playerID, int total)
    {
        if (playerID == 1 && textoMoedasP1 != null)
            textoMoedasP1.text = $"P1 Moedas: {total}";
        else if (playerID == 2 && textoMoedasP2 != null)
            textoMoedasP2.text = $"P2 Moedas: {total}";
    }

    private void ExibirVencedor(string mensagem)
    {
        if (painelVencedor != null && textoVencedor != null)
        {
            textoVencedor.text = mensagem;
            painelVencedor.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}