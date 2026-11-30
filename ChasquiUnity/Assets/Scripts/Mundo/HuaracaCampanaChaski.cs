using UnityEngine;

// Movimiento breve de brazo y huaraca, seguido por una piedra con trayectoria visible.
public sealed class HuaracaCampanaChaski : MonoBehaviour
{
    Transform brazo, codo, mano, visual;
    GameObject fibra, piedra;
    LineRenderer cuerdas;
    float inicio, vuelo;
    bool piedraCreada;
    Vector3 origen, destino;
    public void Preparar(Transform modelo)
    {
        visual = modelo;
        foreach (var t in modelo.GetComponentsInChildren<Transform>())
        {
            if (t.name == "upper_arm.R") brazo = t;
            else if (t.name == "forearm.R") codo = t;
            else if (t.name == "hand.R") mano = t;
        }
        if (mano == null) return;
        fibra = new GameObject("Huaraca de fibra trenzada"); fibra.transform.SetParent(mano, false);
        cuerdas = fibra.AddComponent<LineRenderer>(); cuerdas.useWorldSpace = false; cuerdas.positionCount = 3;
        cuerdas.widthMultiplier = .018f; cuerdas.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        cuerdas.startColor = cuerdas.endColor = new Color(.48f, .3f, .13f);
        fibra.SetActive(false);
    }
    public void Lanzar(Vector3 punto)
    {
        inicio = Mathf.Max(Time.time, .0001f); destino = punto; vuelo = -1; piedraCreada = false;
        if (fibra != null) fibra.SetActive(true);
    }
    void LateUpdate()
    {
        if (inicio <= 0 || visual == null) return;
        float fase = (Time.time - inicio) / .8f;
        if (fase <= 1 && brazo != null)
        {
            float carga = Mathf.SmoothStep(0, 1, Mathf.Clamp01(fase / .35f));
            float golpe = Mathf.SmoothStep(0, 1, Mathf.Clamp01((fase - .35f) / .23f));
            float regreso = 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((fase - .58f) / .42f));
            brazo.localRotation *= Quaternion.Euler(Mathf.Lerp(-42, 68, golpe) * carga * regreso, -16 * carga * regreso, -22 * carga * regreso);
            if (codo != null) codo.localRotation *= Quaternion.Euler(-31 * carga * regreso, 0, 0);
            if (fibra != null)
            {
                fibra.SetActive(fase < .58f);
                float a = fase * Mathf.PI * 5;
                Vector3 bolsa = new Vector3(Mathf.Sin(a) * .32f, -.34f + Mathf.Cos(a) * .13f, .1f);
                cuerdas.SetPosition(0, Vector3.zero); cuerdas.SetPosition(1, bolsa); cuerdas.SetPosition(2, new Vector3(.05f, 0, 0));
            }
        }
        if (!piedraCreada && fase >= .55f && fase < 1.1f)
        {
            piedraCreada = true;
            piedra = GameObject.CreatePrimitive(PrimitiveType.Sphere); piedra.name = "Piedra lanzada con huaraca";
            Destroy(piedra.GetComponent<Collider>()); piedra.transform.localScale = Vector3.one * .15f;
            origen = mano != null ? mano.position : visual.position + Vector3.up * 1.3f;
            vuelo = Time.time;
        }
        if (piedra != null)
        {
            float t = Mathf.Clamp01((Time.time - vuelo) / .42f);
            piedra.transform.position = Vector3.Lerp(origen, destino, t) + Vector3.up * (1.5f * Mathf.Sin(t * Mathf.PI));
            if (t >= 1) { Destroy(piedra); piedra = null; inicio = 0; }
        }
        if (fase > 1.1f && fibra != null) fibra.SetActive(false);
    }
    void OnDestroy() { if (cuerdas != null && cuerdas.sharedMaterial != null) Destroy(cuerdas.sharedMaterial); }
}
