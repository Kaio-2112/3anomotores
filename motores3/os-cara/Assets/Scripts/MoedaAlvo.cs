using UnityEngine;

public class MoedaAlvo : MonoBehaviour
{
    public enum TipoMoeda { Pequena, Grande }

    [Header("ID Único na Fase (Ex: F1_M01)")]
    public string idUnicoMoeda;

    [Header("Configuração")]
    public TipoMoeda tipo = TipoMoeda.Pequena;
    public float velocidadeRotacao = 130f;

    [Header("Escalas Proporcionais (Cubo/Quadrado)")]
    public Vector3 escalaPequena = new Vector3(1f, 1f, 1f);
    public Vector3 escalaGrande = new Vector3(2f, 2f, 2f);

    [Header("Cores")]
    public Color corPequena = Color.white;
    public Color corGrande = Color.black;

    private int _tirosRestantes;
    private int _valorPontos;
    private bool _coletada = false;

    public bool FoiColetada => _coletada;

    private void Awake()
    {
        AplicarConfiguracaoTipo();
    }

    private void OnValidate()
    {
        AplicarConfiguracaoTipo();
    }

    private void AplicarConfiguracaoTipo()
    {
        Color corEscolhida;

        if (tipo == TipoMoeda.Pequena)
        {
            _tirosRestantes = 5;
            _valorPontos = 1;
            transform.localScale = escalaPequena;
            corEscolhida = corPequena;
        }
        else
        {
            _tirosRestantes = 10;
            _valorPontos = 3;
            transform.localScale = escalaGrande;
            corEscolhida = corGrande;
        }

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        MaterialPropertyBlock propBlock = new MaterialPropertyBlock();

        foreach (Renderer rend in renderers)
        {
            if (rend is ParticleSystemRenderer) continue;

            rend.GetPropertyBlock(propBlock);
            propBlock.SetColor("_BaseColor", corEscolhida); // URP / HDRP
            propBlock.SetColor("_Color", corEscolhida);     // Built-in Render Pipeline
            rend.SetPropertyBlock(propBlock);
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, velocidadeRotacao * Time.deltaTime, Space.World);
    }

    public void ReceberTiro()
    {
        if (_coletada) return;

        _tirosRestantes--;
        if (_tirosRestantes <= 0)
        {
            _coletada = true;
            gameObject.SetActive(false);

            if (FaseManager.Instance != null)
                FaseManager.Instance.RegistrarMoedaColetada(idUnicoMoeda, _valorPontos);
        }
    }

    public void MarcarComoJaColetadaNoLoad()
    {
        _coletada = true;
        gameObject.SetActive(false);
    }
}