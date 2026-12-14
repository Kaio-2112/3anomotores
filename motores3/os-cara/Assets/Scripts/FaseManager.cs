using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class FaseManager : MonoBehaviour
{
    public static FaseManager Instance { get; private set; }

    private static bool _carregandoSave = false;
    private static SaveSystem.SaveData _dadosParaAplicar;

    public static event Action<int> OnMoedasAtualizadas;

    [Header("Configuração da Fase")]
    public string nomeProximaFase = "Fase2";
    public Transform pontoInicialPlayer;
    public Transform playerTransform;
    public float alturaMorteY = -10f;

    [Header("UI da Fase")]
    public GameObject painelVitoriaFase;
    public TextMeshProUGUI textoMensagemVitoria;

    private int _moedasAtuais = 0;
    private int _totalPontosPossiveisNaFase = 0;
    private List<string> _idsMoedasColetadasAtuais = new List<string>();

    private bool _checkpointAtivado = false;
    private Vector3 _posicaoCentroCheckpoint = Vector3.zero;
    private int _moedasNoMomentoDoCheckpoint = 0;
    private List<string> _idsMoedasNoMomentoDoCheckpoint = new List<string>();

    private bool _faseConcluida = false;
    private bool _morrendo = false;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        _morrendo = false;

        if (painelVitoriaFase != null)
            painelVitoriaFase.SetActive(false);

        CalcularTotalPontosDaFase();

        if (_carregandoSave && _dadosParaAplicar != null)
        {
            AplicarDadosCarregados(_dadosParaAplicar);
            _carregandoSave = false;
            _dadosParaAplicar = null;
        }
        else
        {
            _moedasAtuais = 0;
            _idsMoedasColetadasAtuais.Clear();
            _checkpointAtivado = false;
            _moedasNoMomentoDoCheckpoint = 0;
            _idsMoedasNoMomentoDoCheckpoint.Clear();

            if (pontoInicialPlayer != null && playerTransform != null)
                TeleportarPlayer(pontoInicialPlayer.position);
        }

        OnMoedasAtualizadas?.Invoke(_moedasAtuais);
    }

    private void Update()
    {
        if (_faseConcluida && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            _carregandoSave = false;
            SceneManager.LoadScene(nomeProximaFase);
            return;
        }

        if (!_faseConcluida && !_morrendo && playerTransform != null && playerTransform.position.y < alturaMorteY)
        {
            _morrendo = true;
            MorrerERecarregarCheckpoint();
        }
    }

    private void CalcularTotalPontosDaFase()
    {
        _totalPontosPossiveisNaFase = 0;
        MoedaAlvo[] todasMoedas = FindObjectsByType<MoedaAlvo>(FindObjectsSortMode.None);
        foreach (MoedaAlvo m in todasMoedas)
            _totalPontosPossiveisNaFase += (m.tipo == MoedaAlvo.TipoMoeda.Pequena) ? 1 : 3;
    }

    public void RegistrarMoedaColetada(string idMoeda, int valor)
    {
        _moedasAtuais += valor;
        if (!string.IsNullOrEmpty(idMoeda) && !_idsMoedasColetadasAtuais.Contains(idMoeda))
            _idsMoedasColetadasAtuais.Add(idMoeda);

        OnMoedasAtualizadas?.Invoke(_moedasAtuais);
    }

    public void AtivarCheckpoint(Vector3 centroDoCheckpoint)
    {
        if (_checkpointAtivado) return;

        _checkpointAtivado = true;
        _posicaoCentroCheckpoint = centroDoCheckpoint;
        _moedasNoMomentoDoCheckpoint = _moedasAtuais;
        _idsMoedasNoMomentoDoCheckpoint = new List<string>(_idsMoedasColetadasAtuais);

        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.SalvarProgresso(
                0,
                SceneManager.GetActiveScene().name,
                true,
                _posicaoCentroCheckpoint,
                _moedasNoMomentoDoCheckpoint,
                _idsMoedasNoMomentoDoCheckpoint
            );
        }
    }

    public void MorrerERecarregarCheckpoint()
    {
        if (SaveSystem.Instance != null && SaveSystem.Instance.ExisteSaveNoSlot(0))
        {
            CarregarJogoDoSlot(0);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void SalvarNoSlotManual()
    {
        if (SaveSystem.Instance == null) return;

        Vector3 posParaSalvar = _checkpointAtivado
            ? _posicaoCentroCheckpoint
            : (pontoInicialPlayer != null ? pontoInicialPlayer.position : Vector3.zero);

        string cenaAtual = SceneManager.GetActiveScene().name;

        // Salva no Slot 1 (Manual)
        SaveSystem.Instance.SalvarProgresso(
            1,
            cenaAtual,
            _checkpointAtivado,
            posParaSalvar,
            _moedasNoMomentoDoCheckpoint,
            _idsMoedasNoMomentoDoCheckpoint
        );

        // Replica exatamente o mesmo save no Slot 0 (Autosave)
        SaveSystem.Instance.SalvarProgresso(
            0,
            cenaAtual,
            _checkpointAtivado,
            posParaSalvar,
            _moedasNoMomentoDoCheckpoint,
            _idsMoedasNoMomentoDoCheckpoint
        );
    }

    public static void CarregarJogoDoSlot(int slot)
    {
        if (SaveSystem.Instance == null) return;

        if (SaveSystem.Instance.LoadDataInFile(slot))
        {
            SaveSystem.SaveData data = SaveSystem.Instance.GetSlotData(slot);
            _dadosParaAplicar = new SaveSystem.SaveData();
            _dadosParaAplicar.FromJson(data.ToJson());
            _carregandoSave = true;

            // Se carregou do Slot 1, replica o save carregado para o Slot 0
            if (slot == 1)
            {
                SaveSystem.Instance.SalvarProgresso(
                    0,
                    data.nomeFase,
                    data.checkpointAtivado,
                    data.checkpointPos,
                    data.moedasSalvas,
                    new List<string>(data.moedasColetadasIDs)
                );
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(data.nomeFase);
        }
    }

    private void AplicarDadosCarregados(SaveSystem.SaveData data)
    {
        _checkpointAtivado = data.checkpointAtivado;
        _posicaoCentroCheckpoint = data.checkpointPos;
        _moedasNoMomentoDoCheckpoint = data.moedasSalvas;
        _idsMoedasNoMomentoDoCheckpoint = new List<string>(data.moedasColetadasIDs);

        _moedasAtuais = data.moedasSalvas;
        _idsMoedasColetadasAtuais = new List<string>(data.moedasColetadasIDs);

        MoedaAlvo[] todasMoedas = FindObjectsByType<MoedaAlvo>(FindObjectsSortMode.None);
        foreach (MoedaAlvo m in todasMoedas)
        {
            if (_idsMoedasColetadasAtuais.Contains(m.idUnicoMoeda))
                m.MarcarComoJaColetadaNoLoad();
        }

        if (_checkpointAtivado)
            TeleportarPlayer(_posicaoCentroCheckpoint);
        else if (pontoInicialPlayer != null)
            TeleportarPlayer(pontoInicialPlayer.position);
    }

    private void TeleportarPlayer(Vector3 destino)
    {
        if (playerTransform == null) return;

        CharacterController cc = playerTransform.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerTransform.position = destino;

        if (cc != null) cc.enabled = true;
    }

    public void CompletarFase()
    {
        if (_faseConcluida) return;
        _faseConcluida = true;

        Time.timeScale = 0f;

        if (painelVitoriaFase != null)
            painelVitoriaFase.SetActive(true);

        if (textoMensagemVitoria != null)
        {
            textoMensagemVitoria.text = $"FASE CONCLUÍDA!\n" +
                                        $"Moedas Coletadas: {_moedasAtuais} / {_totalPontosPossiveisNaFase}\n\n" +
                                        $"Pressione qualquer tecla para continuar...";
        }

        if (SaveSystem.Instance != null && nomeProximaFase != "MenuInicial")
        {
            SaveSystem.Instance.SalvarProgresso(0, nomeProximaFase, false, Vector3.zero, 0, new List<string>());
        }
    }
}