using UnityEngine;

public sealed class VigiaCampanaChaski : MonoBehaviour
{
    public NivelCampanaChaski nivel;
    public Transform wayra;
    public Vector3 origen;
    public float recorrido = 5;
    public Transform brazoArma;
    public bool Derrotado => golpes >= 2;
    float alarma, distraccion, ataque, proximoGolpe, paso, caida;
    bool persiguiendo;
    int golpes;
    Vector3 destino;
    Quaternion giroOrigen, giroMuerte, giroCaida;
    Transform musloIzquierdo, musloDerecho, rodillaIzquierda, rodillaDerecha;
    Quaternion baseMusloIzquierdo, baseMusloDerecho, baseRodillaIzquierda, baseRodillaDerecha, baseBrazo;

    void Start()
    {
        origen = transform.position; destino = origen; giroOrigen = transform.rotation;
        foreach (var hueso in GetComponentsInChildren<Transform>())
        {
            if (hueso.name == "thigh.L") musloIzquierdo = hueso;
            else if (hueso.name == "thigh.R") musloDerecho = hueso;
            else if (hueso.name == "shin.L") rodillaIzquierda = hueso;
            else if (hueso.name == "shin.R") rodillaDerecha = hueso;
        }
        if (musloIzquierdo != null) baseMusloIzquierdo = musloIzquierdo.localRotation;
        if (musloDerecho != null) baseMusloDerecho = musloDerecho.localRotation;
        if (rodillaIzquierda != null) baseRodillaIzquierda = rodillaIzquierda.localRotation;
        if (rodillaDerecha != null) baseRodillaDerecha = rodillaDerecha.localRotation;
        if (brazoArma != null) baseBrazo = brazoArma.localRotation;
    }
    public void Distraer(Vector3 punto) { destino = punto; distraccion = 5; alarma = 0; }
    public void UnirsePersecucion() { if (!Derrotado) { persiguiendo = true; alarma = 1; distraccion = 0; } }
    public void RecibirPiedra()
    {
        if (Derrotado) return;
        golpes++;
        UnirsePersecucion();
        nivel.AlertarGrupo(this);
        if (Derrotado)
        {
            ataque = 0; caida = 0;
            giroMuerte = transform.rotation;
            giroCaida = giroMuerte * Quaternion.Euler(0, 0, 78);
            var col = GetComponent<CapsuleCollider>(); if (col != null) col.enabled = false;
            nivel.AvisarVigiaDerrotado();
        }
    }
    public void Reiniciar()
    {
        golpes = 0; alarma = distraccion = ataque = caida = 0; persiguiendo = false;
        transform.position = origen; transform.rotation = giroOrigen;
        var col = GetComponent<CapsuleCollider>(); if (col != null) col.enabled = true;
        if (brazoArma != null) brazoArma.localRotation = baseBrazo;
    }
    void Update()
    {
        if (nivel == null || wayra == null) return;
        if (Derrotado)
        {
            caida = Mathf.Min(1, caida + Time.deltaTime * 2.2f);
            transform.rotation = Quaternion.Slerp(giroMuerte, giroCaida, Mathf.SmoothStep(0, 1, caida));
            return;
        }
        if (nivel.Bloqueado) return;
        float t = Time.time * .43f + origen.z;
        Vector3 patrulla = origen + new Vector3(Mathf.Sin(t) * recorrido, 0, Mathf.Cos(t * .7f) * 2);
        if (distraccion > 0) distraccion -= Time.deltaTime;
        float distancia = Vector3.Distance(transform.position, wayra.position);
        Vector3 objetivo = persiguiendo ? wayra.position : distraccion > 0 ? destino : patrulla;
        Vector3 horizontal = objetivo - transform.position; horizontal.y = 0;
        if (horizontal.magnitude > (persiguiendo ? 1.15f : .25f))
        {
            float rapidez = persiguiendo ? 3.35f : 1.5f;
            Vector3 siguiente = transform.position + horizontal.normalized * Mathf.Min(horizontal.magnitude, rapidez * Time.deltaTime);
            if (nivel.numero == 8) siguiente.x = Mathf.Clamp(siguiente.x, nivel.CentroDelSendero(siguiente.z) - 1.6f, nivel.CentroDelSendero(siguiente.z) + 1.6f);
            if (nivel.terreno != null) siguiente.y = nivel.terreno.SampleHeight(siguiente) + nivel.terreno.transform.position.y + .12f;
            transform.position = siguiente;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(horizontal), Time.deltaTime * 3);
            paso += Time.deltaTime * (persiguiendo ? 11f : 7.5f);
        }
        bool visible = distancia < 10f && Vector3.Dot(transform.forward, (wayra.position - transform.position).normalized) > .05f;
        if (visible)
        {
            Vector3 a = transform.position + Vector3.up * 1.55f, b = wayra.position + Vector3.up;
            foreach (var hit in Physics.RaycastAll(a, (b - a).normalized, (b - a).magnitude - .3f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                if (!hit.collider.transform.IsChildOf(transform) && !hit.collider.transform.IsChildOf(wayra)) { visible = false; break; }
        }
        alarma = Mathf.Clamp01(alarma + Time.deltaTime * (visible ? .7f : -.45f));
        if (visible && alarma > .45f && !persiguiendo) { persiguiendo = true; distraccion = 0; nivel.AlertarGrupo(this); }
        if (alarma > .9f) nivel.VistoPorVigia(this);
        if (distancia < 1.65f && alarma > .7f && Time.time > proximoGolpe)
        {
            ataque = .65f; proximoGolpe = Time.time + 1.5f;
        }
        if (ataque > 0)
        {
            ataque -= Time.deltaTime;
            if (ataque <= 0 && Vector3.Distance(transform.position, wayra.position) < 2f) nivel.Capturado();
        }
    }
    void LateUpdate()
    {
        if (nivel == null) return;
        if (Derrotado)
        {
            if (musloIzquierdo != null) musloIzquierdo.localRotation = baseMusloIzquierdo * Quaternion.Euler(60, 0, 0);
            if (musloDerecho != null) musloDerecho.localRotation = baseMusloDerecho * Quaternion.Euler(75, 0, 0);
            if (brazoArma != null) brazoArma.localRotation = baseBrazo * Quaternion.Euler(95, 0, 0);
            return;
        }
        if (nivel.Bloqueado) return;
        float ciclo = Mathf.Sin(paso + origen.z), rodilla = Mathf.Abs(ciclo);
        if (musloIzquierdo != null) musloIzquierdo.localRotation = baseMusloIzquierdo * Quaternion.Euler(ciclo * 18, 0, 0);
        if (musloDerecho != null) musloDerecho.localRotation = baseMusloDerecho * Quaternion.Euler(-ciclo * 18, 0, 0);
        if (rodillaIzquierda != null) rodillaIzquierda.localRotation = baseRodillaIzquierda * Quaternion.Euler(rodilla * 12, 0, 0);
        if (rodillaDerecha != null) rodillaDerecha.localRotation = baseRodillaDerecha * Quaternion.Euler((1 - rodilla) * 12, 0, 0);
        if (brazoArma != null) brazoArma.localRotation = baseBrazo * Quaternion.Euler(ataque > 0 ? -90 + 115 * (1 - ataque / .65f) : Mathf.Sin(paso) * 12, 0, 0);
    }
}
