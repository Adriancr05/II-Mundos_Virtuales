using UnityEngine;

public class Ej08_Proyeccion : MonoBehaviour
{
    Camera cam;
    void Start() => cam = GetComponent<Camera>();

    void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 220, 30), cam.orthographic ? "Pasar a Perspectiva" : "Pasar a Ortográfica"))
        {
            cam.orthographic = !cam.orthographic;
            if (cam.orthographic) cam.orthographicSize = 5f;
        }
    }
}
