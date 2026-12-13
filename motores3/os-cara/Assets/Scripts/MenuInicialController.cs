using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuInicialController : MonoBehaviour
{
    public Button botaoContinuar; // Fica acima de Novo Jogo (só aparece se Slot 0 existir)
    public Button botaoCarregar;  // Slot 1
    public string nomePrimeiraFase = "Fase1";

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        bool temAutosave = SaveSystem.Instance != null && SaveSystem.Instance.ExisteSaveNoSlot(0);
        bool temSaveManual = SaveSystem.Instance != null && SaveSystem.Instance.ExisteSaveNoSlot(1);

        if (botaoContinuar != null)
            botaoContinuar.gameObject.SetActive(temAutosave);

        if (botaoCarregar != null)
            botaoCarregar.interactable = temSaveManual;
    }

    public void ContinuarJogo() => FaseManager.CarregarJogoDoSlot(0);
    public void NovoJogo() => SceneManager.LoadScene(nomePrimeiraFase);
    public void CarregarJogo() => FaseManager.CarregarJogoDoSlot(1);

    public void SairDoJogo()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}