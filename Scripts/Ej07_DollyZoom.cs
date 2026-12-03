using UnityEngine;

public class Ej07_DollyZoom : MonoBehaviour
{
    public Transform objetivo;
    public float fovInicial = 60f;
    public float fovFinal = 10f;
    public float duracion = 4f;

    Camera cam;
    float alturaVisible;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.fieldOfView = fovInicial;
        float d = Vector3.Distance(transform.position, objetivo.position);
        alturaVisible = 2f * d * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
    }

    void Update()
    {
        float t = Mathf.PingPong(Time.time / duracion, 1f);
        cam.fieldOfView = Mathf.Lerp(fovInicial, fovFinal, t);

        float d = alturaVisible / (2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad));
        Vector3 dir = (transform.position - objetivo.position).normalized;
        transform.position = objetivo.position + dir * d;
        transform.LookAt(objetivo);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 400, 25), $"FOV = {cam.fieldOfView:F1}º   distancia = {Vector3.Distance(transform.position, objetivo.position):F2}");
    }
}
