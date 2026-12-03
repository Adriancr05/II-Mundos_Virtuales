using UnityEngine;

public class Ej17_19_DebugMatrices : MonoBehaviour
{
    public Transform cuboRojo, cuboVerde, cuboAzul;
    public Vector3 verticeLocal = new Vector3(0.5f, 0.5f, 0.5f);

    Camera cam;
    Vector2 scroll;
    string texto = "";
    static Texture2D fondo;

    void Start()
    {
        cam = GetComponent<Camera>();
        Volcar("Estado inicial");
    }

    string Pipeline(Transform cubo)
    {
        Matrix4x4 M = cubo.localToWorldMatrix;
        Matrix4x4 V = cam.worldToCameraMatrix;
        Matrix4x4 P = cam.projectionMatrix;

        Vector4 local = new Vector4(verticeLocal.x, verticeLocal.y, verticeLocal.z, 1f);
        Vector4 world = M * local;
        Vector4 view  = V * world;
        Vector4 clip  = P * view;
        Vector3 ndc   = new Vector3(clip.x, clip.y, clip.z) / clip.w;
        Vector3 screen = new Vector3(
            (ndc.x + 1f) * 0.5f * cam.pixelWidth,
            (ndc.y + 1f) * 0.5f * cam.pixelHeight,
            (ndc.z + 1f) * 0.5f
        );
        Vector3 unityScreen = cam.WorldToScreenPoint(world);

        return $"=== {cubo.name} ===\n" + MatrixUtil.Fmt(M, "M") +
               $"Local : {MatrixUtil.Fmt(local)}\n" +
               $"World : {MatrixUtil.Fmt(world)}\n" +
               $"View  : {MatrixUtil.Fmt(view)}\n" +
               $"Clip  : {MatrixUtil.Fmt(clip)}\n" +
               $"NDC   : {MatrixUtil.Fmt(ndc)}\n" +
               $"Screen: {MatrixUtil.Fmt(screen)}   (WorldToScreenPoint: {MatrixUtil.Fmt(unityScreen)})\n\n";
    }

    void Volcar(string motivo)
    {
        texto = $"##### {motivo} #####  (pantalla {cam.pixelWidth}x{cam.pixelHeight})\n" +
                MatrixUtil.Fmt(cam.worldToCameraMatrix, "V (worldToCameraMatrix)") +
                MatrixUtil.Fmt(cam.projectionMatrix, $"P ({(cam.orthographic ? "ortográfica" : "perspectiva")})") + "\n" +
                Pipeline(cuboRojo) + Pipeline(cuboVerde) + Pipeline(cuboAzul);
        Debug.Log(texto);
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 230, 260));
        if (GUILayout.Button("Mover cubo rojo +1 X")) { cuboRojo.Translate(1, 0, 0, Space.World); Volcar("Cubo rojo movido +1 X"); }
        if (GUILayout.Button("Rotar cubo rojo 30º Y"))  { cuboRojo.Rotate(0, 30, 0, Space.World); Volcar("Cubo rojo rotado 30º Y"); }
        if (GUILayout.Button("Rotar cámara 15º Y")) { transform.Rotate(0, 15, 0, Space.World);  Volcar("Cámara rotada 15º Y"); }
        if (GUILayout.Button(cam.orthographic ? "Proyección -> Perspectiva" : "Proyección -> Ortográfica"))
        {
            cam.orthographic = !cam.orthographic;
            Volcar("Proyección cambiada a " + (cam.orthographic ? "ortográfica" : "perspectiva"));
        }
        if (GUILayout.Button("Volcar de nuevo"))        Volcar("Volcado manual");
        GUILayout.EndArea();

        // Fondo oscuro semitransparente detrás del texto para que se lea sobre el cielo o los objetos
        if (fondo == null)
        {
            fondo = new Texture2D(1, 1);
            fondo.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.75f));
            fondo.Apply();
        }
        Vector2 tam = GUI.skin.label.CalcSize(new GUIContent(texto));
        GUI.DrawTexture(new Rect(245, 5, Mathf.Min(tam.x + 20, Screen.width - 250), Mathf.Min(tam.y + 20, Screen.height - 10)), fondo);

        GUILayout.BeginArea(new Rect(250, 10, Screen.width - 260, Screen.height - 20));
        scroll = GUILayout.BeginScrollView(scroll);
        GUILayout.Label(texto);
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }
}
