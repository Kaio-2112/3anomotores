using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public TextMeshProUGUI textoMoedas;

    private void OnEnable()
    {
        FaseManager.OnMoedasAtualizadas += AtualizarTexto;
    }

    private void OnDisable()
    {
        FaseManager.OnMoedasAtualizadas -= AtualizarTexto;
    }

    private void AtualizarTexto(int quantidade)
    {
        if (textoMoedas != null)
            textoMoedas.text = $"Moedas: {quantidade}";
    }
}