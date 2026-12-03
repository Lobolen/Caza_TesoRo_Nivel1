using UnityEngine;
using TMPro;

/// <summary>
/// Manages the primary dungeon game loop, including quest progress, key collection, UI instructions, and exit door unlocking.
/// </summary>
public class DungeonQuestManager : MonoBehaviour
{
    /// <summary>Singleton instance of the dungeon quest manager.</summary>
    public static DungeonQuestManager Instance;

    [Header("Interfaz de Usuario (UI)")]
    /// <summary>Reference to the TextMeshPro UI component displaying instructions.</summary>
    public TextMeshProUGUI textoInstrucciones; 

    [Header("Elementos del Nivel")]
    /// <summary>Reference to the exit door game object.</summary>
    public GameObject puertaSalida; 

    [Header("Estado del Juego")]
    /// <summary>Indicates whether the diamond has been collected.</summary>
    public bool diamanteTomado = false;
    
    /// <summary>Current number of keys found by the player.</summary>
    private int llavesEncontradas = 0;
    
    /// <summary>Total number of keys required to open the exit door.</summary>
    public int totalLlavesRequeridas = 3;

    /// <summary>
    /// Initializes the singleton instance.
    /// </summary>
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    /// <summary>
    /// Sets the initial quest instructions on start.
    /// </summary>
    void Start()
    {
        ActualizarTextoUI("Toma el Diamante y escapa..");
    }

    /// <summary>
    /// Handles diamond collection and updates the quest state and UI.
    /// </summary>
    public void TomarDiamante()
    {
        if (diamanteTomado) return;

        diamanteTomado = true;
        ActualizarTextoUI("Busca 3 llaves en los cofres de la mazmorra.");
        Debug.Log("Diamante tomado. Misión iniciada.");
    }

    /// <summary>
    /// Handles chest interaction logic, key incrementing, and triggers door unlocking if criteria are met.
    /// </summary>
    public void InteractuarConCofre()
    {
        if (!diamanteTomado)
        {
            ActualizarTextoUI("Primero debes tomar el diamante.");
            return;
        }

        // Solo suma si aún faltan llaves para llegar al total requerido (3)
        if (llavesEncontradas < totalLlavesRequeridas)
        {
            llavesEncontradas++;
            ActualizarTextoUI("Llaves: " + llavesEncontradas + " / " + totalLlavesRequeridas);
            Debug.Log("Llave encontrada: " + llavesEncontradas);

            // Se activa estrictamente al llegar o superar las 3 llaves
            if (llavesEncontradas >= totalLlavesRequeridas)
            {
                AbrirPuertaFinal();
            }
        }
    }

    /// <summary>
    /// Unlocks and opens the exit door through the rotation script when all keys are found.
    /// </summary>
    void AbrirPuertaFinal()
    {
        if (puertaSalida != null)
        {
            // Llama al script de rotación de la puerta
            RotarPuerta rotador = puertaSalida.GetComponent<RotarPuerta>();
            if (rotador != null)
            {
                rotador.Abrir();
            }

            ActualizarTextoUI("¡Las 3 llaves encontradas! La puerta se ha abierto.");
            Debug.Log("¡Puerta abierta con éxito!");
        }
    }

    /// <summary>
    /// Updates the text displayed on the user interface instructions panel.
    /// </summary>
    /// <param name="mensaje">The message to display.</param>
    void ActualizarTextoUI(string mensaje)
    {
        if (textoInstrucciones != null)
        {
            textoInstrucciones.text = mensaje;
        }
    }
}