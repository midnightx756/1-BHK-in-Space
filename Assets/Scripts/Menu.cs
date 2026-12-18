using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(1); // Main Game
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0); // Main Menu
    }
}
