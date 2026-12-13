using UnityEngine;

public class MoedaAlvo : MonoBehaviour
{
    public enum TipoMoeda { Pequena, Grande }

    [Header("ID Único na Fase (Ex: F1_M01)")]
    public string idUnicoMoeda;

    [Header("Configuração")]
    public TipoMoeda tipo = TipoMoeda.Pequena;
    public float velocidadeRotacao = 90f;

    [Header("Escalas Proporcionais (Cilindro Achatado)")]
    public Vector3 escalaPequena = new Vector3(1f, 0.3f, 1f);
    public Vector3 escalaGrande = new Vector3(1.6f, 0.48f, 1.6f);

    [Header("Materiais (Cores)")]
    public Material materialPequena;
    public Material materialGrande;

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
        Material matEscolhido;

        if (tipo == TipoMoeda.Pequena)
        {
            _tirosRestantes = 5;
            _valorPontos = 1;
            transform.localScale = escalaPequena;
            matEscolhido = materialPequena;
        }
        else
        {
            _tirosRestantes = 10;
            _valorPontos = 3;
            transform.localScale = escalaGrande;
            matEscolhido = materialGrande;
        }

        if (matEscolhido != null)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer rend in renderers)
            {
                if (rend is ParticleSystemRenderer) continue;
                rend.sharedMaterial = matEscolhido;
            }
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, velocidadeRotacao * Time.deltaTime, Space.Self);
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