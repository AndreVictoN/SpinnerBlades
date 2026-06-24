using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenuManager : MonoBehaviour
{
    [SerializeField] private string nameLevelGame;
    [SerializeField] private GameObject panelLevelMenu;
    [SerializeField] private GameObject panelCharacter;
    [SerializeField] private string nameMainMenu;

    public void Play()
    {
        SceneManager.LoadScene(nameLevelGame);
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(nameMainMenu);
    }

    public void OpenCharacter()
    {
        panelLevelMenu.SetActive(false);
        panelCharacter.SetActive(true);
    }

    public void CloseCharacter()
    {
        panelCharacter.SetActive(false);
        panelLevelMenu.SetActive(true);
    }
}
