using UnityEngine;

public class TiroController : MonoBehaviour
{
    public float velocidade = 22f;
    public float tempoMaximoVida = 3f;

    private Transform _alvo;
    private float _timer;
    private bool _liberado;

    public void Inicializar(Vector3 posicaoInicial, Transform alvoMoeda)
    {
        transform.position = posicaoInicial;
        _alvo = alvoMoeda;
        _timer = 0f;
        _liberado = false;

        if (_alvo != null)
            transform.LookAt(_alvo);
    }

    private void Update()
    {
        if (_liberado) return;

        _timer += Time.deltaTime;
        if (_timer >= tempoMaximoVida)
        {
            DevolverParaPool();
            return;
        }

        if (_alvo != null && _alvo.gameObject.activeInHierarchy)
        {
            Vector3 direcao = (_alvo.position - transform.position).normalized;
            transform.position += direcao * velocidade * Time.deltaTime;
            transform.forward = direcao;
        }
        else
        {
            transform.position += transform.forward * velocidade * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_liberado) return;

        MoedaAlvo moeda = other.GetComponentInParent<MoedaAlvo>();
        if (moeda != null)
        {
            moeda.ReceberTiro();
            DevolverParaPool();
        }
    }

    private void DevolverParaPool()
    {
        if (_liberado) return;
        _liberado = true;

        if (TiroPoolManager.Instance != null)
            TiroPoolManager.Instance.ReleaseTiro(this);
        else
            gameObject.SetActive(false);
    }
}