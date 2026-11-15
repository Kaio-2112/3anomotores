using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "GuerraDeRobos/RoboData")]
public class RoboData : ScriptableObject
{
    [Header("Identificação")]
    public string nomeRobo = "Robô Padrão";

    [Header("Aparência (2 Cores)")]
    public Color corPrimaria = Color.blue;
    public Color corSecundaria = Color.red;

    [Header("Atributos do Robô")]
    [Tooltip("Escala do robô na arena (1 = tamanho normal)")]
    [Range(0.7f, 1.4f)]
    public float tamanho = 1.0f;

    [Tooltip("Velocidade normal ao andar")]
    public float velocidadeInicial = 2.5f;

    [Tooltip("Velocidade ao correr (Sprint)")]
    public float velocidadeCorrida = 5.5f;

    [Tooltip("Força horizontal base do empurrão")]
    public float forcaEmpurrao = 14.0f;

    [Tooltip("Força vertical (altura do arco do empurrão)")]
    public float forcaVertical = 7.0f;

    [Tooltip("Tempo em segundos para recarregar o empurrão")]
    public float tempoRecarga = 3.0f;
}