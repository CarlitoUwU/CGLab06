using UnityEngine;
using System.Collections;

public class AntorchaParpadeante : MonoBehaviour
{
    public Light luz;

    Coroutine rutina;

    public void IniciarParpadeo()
    {
        if (rutina == null)
            rutina = StartCoroutine(Parpadear());
    }

    public void DetenerParpadeo()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        luz.enabled = true;
    }

    IEnumerator Parpadear()
    {
        while (true)
        {
            luz.enabled = !luz.enabled;

            yield return new WaitForSeconds(
                Random.Range(0.05f, 0.3f)
            );
        }
    }
}