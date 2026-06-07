using UnityEngine;

/// <summary>
/// Vela o antorcha interactiva. Al presionar E, enciende/apaga la llama.
/// Attach a: GameObject de la vela.
/// Requiere: Light hijo + ParticleSystem hijo (llama).
/// Asignar Layer "Interactivo" a este GameObject.
/// </summary>
public class VelaInteractiva : MonoBehaviour, IInteractivo
{
    [Header("Componentes (arrastrar desde hijos)")]
    public Light luzVela;               // Light hijo de la vela
    public ParticleSystem llama;        // ParticleSystem con llama

    [Header("Configuración Luz")]
    public float intensidadMax = 1.5f;
    public float intensidadMin = 0.8f;
    public float velocidadParpadeo = 2f;
    public Color colorLlama = new Color(1f, 0.6f, 0.1f);   // Naranja cálido

    [Header("Estado")]
    public bool encendidaAlInicio = false;

    private bool encendida;
    private float tiempoParpadeo;

    void Start()
    {
        encendida = encendidaAlInicio;
        AplicarEstado();
    }

    void Update()
    {
        if (!encendida) return;

        // Parpadeo suave de vela (Mathf.PerlinNoise para movimiento orgánico)
        tiempoParpadeo += Time.deltaTime * velocidadParpadeo;
        float ruido = Mathf.PerlinNoise(tiempoParpadeo, 0f);
        luzVela.intensity = Mathf.Lerp(intensidadMin, intensidadMax, ruido);
    }

    // Implementación de IInteractivo
    public void Interactuar()
    {
        Debug.Log("Estado antorcha: " + encendida);
        encendida = !encendida;
        AplicarEstado();
    }

    void AplicarEstado()
    {
        // Luz
        if (luzVela != null)
        {
            luzVela.enabled = encendida;
            luzVela.color = colorLlama;
            luzVela.range = 3f;
            luzVela.intensity = intensidadMax;
        }

        // Partículas de llama
        if (llama != null)
        {
            if (encendida)
                llama.Play();
            else
                llama.Stop();
        }
    }
}
