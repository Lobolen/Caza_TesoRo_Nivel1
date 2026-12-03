using UnityEngine;
using TMPro; // Necesario para usar TextMeshPro

/// <summary>
/// Manages a countdown timer, updates the UI text formatting, and triggers the game over state when time runs out.
/// </summary>
public class Temporizador : MonoBehaviour
{
    [Header("Tiempo en segundos")]
    /// <summary>Remaining time in seconds.</summary>
    public float tiempoRestante = 180f;
    
    /// <summary>Reference to the TextMeshPro UI component displaying the timer.</summary>
    public TextMeshProUGUI textoCronometro; // Arrastra aquí tu texto de UI
    
    /// <summary>Reference to the game manager handling win/loss conditions.</summary>
    public GameManagerFin gameManagerFin;  // Referencia al script que activa el Game Over

    /// <summary>Indicates whether the countdown timer is currently active.</summary>
    private bool cronometroActivo = true;

    /// <summary>
    /// Updates the countdown every frame if active and handles time expiration.
    /// </summary>
    void Update()
    {
        if (cronometroActivo)
        {
            if (tiempoRestante > 0)
            {
                tiempoRestante -= Time.deltaTime;
                ActualizarFormatoTexto(tiempoRestante);
            }
            else
            {
                tiempoRestante = 0;
                cronometroActivo = false;
                TerminarTiempo();
            }
        }
    }

    /// <summary>
    /// Formats the remaining time into minutes and seconds and updates the UI text component.
    /// </summary>
    /// <param name="tiempoEnSegundos">The current time remaining in seconds.</param>
    void ActualizarFormatoTexto(float tiempoEnSegundos)
    {
        int minutos = Mathf.FloorToInt(tiempoEnSegundos / 60);
        int segundos = Mathf.FloorToInt(tiempoEnSegundos % 60);

        if (textoCronometro != null)
        {
            textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    /// <summary>
    /// Executes actions when the timer expires, invoking the game over condition.
    /// </summary>
    void TerminarTiempo()
    {
        Debug.Log("¡Se acabó el tiempo!");
        if (gameManagerFin != null)
        {
            gameManagerFin.PerderJuego(); 
        }
    }
}