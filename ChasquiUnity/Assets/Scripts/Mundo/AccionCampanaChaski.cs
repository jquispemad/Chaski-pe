using System.Collections;
using UnityEngine;

public sealed class AccionCampanaChaski : MonoBehaviour
{
    public string titulo;
    [TextArea] public string relato;
    public bool pututu;
    public bool prueba;
    public bool abrigo;
    public int orden;
    public Transform objetoMovil;
    public Vector3 desplazamiento;
    public void ActivarVisual() { if (objetoMovil != null) StartCoroutine(Mover()); }
    public void AbrirInmediato() { if (objetoMovil != null) objetoMovil.position += desplazamiento; }
    IEnumerator Mover()
    {
        Vector3 desde = objetoMovil.position, hasta = desde + desplazamiento;
        for (float t = 0; t < 1; t += Time.deltaTime / 1.4f)
        {
            objetoMovil.position = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        objetoMovil.position = hasta;
    }
}
