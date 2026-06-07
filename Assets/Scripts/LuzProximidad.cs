using UnityEngine;
using System.Collections;

/// <summary>
/// Luz que se activa cuando el jugador se acerca (OnTriggerEnter).
/// Attach a: GameObject con Light + Collider (IsTrigger = true).
/// El Collider define el radio de activación.
/// </summary>
[RequireComponent(typeof(Light))]
[RequireComponent(typeof(Collider))]
public class LuzProximidad : MonoBehaviour
{
    [Header("Configuración")]
    public float intensidadObjetivo = 1.5f;
    public float tiempoFadeIn = 1.2f;       // Segundos para encenderse
    public float tiempoFadeOut = 2.0f;      // Segundos para apagarse
    public bool mantenerEncendida = false;  // Si true, no se apaga al salir

    [Header("Tipo de efecto")]
    public TipoEfecto efecto = TipoEfecto.Normal;

    public enum TipoEfecto { Normal, Parpadeo, PulsoSuave }

    private Light luz;
    private Coroutine fadeActual;
    private float tiempoParpadeo;

    void Start()
    {
        luz = GetComponent<Light>();
        luz.intensity = 0f;

        // Asegurarse que el collider es trigger
        GetComponent<Collider>().isTrigger = true;
    }

    void Update()
    {
        if (luz.intensity > 0.01f && efecto == TipoEfecto.Parpadeo)
            AplicarParpadeo();
        else if (luz.intensity > 0.01f && efecto == TipoEfecto.PulsoSuave)
            AplicarPulso();
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        if (fadeActual != null) StopCoroutine(fadeActual);
        fadeActual = StartCoroutine(FadeIntensidad(luz.intensity, intensidadObjetivo, tiempoFadeIn));
    }

    void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player") || mantenerEncendida) return;

        if (fadeActual != null) StopCoroutine(fadeActual);
        fadeActual = StartCoroutine(FadeIntensidad(luz.intensity, 0f, tiempoFadeOut));
    }

    IEnumerator FadeIntensidad(float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            luz.intensity = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        luz.intensity = hasta;
    }

    void AplicarParpadeo()
    {
        tiempoParpadeo += Time.deltaTime * 8f;
        float ruido = Mathf.PerlinNoise(tiempoParpadeo, 42f);
        luz.intensity = Mathf.Lerp(intensidadObjetivo * 0.3f, intensidadObjetivo, ruido);
    }

    void AplicarPulso()
    {
        // Pulso sinusoidal suave (para tristeza/melancolía)
        luz.intensity = intensidadObjetivo * (0.6f + 0.4f * Mathf.Sin(Time.time * 0.8f));
    }
}
