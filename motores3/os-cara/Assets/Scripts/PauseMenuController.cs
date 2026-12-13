using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    public GameObject painelPause;
    public Button botaoCarregar;
    public string nomeCenaMenuInicial = "MenuInicial";

    private bool _pausado = false;

    private void Start()
    {
        if (painelPause != null)
            painelPause.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            AlternarPause();
    }

    public void AlternarPause()
    {
        _pausado = !_pausado;

        if (painelPause != null)
            painelPause.SetActive(_pausado);

        Time.timeScale = _pausado ? 0f : 1f;

        if (_pausado)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (botaoCarregar != null && SaveSystem.Instance != null)
                botaoCarregar.interactable = SaveSystem.Instance.ExisteSaveNoSlot(1);
        }
    }

    public void BotaoSalvarJogo()
    {
        if (FaseManager.Instance != null)
            FaseManager.Instance.SalvarNoSlotManual();

        if (botaoCarregar != null)
            botaoCarregar.interactable = true;
    }

    public void BotaoCarregarJogo()
    {
        Time.timeScale = 1f;
        _pausado = false;
        FaseManager.CarregarJogoDoSlot(1);
    }

    public void BotaoVoltarAoMenu()
    {
        Time.timeScale = 1f;
        _pausado = false;
        SceneManager.LoadScene(nomeCenaMenuInicial);
    }
}