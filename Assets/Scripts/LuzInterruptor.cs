using UnityEngine;

/// <summary>
/// Interruptor en la pared que enciende/apaga una o varias luces.
/// Presiona E para interactuar (detectado por PlayerController via Raycast).
/// Attach a: GameObject del interruptor. Layer "Interactivo".
/// </summary>
public class LuzInterruptor : MonoBehaviour
{
    [Header("Luces controladas")]
    public Light[] lucesControladas;    // Arrastrar las luces que controla este switch

    [Header("Estado")]
    public bool encendidoAlInicio = false;

    [Header("Animación (opcional)")]
    public Transform palancaVisual;     // El modelo 3D de la palanca
    public float anguloEncendido = 30f;
    public float anguloApagado = -30f;

    private bool encendido;

    void Start()
    {
        encendido = encendidoAlInicio;
        AplicarEstado(false);
    }

    // Implementación de IInteractivo - llamado por PlayerController
    public void Interactuar()
    {
        encendido = !encendido;
        AplicarEstado(true);
    }

    void AplicarEstado(bool animar)
    {
        foreach (Light luz in lucesControladas)
        {
            if (luz != null)
                luz.enabled = encendido;
        }

        // Animar palanca visual
        if (palancaVisual != null && animar)
        {
            float angulo = encendido ? anguloEncendido : anguloApagado;
            palancaVisual.localRotation = Quaternion.Euler(angulo, 0f, 0f);
        }
    }
}
