using UnityEngine;

public class Ej05_06_NearClip : MonoBehaviour
{
    public enum Modo { Ej5_RecortadaParcialmente, Ej6_FueraDeVista }
    public Modo modo = Modo.Ej5_RecortadaParcialmente;
    public float distanciaEsfera = 3f;

    Camera cam;
    Transform esfera;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

        esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
        esfera.name = "Esfera_r1";
        esfera.position = new Vector3(0, 0, distanciaEsfera);
        esfera.localScale = Vector3.one * 2f;

        Material m = esfera.GetComponent<Renderer>().material;
        m.SetFloat("_Cull", 0f);   // 0 = Cull Off
        m.color = new Color(1f, 0.55f, 0.1f);
    }

    void Update()
    {
        float zCercana = distanciaEsfera - 1f;
        float zLejana  = distanciaEsfera + 1f;

        if (modo == Modo.Ej5_RecortadaParcialmente)
            cam.nearClipPlane = distanciaEsfera - 0.5f;
        else
            cam.nearClipPlane = zLejana + 1f;

        cam.farClipPlane = 100f;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 600, 25),
            $"Modo: {modo} | near = {cam.nearClipPlane} | far = {cam.farClipPlane} | esfera en z∈[{distanciaEsfera-1}, {distanciaEsfera+1}]");
    }
}
