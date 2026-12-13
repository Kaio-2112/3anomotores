using UnityEngine;
using UnityEngine.SceneManagement;

public class BootLoader : MonoBehaviour
{
    public string nomeCenaMenuInicial = "MenuInicial";

    private void Start()
    {
        SceneManager.LoadScene(nomeCenaMenuInicial);
    }
}