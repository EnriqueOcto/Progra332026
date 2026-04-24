using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject logIn;
    public GameObject createAccount;

    public void Awake()
    {
        Time.timeScale = 0f;
    }

    public void OpenLogInPanel()
    {
        logIn.SetActive(true);
        createAccount.SetActive(false);
    }

    public void OpenCreateaccountPanel()
    {
        logIn.SetActive(false);
        createAccount.SetActive(true);
    }

    public void ClosePanels() 
    { 
        logIn.SetActive(false);
        createAccount.SetActive(false);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
