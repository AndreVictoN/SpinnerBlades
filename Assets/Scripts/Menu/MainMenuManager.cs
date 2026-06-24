using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    [SerializeField] private string nameLevelGame;
    [SerializeField] private GameObject panelMainMenu;
    [SerializeField] private GameObject panelOption;

    [SerializeField] private GameObject panelCredits;

    public void Play()
    {
        SceneManager.LoadScene(nameLevelGame);
    }

    public void OpenOption()
    {
        panelMainMenu.SetActive(false);
        panelOption.SetActive(true);
    }

    public void CloseOption()
    {
        panelOption.SetActive(false);
        panelMainMenu.SetActive(true);
    }

    public void OpenCredits()
    {
        panelMainMenu.SetActive(false);
        panelCredits.SetActive(true);
    }

    public void CloseCredits()
    {
        panelCredits.SetActive(false);
        panelMainMenu.SetActive(true);
    }

    public void CloseGame()
    {
        Debug.Log("Exit the game");
        Application.Quit();
    }
}
