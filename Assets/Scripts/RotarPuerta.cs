using System.Collections;
using UnityEngine;

/// <summary>
/// Controls the door opening mechanism, handles collider state changes, and triggers win conditions when passed.
/// </summary>
public class RotarPuerta : MonoBehaviour
{
    /// <summary>Degrees the door will rotate.</summary>
    public float anguloApertura = 90f; // Grados que girará la puerta
    
    /// <summary>Speed at which the door opens.</summary>
    public float velocidadGiro = 2f;   // Velocidad de apertura
    
    /// <summary>Initial rotation of the door at start.</summary>
    private Quaternion rotacionInicial;
    
    /// <summary>Target final rotation of the door.</summary>
    private Quaternion rotacionFinal;
    
    /// <summary>Indicates whether the door is currently opening.</summary>
    private bool estaAbriendo = false;
    
    /// <summary>Indicates whether the door has been opened.</summary>
    private bool puertaAbierta = false;

    /// <summary>
    /// Initializes the initial and final rotation values for the door.
    /// </summary>
    void Start()
    {
        rotacionInicial = transform.rotation;
        rotacionFinal = rotacionInicial * Quaternion.Euler(0, anguloApertura, 0);
    }

    /// <summary>
    /// Initiates the door opening sequence and sets the collider to trigger mode.
    /// </summary>
    public void Abrir()
    {
        if (!estaAbriendo)
        {
            puertaAbierta = true;
            StartCoroutine(GirarPuerta());

            // Cambia el colisionador a Trigger para poder atravesarla una vez abierta
            BoxCollider colisionadorSolido = GetComponent<BoxCollider>();
            if (colisionadorSolido != null)
            {
                colisionadorSolido.isTrigger = true;
            }
        }
    }

    /// <summary>
    /// Smoothly rotates the door from its initial rotation to its final rotation over time.
    /// </summary>
    IEnumerator GirarPuerta()
    {
        estaAbriendo = true;
        float tiempo = 0;
        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime * velocidadGiro;
            transform.rotation = Quaternion.Slerp(rotacionInicial, rotacionFinal, tiempo);
            yield return null;
        }
        transform.rotation = rotacionFinal;
    }

    /// <summary>
    /// Detects when the player crosses the open door trigger to invoke the win state.
    /// </summary>
    /// <param name="other">The collider entering the trigger zone.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (puertaAbierta)
        {
            if (other.name.Contains("XR Origin") || other.name.Contains("Main Camera") || other.CompareTag("Player"))
            {
                GameManagerFin gestorFin = FindFirstObjectByType<GameManagerFin>();
                if (gestorFin != null)
                {
                    gestorFin.GanarJuego();
                }
            }
        }
    }
}