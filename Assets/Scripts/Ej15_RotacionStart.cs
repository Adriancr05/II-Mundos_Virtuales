using UnityEngine;

public class Ej15_RotacionStart : MonoBehaviour
{
    public Vector3 rotacion = new Vector3(0, 45, 30);
    string texto;

    void Start()
    {
        Debug.Log(MatrixUtil.Fmt(transform.localToWorldMatrix, "M ANTES de rotar"));
        transform.Rotate(rotacion, Space.World);
        texto = MatrixUtil.Fmt(transform.localToWorldMatrix, $"M DESPUÉS de rotar {rotacion}");
        Debug.Log(texto);
    }

    void OnGUI() => GUI.Label(new Rect(10, 10, 600, 200), texto);
}
