using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

/// <summary>
/// Gestión de UI: fade a negro, texto de interacción, crosshair.
/// Attach a: GameObject "UIManager" en la escena.
/// Requiere en Canvas: 
///   - Image "PanelFade" (negro, full screen)
///   - TextMeshProUGUI "TextoPista"
///   - Image "Crosshair" (pequeño punto o cruz centrado)
/// </summary>
public class UIManager : MonoBehaviour
{
    // Singleton simple
    public static UIManager Instancia;

    [Header("Componentes UI (arrastrar desde Canvas)")]
    public Image panelFade;
    public TextMeshProUGUI textoPista;
    public Image crosshair;

    void Awake()
    {
        if (Instancia == null)
            Instancia = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Estado inicial
        if (panelFade != null)
            panelFade.color = new Color(0, 0, 0, 0);

        if (textoPista != null)
            textoPista.gameObject.SetActive(false);
    }

    public void IniciarFade(float duracion, bool fadeIn)
    {
        StartCoroutine(CoroutineFade(duracion, fadeIn));
    }

    IEnumerator CoroutineFade(float duracion, bool fadeIn)
    {
        if (panelFade == null) yield break;

        float desde = fadeIn ? 0f : 1f;
        float hasta = fadeIn ? 1f : 0f;
        float t = 0f;

        panelFade.gameObject.SetActive(true);

        while (t < duracion)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(desde, hasta, t / duracion);
            panelFade.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        panelFade.color = new Color(0, 0, 0, hasta);
        if (!fadeIn) panelFade.gameObject.SetActive(false);
    }

    public void MostrarPista(string texto)
    {
        Debug.Log("Mostrar pista: " + texto);
        if (textoPista == null) return;
        textoPista.gameObject.SetActive(true);
        textoPista.text = texto;
    }

    public void OcultarPista()
    {
        if (textoPista == null) return;
        textoPista.gameObject.SetActive(false);
    }
}
