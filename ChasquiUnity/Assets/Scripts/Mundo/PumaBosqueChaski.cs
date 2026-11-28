using UnityEngine;

// El puma se anima por articulaciones; el salto y la huida respetan el suelo real.
public sealed class PumaBosqueChaski : MonoBehaviour
{
    public Transform cuerpo, cabeza, cola, pataDelanteraIzquierda, pataDelanteraDerecha, pataTraseraIzquierda, pataTraseraDerecha;
    public Transform wayra;
    public Terrain terreno;
    public NivelSeisChaski nivel;
    public float radioAlerta = 19f;
    public float velocidad = 4.8f;

    Vector3 origen, destinoHuida;
    Quaternion giroCuerpoOriginal;
    float fase, ataque, huida, alerta, proximoRugido;
    bool acechando;
    public bool Ahuyentado => huida > 0f;
    public bool Atacando => ataque > 0f;

    void Start()
    {
        origen = transform.position;
        if (cuerpo != null) giroCuerpoOriginal = cuerpo.localRotation;
        destinoHuida = origen + new Vector3(9, 0, 28);
    }

    public void Reiniciar()
    {
        transform.position = origen;
        ataque = huida = alerta = fase = 0;
        acechando = false;
        if (cuerpo != null) cuerpo.localRotation = giroCuerpoOriginal;
    }

    public void Ahuyentar()
    {
        if (huida > 0) return;
        ataque = 0;
        if (cuerpo != null) cuerpo.localRotation = giroCuerpoOriginal;
        huida = 5f;
        acechando = false;
        if (nivel != null) nivel.PumaAhuyentado();
    }

    void Update()
    {
        if (wayra == null || terreno == null || nivel == null || nivel.Bloqueado) return;
        float dt = Time.deltaTime;
        Vector3 hacia = wayra.position - transform.position;
        hacia.y = 0;
        float distancia = hacia.magnitude;
        bool oculto = nivel.OcultoPorRoca(transform.position, wayra.position);

        if (huida > 0)
        {
            huida -= dt;
            Mover(destinoHuida, 7.4f, dt);
            Animar(1.3f, dt);
            if (huida <= 0) gameObject.SetActive(false);
            return;
        }
        if (ataque > 0)
        {
            ataque += dt;
            AnimarSalto(ataque);
            if (ataque >= 1.15f) { ataque = 0; nivel.AtaqueDelPuma(); }
            return;
        }

        if (distancia < radioAlerta && !oculto) { alerta = Mathf.Min(1, alerta + dt * .8f); acechando = true; }
        else alerta = Mathf.Max(0, alerta - dt * .45f);

        if (acechando && alerta > .25f && distancia < 2.05f)
        {
            ataque = .001f;
            nivel.AvisarPuma("¡El puma se abalanza! Lanza una piedra con F o busca cobertura.");
            return;
        }
        if (acechando && alerta > .25f && !oculto && distancia > 2.05f)
        {
            Mover(wayra.position, velocidad * Mathf.Lerp(.55f, 1, alerta), dt);
            Animar(alerta, dt);
            if (Time.time > proximoRugido) { proximoRugido = Time.time + 6; nivel.Rugir(); nivel.AvisarPuma("Un puma te ha visto. F · lanzar piedra con la huaraca; las rocas sirven de abrigo."); }
        }
        else
        {
            var paseo = origen + new Vector3(Mathf.Sin(Time.time * .31f) * 2.5f, 0, Mathf.Sin(Time.time * .23f) * 3f);
            if (Vector3.Distance(transform.position, paseo) > .8f) Mover(paseo, 1.2f, dt);
            Animar(.25f, dt);
        }
    }

    void Mover(Vector3 destino, float rapidez, float dt)
    {
        Vector3 plano = destino - transform.position;
        plano.y = 0;
        if (plano.sqrMagnitude < .02f) return;
        Vector3 siguiente = transform.position + plano.normalized * Mathf.Min(rapidez * dt, plano.magnitude);
        siguiente.y = terreno.SampleHeight(siguiente) + terreno.transform.position.y + .42f;
        transform.position = siguiente;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(plano), 1 - Mathf.Exp(-8 * dt));
    }

    void Animar(float intensidad, float dt)
    {
        fase += dt * Mathf.Lerp(3, 12, intensidad);
        float paso = Mathf.Sin(fase) * 30 * intensidad;
        if (pataDelanteraIzquierda != null) pataDelanteraIzquierda.localRotation = Quaternion.Euler(paso, 0, 0);
        if (pataTraseraDerecha != null) pataTraseraDerecha.localRotation = Quaternion.Euler(paso, 0, 0);
        if (pataDelanteraDerecha != null) pataDelanteraDerecha.localRotation = Quaternion.Euler(-paso, 0, 0);
        if (pataTraseraIzquierda != null) pataTraseraIzquierda.localRotation = Quaternion.Euler(-paso, 0, 0);
        if (cuerpo != null) cuerpo.localPosition = new Vector3(0, .12f + Mathf.Abs(Mathf.Sin(fase)) * .045f * intensidad, 0);
        if (cabeza != null) cabeza.localRotation = Quaternion.Euler(Mathf.Sin(fase * .5f) * 3, Mathf.Sin(Time.time * 1.4f) * 7, 0);
        if (cola != null) cola.localRotation = Quaternion.Euler(12 + Mathf.Sin(Time.time * 3) * 18, Mathf.Sin(Time.time * 2) * 20, 0);
    }

    void AnimarSalto(float t)
    {
        float progreso = Mathf.Clamp01(t / 1.15f);
        Vector3 p = transform.position;
        Vector3 blanco = wayra.position;
        blanco.y = 0;
        Vector3 rumbo = blanco - new Vector3(p.x, 0, p.z);
        if (rumbo.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rumbo), .2f);
        p += transform.forward * (Time.deltaTime * 2.8f);
        p.y = terreno.SampleHeight(p) + terreno.transform.position.y + .42f + Mathf.Sin(progreso * Mathf.PI) * 1.05f;
        transform.position = p;
        if (cuerpo != null) cuerpo.localRotation = giroCuerpoOriginal * Quaternion.Euler(-28 * Mathf.Sin(progreso * Mathf.PI), 0, 0);
        if (pataDelanteraIzquierda != null) pataDelanteraIzquierda.localRotation = Quaternion.Euler(-70, 0, 0);
        if (pataDelanteraDerecha != null) pataDelanteraDerecha.localRotation = Quaternion.Euler(-70, 0, 0);
    }
}
