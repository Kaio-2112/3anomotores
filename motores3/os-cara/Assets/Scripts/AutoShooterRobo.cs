using UnityEngine;

public class AutoShooterRobo : MonoBehaviour
{
    public Transform pontoDeSaidaTiro;
    public float cadenciaTiros = 0.2f;
    public float alcanceMaximo = 25f;

    private float _proximoTiroTimer;

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        _proximoTiroTimer -= Time.deltaTime;

        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.F)) && _proximoTiroTimer <= 0f)
        {
            Transform moedaMaisProxima = BuscarMoedaMaisProxima();
            if (moedaMaisProxima != null && TiroPoolManager.Instance != null)
            {
                _proximoTiroTimer = cadenciaTiros;

                Vector3 origem = pontoDeSaidaTiro != null
                    ? pontoDeSaidaTiro.position
                    : transform.position + Vector3.up * 0.8f;

                TiroController tiro = TiroPoolManager.Instance.TiroPool.Get();
                tiro.Inicializar(origem, moedaMaisProxima);
            }
        }
    }

    private Transform BuscarMoedaMaisProxima()
    {
        MoedaAlvo[] moedas = FindObjectsByType<MoedaAlvo>();
        Transform maisProxima = null;
        float menorDistancia = alcanceMaximo;

        foreach (MoedaAlvo moeda in moedas)
        {
            if (!moeda.gameObject.activeInHierarchy || moeda.FoiColetada) continue;

            float dist = Vector3.Distance(transform.position, moeda.transform.position);
            if (dist < menorDistancia)
            {
                menorDistancia = dist;
                maisProxima = moeda.transform;
            }
        }

        return maisProxima;
    }
}