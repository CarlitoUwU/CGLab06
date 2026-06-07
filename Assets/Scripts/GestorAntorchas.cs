using UnityEngine;

public class GestorAntorchas : MonoBehaviour
{
    public AntorchaParpadeante[] antorchas;

    public void ActivarParpadeo()
    {
        foreach (var antorcha in antorchas)
        {
            antorcha.IniciarParpadeo();
        }
    }

    public void DetenerParpadeo()
    {
        foreach (var antorcha in antorchas)
        {
            antorcha.DetenerParpadeo();
        }
    }
}