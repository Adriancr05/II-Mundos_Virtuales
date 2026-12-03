using UnityEngine;

public class Ej14_MVP : MonoBehaviour
{
    public Transform objeto;
    public Camera cam;

    void Start()
    {
        if (cam == null) cam = Camera.main;

        Matrix4x4 M = objeto.localToWorldMatrix;
        Matrix4x4 V = cam.worldToCameraMatrix;
        Matrix4x4 P = cam.projectionMatrix;

        Matrix4x4 MVP = P * V * M;

        Debug.Log(MatrixUtil.Fmt(M, "M") + MatrixUtil.Fmt(V, "V") + MatrixUtil.Fmt(P, "P") + MatrixUtil.Fmt(MVP, "MVP = P·V·M"));

        Vector4 clip = MVP * new Vector4(0.5f, 0.5f, 0.5f, 1f);
        Vector3 ndc = new Vector3(clip.x, clip.y, clip.z) / clip.w;
        Debug.Log($"clip = {MatrixUtil.Fmt(clip)}  ndc = {MatrixUtil.Fmt(ndc)}");
    }
}
