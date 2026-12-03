using UnityEngine;

public class Ej10_13_Matrices : MonoBehaviour
{
    public Transform objeto;
    Camera cam;
    string texto = "";

    void Start() => cam = GetComponent<Camera>();

    void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 200, 30), "Volcar matrices")) Volcar();
        if (GUI.Button(new Rect(220, 10, 200, 30), cam.orthographic ? "-> Perspectiva" : "-> Ortográfica"))
            cam.orthographic = !cam.orthographic;
        GUI.Label(new Rect(10, 50, 900, 900), texto);
    }

    void Volcar()
    {
        Matrix4x4 P = cam.projectionMatrix;
        Matrix4x4 Pgpu = GL.GetGPUProjectionMatrix(cam.projectionMatrix, false);
        Matrix4x4 VPprev = cam.previousViewProjectionMatrix;

        Matrix4x4 M = objeto.localToWorldMatrix;

        Matrix4x4 V = cam.worldToCameraMatrix;
        Matrix4x4 Vtransform = cam.transform.worldToLocalMatrix;

        texto =
            $"Proyección ({(cam.orthographic ? "ORTOGRÁFICA" : "PERSPECTIVA")})\n" + MatrixUtil.Fmt(P, "P (projectionMatrix)") +
            MatrixUtil.Fmt(Pgpu, "P GPU (GL.GetGPUProjectionMatrix)") +
            MatrixUtil.Fmt(VPprev, "previousViewProjectionMatrix") +
            MatrixUtil.Fmt(M, "M (localToWorldMatrix de " + objeto.name + ")") +
            MatrixUtil.Fmt(V, "V (worldToCameraMatrix)") +
            MatrixUtil.Fmt(Vtransform, "cam.transform.worldToLocalMatrix (sin inversión de Z)");
        Debug.Log(texto);
    }
}
