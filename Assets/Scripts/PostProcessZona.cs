using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Activa/desactiva volúmenes de post-procesado URP al entrar en una zona.
/// Attach a: Mismo GameObject que TriggerZona.
/// En Unity 6 URP: usa Volume components (Bloom, Vignette, Color Adjustments, etc.)
/// </summary>
public class PostProcessZona : MonoBehaviour
{
    [Header("Volúmenes de post-procesado")]
    [Tooltip("Arrastrar el Volume de esta habitación")]
    public Volume volumenHabitacion;

    [Tooltip("Volumen global por defecto (fuera de habitaciones)")]
    public Volume volumenGlobal;

    [Header("Transición")]
    public float tiempoTransicion = 1.5f;

    private Coroutine transicionActual;

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        if (transicionActual != null) StopCoroutine(transicionActual);
        transicionActual = StartCoroutine(TransicionarVolumen(volumenHabitacion, 1f));
        if (volumenGlobal != null)
            StartCoroutine(TransicionarVolumen(volumenGlobal, 0f));
    }

    void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        if (transicionActual != null) StopCoroutine(transicionActual);
        transicionActual = StartCoroutine(TransicionarVolumen(volumenHabitacion, 0f));
        if (volumenGlobal != null)
            StartCoroutine(TransicionarVolumen(volumenGlobal, 1f));
    }

    System.Collections.IEnumerator TransicionarVolumen(Volume vol, float pesoDestino)
    {
        if (vol == null) yield break;

        float pesoInicial = vol.weight;
        float t = 0f;
        while (t < tiempoTransicion)
        {
            t += Time.deltaTime;
            vol.weight = Mathf.Lerp(pesoInicial, pesoDestino, t / tiempoTransicion);
            yield return null;
        }
        vol.weight = pesoDestino;
    }
}
