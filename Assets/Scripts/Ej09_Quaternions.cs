using UnityEngine;

public class Ej09_Quaternions : MonoBehaviour
{
    public Transform objetivo;
    public float duracionSlerp = 3f;

    Quaternion origen, destino;
    float t;
    bool girando;

    void Start()
    {
        Quaternion q60 = Quaternion.AngleAxis(60f, Vector3.up);
        transform.rotation = q60 * transform.rotation;

        origen = transform.rotation;
        destino = Quaternion.LookRotation(objetivo.position - transform.position, Vector3.up);
    }

    void Update()
    {
        if (!girando) return;

        t = Mathf.Clamp01(t + Time.deltaTime / duracionSlerp);
        float suave = Mathf.SmoothStep(0f, 1f, t);
        transform.rotation = Quaternion.Slerp(origen, destino, suave);
    }

    void OnGUI()
    {
        string texto = !girando ? "Iniciar Slerp" : (t < 1f ? "Girando..." : "Reiniciar");
        if (GUI.Button(new Rect(10, 10, 200, 30), texto))
        {
            if (!girando) girando = true;
            else if (t >= 1f) { t = 0f; transform.rotation = origen; }
        }
        GUI.Label(new Rect(10, 45, 500, 25),
            $"Ángulo hasta el objetivo: {Quaternion.Angle(transform.rotation, destino):F1}°   t = {t:F2}");
    }
}
