using UnityEngine;

/// <summary>
/// Linterna que el jugador lleva. Se activa/desactiva con F o clic derecho.
/// Attach a: GameObject "Linterna" hijo de la cámara.
/// Requiere: Light component en el mismo GameObject.
/// </summary>
[RequireComponent(typeof(Light))]
public class LinternaController : MonoBehaviour
{
    [Header("Configuración Linterna")]
    public KeyCode teclaLinterna = KeyCode.F;
    public float intensidadNormal = 2f;
    public float intensidadMiedo = 0.8f;   // Más tenue en habitación de miedo
    public float anguloSpot = 45f;
    public float alcance = 15f;

    [Header("Parpadeo (Terror)")]
    public bool parpadeoActivo = false;     // Activar en zona de miedo
    public float velocidadParpadeo = 0.1f;
    public float intensidadMinParpadeo = 0.3f;

    private Light luz;
    private bool encendida = false;
    private float timerParpadeo = 0f;

    void Start()
    {
        luz = GetComponent<Light>();
        luz.type = LightType.Spot;
        luz.spotAngle = anguloSpot;
        luz.range = alcance;
        luz.color = new Color(1f, 0.95f, 0.8f); // Luz cálida ligeramente amarilla
        luz.intensity = 0f;
        luz.enabled = false;
    }

    void Update()
    {
        // Toggle linterna
        if (Input.GetKeyDown(teclaLinterna) || Input.GetMouseButtonDown(1))
        {
            encendida = !encendida;
            luz.enabled = encendida;

            if (encendida)
                luz.intensity = intensidadNormal;
        }

        // Parpadeo en zona de terror
        if (encendida && parpadeoActivo)
            AplicarParpadeo();
    }

    void AplicarParpadeo()
    {
        timerParpadeo -= Time.deltaTime;
        if (timerParpadeo <= 0f)
        {
            // Intensidad aleatoria para simular parpadeo
            luz.intensity = Random.Range(intensidadMinParpadeo, intensidadNormal);
            timerParpadeo = Random.Range(velocidadParpadeo * 0.5f, velocidadParpadeo * 2f);
        }
    }

    // Llamado por el TriggerZona cuando entra en habitación de miedo
    public void EntrarZonaMiedo()
    {
        parpadeoActivo = true;
        intensidadNormal = intensidadMiedo;
        luz.color = new Color(0.8f, 0.9f, 1f); // Luz azulada fría
    }

    public void SalirZonaMiedo()
    {
        parpadeoActivo = false;
        intensidadNormal = 2f;
        luz.color = new Color(1f, 0.95f, 0.8f);
        if (encendida) luz.intensity = intensidadNormal;
    }
}
