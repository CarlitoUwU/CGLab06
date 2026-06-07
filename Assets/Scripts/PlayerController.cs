using UnityEngine;

/// <summary>
/// Controlador de personaje en primera persona.
/// Requiere: CharacterController en el mismo GameObject.
/// Attach a: GameObject "Player" (con CharacterController)
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 4f;
    public float velocidadCorrer = 7f;
    public float gravedad = -9.81f;

    [Header("Cámara (arrastrar la cámara aquí)")]
    public Transform camaraPivot;   // El GameObject hijo "CameraPivot"
    public float sensibilidadRaton = 2f;
    public float limiteVertical = 80f;

    [Header("Raycast - Interacción")]
    public float distanciaInteraccion = 3f;
    public LayerMask capaInteractivos;  // Asignar layer "Interactivo" en Inspector

    // Privados
    private CharacterController cc;
    private Vector3 velocidadVertical;
    private float rotacionX = 0f;
    private bool bloqueado = false;  // Para bloquear movimiento en menús

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (bloqueado) return;

        MoverPersonaje();
        RotarCamara();
        DetectarInteraccion();
    }

    void MoverPersonaje()
    {
        bool enSuelo = cc.isGrounded;
        if (enSuelo && velocidadVertical.y < 0)
            velocidadVertical.y = -2f;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        bool corriendo = Input.GetKey(KeyCode.LeftShift);

        Vector3 movimiento = transform.right * h + transform.forward * v;
        float vel = corriendo ? velocidadCorrer : velocidad;
        cc.Move(movimiento * vel * Time.deltaTime);

        // Gravedad
        velocidadVertical.y += gravedad * Time.deltaTime;
        cc.Move(velocidadVertical * Time.deltaTime);
    }

    void RotarCamara()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadRaton;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadRaton;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -limiteVertical, limiteVertical);

        camaraPivot.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void DetectarInteraccion()
    {
        Ray rayo = new Ray(camaraPivot.position, camaraPivot.forward);
        RaycastHit golpe;

        if (Physics.Raycast(rayo, out golpe, distanciaInteraccion, capaInteractivos))
        {
            // Mostrar crosshair o UI "Presiona E"
            UIManager.Instancia?.MostrarPista("Presiona E para interactuar");

            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("E presionada");
                Debug.Log("Interacción detectada con: " + golpe.collider.name);
                IInteractivo interactivo = golpe.collider.GetComponent<IInteractivo>();
                Debug.Log("Interactivo encontrado: " + (interactivo != null));
                interactivo?.Interactuar();
            }
        }
        else
        {
            UIManager.Instancia?.OcultarPista();
        }

        // Debug visual en Scene view
        Debug.DrawRay(rayo.origin, rayo.direction * distanciaInteraccion, Color.yellow);
    }

    public void SetBloqueado(bool estado) => bloqueado = estado;
}
