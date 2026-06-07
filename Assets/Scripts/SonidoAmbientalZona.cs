using UnityEngine;
using System.Collections;

/// <summary>
/// Maneja el sonido ambiental de cada habitación con fade in/out.
/// Attach a: GameObject de la habitación con AudioSource.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SonidoAmbientalZona : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip sonidoAmbiental;
    public float volumenMaximo = 0.6f;
    public float tiempoFade = 2f;

    [Header("Sonidos de susto (solo miedo)")]
    public AudioClip[] sonidosSusto;    // Array de jumpscare sounds
    public float intervaloMinSusto = 15f;
    public float intervaloMaxSusto = 45f;
    public bool activarSustos = false;

    private AudioSource audioSource;
    private bool jugadorDentro = false;
    private Coroutine fadeActual;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = sonidoAmbiental;
        audioSource.loop = true;
        audioSource.volume = 0f;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D (global)

        if (activarSustos && sonidosSusto.Length > 0)
            StartCoroutine(CoroutineSustos());
    }

    // Llamado desde TriggerZona via UnityEvent
    public void Entrar()
    {
        jugadorDentro = true;
        if (fadeActual != null) StopCoroutine(fadeActual);
        audioSource.Play();
        fadeActual = StartCoroutine(FadeVolumen(audioSource.volume, volumenMaximo, tiempoFade));
    }

    public void Salir()
    {
        jugadorDentro = false;
        if (fadeActual != null) StopCoroutine(fadeActual);
        fadeActual = StartCoroutine(FadeYDetener());
    }

    IEnumerator FadeVolumen(float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        audioSource.volume = hasta;
    }

    IEnumerator FadeYDetener()
    {
        yield return FadeVolumen(audioSource.volume, 0f, tiempoFade);
        audioSource.Stop();
    }

    IEnumerator CoroutineSustos()
    {
        while (true)
        {
            float espera = Random.Range(intervaloMinSusto, intervaloMaxSusto);
            yield return new WaitForSeconds(espera);

            if (jugadorDentro && sonidosSusto.Length > 0)
            {
                // Reproducir sonido de susto aleatorio con AudioSource temporal
                AudioClip clip = sonidosSusto[Random.Range(0, sonidosSusto.Length)];
                AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 0.8f);
            }
        }
    }
}
