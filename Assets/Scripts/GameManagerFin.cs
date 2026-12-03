using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages game states, including win/loss conditions, UI panel toggling, level resetting, and player repositioning.
/// </summary>
public class GameManagerFin : MonoBehaviour
{
    /// <summary>UI panel displayed when the player wins the game.</summary>
    public GameObject panelGanaste;
    
    /// <summary>UI panel displayed when the player loses the game.</summary>
    public GameObject panelPerdiste;

    [Header("Reposicionamiento al iniciar (opcional)")]
    /// <summary>Reference to the XR Origin transform for repositioning.</summary>
    public Transform xrOrigin;
    
    /// <summary>Reference to the start point transform.</summary>
    public Transform puntoInicio;

    /// <summary>
    /// Initializes game time scale and repositions the player if starting parameters are set.
    /// </summary>
    void Start()
    {
        Time.timeScale = 1f;

        // Si esta copia del script no tiene asignados estos campos, no hace nada.
        if (xrOrigin == null || puntoInicio == null) return;

        CharacterController cc = xrOrigin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        xrOrigin.SetPositionAndRotation(puntoInicio.position, puntoInicio.rotation);

        if (cc != null) cc.enabled = true;
    }

    /// <summary>
    /// Activates the win panel and pauses the game time.
    /// </summary>
    public void GanarJuego()
    {
        if (panelGanaste != null)
        {
            panelGanaste.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego
        }
    }

    /// <summary>
    /// Activates the lose panel and pauses the game time.
    /// </summary>
    public void PerderJuego()
    {
        if (panelPerdiste != null)
        {
            panelPerdiste.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego
        }
    }

    /// <summary>
    /// Detects when the player crosses the finish trigger to win the game.
    /// </summary>
    /// <param name="other">The collider entering the trigger zone.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.name.Contains("Main Camera") || other.name.Contains("XR Origin"))
        {
            GanarJuego();
        }
    }

    /// <summary>
    /// Resets the time scale and reloads the current active scene.
    /// </summary>
    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Resets the time scale and returns the player to the main menu scene.
    /// </summary>
    public void irAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}