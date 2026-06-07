using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Trigger invisible que detecta cuando el jugador entra en una habitación.
/// Úsalo para cambiar música, efectos de post-procesado o comportamiento de linterna.
/// Attach a: GameObject vacío con Collider (IsTrigger=true) cubriendo la habitación.
/// </summary>
[RequireComponent(typeof(Collider))]
public class TriggerZona : MonoBehaviour
{
    public enum TipoHabitacion { Miedo, Tristeza, Neutral }

    [Header("Tipo de habitación")]
    public TipoHabitacion tipoHabitacion = TipoHabitacion.Neutral;

    [Header("Eventos personalizados (opcional)")]
    public UnityEvent alEntrar;
    public UnityEvent alSalir;

    [Header("Referencias (opcional)")]
    public LinternaController linterna;
    public AudioSource musicaAmbiental;
    public AudioClip clipMusica;

    void Start()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        alEntrar?.Invoke();
        AplicarEfectosEntrada();
    }

    void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        alSalir?.Invoke();

        // Reset linterna a estado normal
        if (linterna != null && tipoHabitacion == TipoHabitacion.Miedo)
            linterna.SalirZonaMiedo();
    }

    void AplicarEfectosEntrada()
    {
        // Efectos según tipo de habitación
        switch (tipoHabitacion)
        {
            case TipoHabitacion.Miedo:
                if (linterna != null) linterna.EntrarZonaMiedo();
                Debug.Log("[TriggerZona] Entrando a zona de MIEDO");
                break;

            case TipoHabitacion.Tristeza:
                Debug.Log("[TriggerZona] Entrando a zona de TRISTEZA");
                break;
        }

        // Cambiar música ambiental
        if (musicaAmbiental != null && clipMusica != null)
        {
            musicaAmbiental.clip = clipMusica;
            musicaAmbiental.Play();
        }
    }
}
