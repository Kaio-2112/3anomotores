using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VitoriaController : MonoBehaviour
{
    [Header("Textos da Tela de Vitória")]
    [SerializeField] private TextMeshProUGUI textoVencedor;
    [SerializeField] private TextMeshProUGUI textoPlacarFinal;

    [Header("Botões de Navegação")]
    [SerializeField] private Button botaoJogarNovamente;
    [SerializeField] private Button botaoSelecaoRobos;
    [SerializeField] private Button botaoSair;

    [Header("Pódio 3D do Robô Campeão (Opcional)")]
    [SerializeField] private Transform modeloRoboCampeao;
    [SerializeField] private float velocidadeRotacaoPodio = 40f;

    private void Start()
    {
        // Garante que o tempo está normal e destrava o cursor para clicar nos botões
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ExibirDadosVitoria();

        if (botaoJogarNovamente != null)
            botaoJogarNovamente.onClick.AddListener(JogarNovamente);

        if (botaoSelecaoRobos != null)
            botaoSelecaoRobos.onClick.AddListener(VoltarParaSelecao);

        if (botaoSair != null)
            botaoSair.onClick.AddListener(SairDoJogo);
    }

    private void Update()
    {
        if (modeloRoboCampeao != null)
        {
            modeloRoboCampeao.Rotate(Vector3.up, velocidadeRotacaoPodio * Time.deltaTime, Space.World);
        }
    }

    private void ExibirDadosVitoria()
    {
        if (GameManager.Instance != null)
        {
            if (textoVencedor != null)
                textoVencedor.text = GameManager.Instance.MensagemVitoria;

            if (textoPlacarFinal != null)
                textoPlacarFinal.text = $"Placar Final: {GameManager.Instance.RoundsP1} x {GameManager.Instance.RoundsP2}";

            AplicarVisualRoboCampeao(GameManager.Instance.RoboVencedor, GameManager.Instance.VencedorUsaCorSecundaria);
        }
        else
        {
            if (textoVencedor != null)
                textoVencedor.text = "FIM DE PARTIDA!";

            if (textoPlacarFinal != null)
                textoPlacarFinal.text = "2 x 0";
        }
    }

    private void AplicarVisualRoboCampeao(RoboData robo, bool usarCorSecundaria)
    {
        if (modeloRoboCampeao == null || robo == null) return;

        modeloRoboCampeao.localScale = Vector3.one * robo.tamanho;
        Color corAlvo = usarCorSecundaria ? robo.corSecundaria : robo.corPrimaria;

        Renderer[] renderers = modeloRoboCampeao.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", corAlvo);
                if (mat.HasProperty("_Color"))
                    mat.color = corAlvo;
            }
        }
    }

    public void JogarNovamente()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.CarregarJogo();
    }

    public void VoltarParaSelecao()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.IrParaSelecaoRobos();
    }

    public void SairDoJogo()
    {
        Application.Quit();
    }
}