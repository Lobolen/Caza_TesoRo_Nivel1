using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages the main menu interface, including panel navigation, scene loading, and application exit.
/// </summary>
public class MainMenu : MonoBehaviour
{
    /// <summary>Reference to the credits UI panel.</summary>
    public GameObject creditsMenu;

    /// <summary>Reference to the main menu UI panel.</summary>
    public GameObject mainMenu;

    /// <summary>
    /// Opens the credits panel and hides the main menu panel.
    /// </summary>
    public void OpenCreditsPanel()
    {
        if (mainMenu != null) mainMenu.SetActive(false);
        if (creditsMenu != null) creditsMenu.SetActive(true);
    }

    /// <summary>
    /// Opens the main menu panel and hides the credits panel.
    /// </summary>
    public void OpenMenuPanel()
    {
        if (creditsMenu != null) creditsMenu.SetActive(false);
        if (mainMenu != null) mainMenu.SetActive(true);
    }

    /// <summary>
    /// Quits the application when running in a standalone build.
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    /// <summary>
    /// Loads the primary gameplay scene.
    /// </summary>
    public void PlayGame()
    {
        SceneManager.LoadScene("Level_1");
    }
}