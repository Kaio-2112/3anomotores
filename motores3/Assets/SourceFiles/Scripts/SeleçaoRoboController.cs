using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelecaoRoboController : MonoBehaviour
{
    [Header("Lista de Robôs Disponíveis (Mínimo 5)")]
    [SerializeField] private List<RoboData> robosDisponiveis = new List<RoboData>();

    [Header("Interface - Jogador 1")]
    [SerializeField] private TextMeshProUGUI textoInfoP1;
    [SerializeField] private Button botaoAnteriorP1;
    [SerializeField] private Button botaoProximoP1;
    [SerializeField] private Button botaoConfirmarP1;
    [SerializeField] private TextMeshProUGUI textoBotaoConfirmarP1;

    [Header("Interface - Jogador 2")]
    [SerializeField] private TextMeshProUGUI textoInfoP2;
    [SerializeField] private Button botaoAnteriorP2;
    [SerializeField] private Button botaoProximoP2;
    [SerializeField] private Button botaoConfirmarP2;
    [SerializeField] private TextMeshProUGUI textoBotaoConfirmarP2;

    [Header("Preview 3D na Tela (Opcional)")]
    [SerializeField] private Transform modeloPreviewP1;
    [SerializeField] private Transform modeloPreviewP2;
    [SerializeField] private float velocidadeRotacaoPreview = 35f;

    private int _indiceP1 = 0;
    private int _indiceP2 = 1;
    private bool _p1Confirmado = false;
    private bool _p2Confirmado = false;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (robosDisponiveis.Count == 0)
        {
            Debug.LogError("[SelecaoRobo] Adicione pelo menos 5 assets RoboData na lista!");
            return;
        }

        // Garante índices iniciais válidos e diferentes se houver mais de 1 robô
        _indiceP1 = 0;
        _indiceP2 = (robosDisponiveis.Count > 1) ? 1 : 0;

        // Conecta os botões do Jogador 1
        if (botaoAnteriorP1 != null) botaoAnteriorP1.onClick.AddListener(AnteriorRoboP1);
        if (botaoProximoP1 != null) botaoProximoP1.onClick.AddListener(ProximoRoboP1);
        if (botaoConfirmarP1 != null) botaoConfirmarP1.onClick.AddListener(AlternarConfirmacaoP1);

        // Conecta os botões do Jogador 2
        if (botaoAnteriorP2 != null) botaoAnteriorP2.onClick.AddListener(AnteriorRoboP2);
        if (botaoProximoP2 != null) botaoProximoP2.onClick.AddListener(ProximoRoboP2);
        if (botaoConfirmarP2 != null) botaoConfirmarP2.onClick.AddListener(AlternarConfirmacaoP2);

        AtualizarInterface();
    }

    private void Update()
    {
        // Gira lentamente os modelos de preview 3D caso existam na cena
        if (modeloPreviewP1 != null)
            modeloPreviewP1.Rotate(Vector3.up, velocidadeRotacaoPreview * Time.deltaTime, Space.World);

        if (modeloPreviewP2 != null)
            modeloPreviewP2.Rotate(Vector3.up, velocidadeRotacaoPreview * Time.deltaTime, Space.World);
    }

    // --- NAVEGAÇÃO JOGADOR 1 ---
    public void AnteriorRoboP1()
    {
        if (_p1Confirmado || robosDisponiveis.Count == 0) return;

        _indiceP1--;
        if (_indiceP1 < 0) _indiceP1 = robosDisponiveis.Count - 1;
        AtualizarInterface();
    }

    public void ProximoRoboP1()
    {
        if (_p1Confirmado || robosDisponiveis.Count == 0) return;

        _indiceP1 = (_indiceP1 + 1) % robosDisponiveis.Count;
        AtualizarInterface();
    }

    public void AlternarConfirmacaoP1()
    {
        _p1Confirmado = !_p1Confirmado;
        AtualizarInterface();
        VerificarInicioPartida();
    }

    // --- NAVEGAÇÃO JOGADOR 2 ---
    public void AnteriorRoboP2()
    {
        if (_p2Confirmado || robosDisponiveis.Count == 0) return;

        _indiceP2--;
        if (_indiceP2 < 0) _indiceP2 = robosDisponiveis.Count - 1;
        AtualizarInterface();
    }

    public void ProximoRoboP2()
    {
        if (_p2Confirmado || robosDisponiveis.Count == 0) return;

        _indiceP2 = (_indiceP2 + 1) % robosDisponiveis.Count;
        AtualizarInterface();
    }

    public void AlternarConfirmacaoP2()
    {
        _p2Confirmado = !_p2Confirmado;
        AtualizarInterface();
        VerificarInicioPartida();
    }

    // --- ATUALIZAÇÃO DE TEXTOS, CORES E STATUS ---
    private void AtualizarInterface()
    {
        RoboData roboP1 = robosDisponiveis[_indiceP1];
        RoboData roboP2 = robosDisponiveis[_indiceP2];

        // Se os dois jogadores escolherem o mesmo robô, P2 recebe automaticamente a cor secundária
        bool mesmoRobo = (_indiceP1 == _indiceP2);

        if (textoInfoP1 != null)
        {
            string statusP1 = _p1Confirmado ? "<color=#2ECC71>[CONFIRMADO]</color>" : "Escolha seu Robô";
            textoInfoP1.text = FormatarTextoAtributos("JOGADOR 1", roboP1, false, statusP1);
        }

        if (textoInfoP2 != null)
        {
            string statusP2 = _p2Confirmado ? "<color=#2ECC71>[CONFIRMADO]</color>" : "Escolha seu Robô";
            textoInfoP2.text = FormatarTextoAtributos("JOGADOR 2", roboP2, mesmoRobo, statusP2);
        }

        // Trava/destrava setas conforme confirmação
        if (botaoAnteriorP1 != null) botaoAnteriorP1.interactable = !_p1Confirmado;
        if (botaoProximoP1 != null) botaoProximoP1.interactable = !_p1Confirmado;
        if (textoBotaoConfirmarP1 != null) textoBotaoConfirmarP1.text = _p1Confirmado ? "Cancelar" : "Confirmar";

        if (botaoAnteriorP2 != null) botaoAnteriorP2.interactable = !_p2Confirmado;
        if (botaoProximoP2 != null) botaoProximoP2.interactable = !_p2Confirmado;
        if (textoBotaoConfirmarP2 != null) textoBotaoConfirmarP2.text = _p2Confirmado ? "Cancelar" : "Confirmar";

        // Atualiza escala e cor dos modelos 3D de preview (se estiverem atribuídos)
        AtualizarPreview3D(modeloPreviewP1, roboP1, false);
        AtualizarPreview3D(modeloPreviewP2, roboP2, mesmoRobo);
    }

    private string FormatarTextoAtributos(string tituloJogador, RoboData robo, bool usandoCorSecundaria, string status)
    {
        string etiquetaCor = usandoCorSecundaria ? " (Cor Alternativa)" : "";
        return $"<b>{tituloJogador} - {robo.nomeRobo}{etiquetaCor}</b>\n" +
               $"Velocidade: {robo.velocidadeInicial:F1} | Corrida: {robo.velocidadeCorrida:F1}\n" +
               $"Força Empurrão: {robo.forcaEmpurrao:F0} | Recarga: {robo.tempoRecarga:F1}s\n" +
               $"Tamanho: {robo.tamanho:F2}x\n" +
               $"{status}";
    }

    private void AtualizarPreview3D(Transform modelo, RoboData robo, bool usarCorSecundaria)
    {
        if (modelo == null || robo == null) return;

        modelo.localScale = Vector3.one * robo.tamanho;
        Color corAlvo = usarCorSecundaria ? robo.corSecundaria : robo.corPrimaria;

        Renderer[] renderers = modelo.GetComponentsInChildren<Renderer>();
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

    private void VerificarInicioPartida()
    {
        if (_p1Confirmado && _p2Confirmado)
        {
            RoboData roboP1 = robosDisponiveis[_indiceP1];
            RoboData roboP2 = robosDisponiveis[_indiceP2];
            bool p2CorSecundaria = (_indiceP1 == _indiceP2);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.IniciarPartidaComRobos(roboP1, roboP2, p2CorSecundaria);
            }
            else
            {
                Debug.LogWarning("[SelecaoRobo] GameManager não encontrado! Inicie o jogo pela cena Boot.");
            }
        }
    }
}