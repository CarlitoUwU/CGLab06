
using UnityEngine;
using System.Collections;

/// <summary>
/// Puerta/portal interactivo que teletransporta al jugador entre habitaciones.
/// Usa Raycast (vía PlayerController) para detectar interacción.
/// Attach a: GameObject de la puerta. Asignar Layer "Interactivo".
/// </summary>
public class CambioEscena : MonoBehaviour, IInteractivo
{
    [Header("Destino")]
    public Transform puntoDestino;      // Arrastrar el SpawnPoint de la otra habitación
    public string nombreHabitacion = "Habitación del Terror";

    [Header("Efecto de Transición")]
    public float tiempoFadeNegro = 0.8f;

    [Header("Referencia al jugador")]
    public CharacterController jugador;  // Arrastrar el Player

    // Llamado desde PlayerController cuando el jugador presiona E
    public void Interactuar()
    {
        if (puntoDestino == null)
        {
            Debug.LogWarning("CambioEscena: No se asignó el punto de destino.");
            return;
        }

        StartCoroutine(TransicionarHabitacion());
    }

    IEnumerator TransicionarHabitacion()
    {
        // Bloquear movimiento durante transición
        PlayerController pc = jugador?.GetComponent<PlayerController>()
                              ?? FindFirstObjectByType<PlayerController>();
        pc?.SetBloqueado(true);

        // Fade a negro
        UIManager.Instancia?.IniciarFade(tiempoFadeNegro, true);
        yield return new WaitForSeconds(tiempoFadeNegro);

        // Teletransportar - desactivar CC momentáneamente para evitar glitches
        if (jugador != null)
        {
            jugador.enabled = false;
            jugador.transform.position = puntoDestino.position;
            jugador.transform.rotation = puntoDestino.rotation;
            jugador.enabled = true;
        }

        // Fade de vuelta
        UIManager.Instancia?.IniciarFade(tiempoFadeNegro, false);
        yield return new WaitForSeconds(tiempoFadeNegro);

        pc?.SetBloqueado(false);
    }
}
