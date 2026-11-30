using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(40)]
public sealed class NivelCampanaChaski : MonoBehaviour
{
    public int numero;
    public string titulo, objetivo, siguienteEscena;
    public ChasquiMovimiento jugador;
    public Camera vista;
    public Terrain terreno;
    public Transform inicio, llegada;
    public Transform[] controles;
    public AccionCampanaChaski[] acciones;
    public RecursoValleVientos[] recursos;
    public VigiaCampanaChaski[] vigias;
    public AudioClip pututu;
    public float marY;

    readonly int[] raciones = new int[4];
    static readonly string[] nombres = { "Coca", "Cancha", "Ch’arki", "Agua" };
    static readonly int[] recupera = { 10, 20, 45, 30 };
    const float Radio = 3.1f;
    string Prefijo => "Chaski.Nivel" + numero.ToString("00") + ".";
    public bool Bloqueado => pausa || inventario || muerto || terminado || dialogo || consumo >= 0;
    Camera mapa;
    RenderTexture texturaMapa;
    CamaraChasqui camara;
    CharacterController cuerpo;
    ConsumoChaski gesto;
    AudioPrimeraMision audioNivel;
    HuaracaCampanaChaski huaraca;
    Texture2D manta;
    Font fuente;
    GUIStyle letra, cabecera, boton;
    Vector3 seguro, posicionAntes;
    Quaternion giroAntes;
    int control, paso, consumo = -1, seleccion;
    float resistencia, coca, frio, relojConsumo, quieto, teclaE, avisoHasta, alertaHasta, ultimoTiro;
    float vida = 100, ultimoDano, tiempoCaida;
    bool pausa, inventario, muerto, terminado, dialogo, ratonAntes;
    string aviso = "", textoDialogo = "";

    void Start()
    {
        Time.timeScale = 1;
        ProgresoChaski.Registrar(numero);
        camara = vista.GetComponent<CamaraChasqui>();
        cuerpo = jugador.GetComponent<CharacterController>();
        gesto = jugador.GetComponent<ConsumoChaski>();
        if (gesto == null) gesto = jugador.gameObject.AddComponent<ConsumoChaski>();
        huaraca = jugador.gameObject.AddComponent<HuaracaCampanaChaski>(); huaraca.Preparar(jugador.visual);
        audioNivel = GetComponent<AudioPrimeraMision>();
        fuente = FuenteCastellanaChaski.Obtener();
        manta = InterfazIncaChasqui.CrearTejido();
        control = Mathf.Clamp(PlayerPrefs.GetInt(Prefijo + "Control", 0), 0, controles.Length);
        paso = Mathf.Clamp(PlayerPrefs.GetInt(Prefijo + "Paso", 0), 0, acciones.Length);
        for (int i = 0; i < paso; i++) if (acciones[i] != null) acciones[i].AbrirInmediato();
        resistencia = Mathf.Clamp(PlayerPrefs.GetFloat(Prefijo + "Resistencia", PlayerPrefs.GetFloat("Chaski.Campana.Resistencia", 100)), 0, 100);
        vida = Mathf.Clamp(PlayerPrefs.GetFloat(Prefijo + "Vida", 100), 1, 100);
        coca = PlayerPrefs.GetFloat(Prefijo + "Coca", PlayerPrefs.GetFloat("Chaski.Campana.Coca", 0));
        for (int i = 0; i < 4; i++) raciones[i] = PlayerPrefs.GetInt(Prefijo + "Racion" + i, PlayerPrefs.GetInt("Chaski.Campana.Racion" + i, 0));
        foreach (var r in recursos) if (r != null && PlayerPrefs.GetInt(Prefijo + "Recogido." + r.identificador, 0) == 1) r.gameObject.SetActive(false);
        Vector3 p = control > 0 ? controles[control - 1].position : inicio.position;
        jugador.Reubicar(p + Vector3.up * .13f);
        jugador.camara = vista.transform;
        jugador.reaparecerAutomaticamente = false;
        seguro = jugador.transform.position;
        jugador.SaltoIniciado += GastarSalto;
        foreach (var v in vigias) if (v != null) { v.nivel = this; v.wayra = jugador.transform; }
        mapa = new GameObject("Minimapa del recorrido").AddComponent<Camera>();
        mapa.orthographic = true; mapa.orthographicSize = 184; mapa.depth = -10; mapa.cullingMask = ~0;
        mapa.transform.SetPositionAndRotation(new Vector3(0, 250, (inicio.position.z + llegada.position.z) * .5f), Quaternion.Euler(90, 0, 0));
        texturaMapa = new RenderTexture(256, 256, 16); mapa.targetTexture = texturaMapa;
        Mostrar(objetivo);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (inventario) { CerrarInventario(); return; }
            if (!muerto && !terminado) Pausar(!pausa);
        }
        if (pausa || terminado || muerto) return;
        if (dialogo) { if (Input.GetKeyDown(KeyCode.E)) { dialogo = false; Bloquear(false); } return; }
        if (inventario)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow)) seleccion = (seleccion + 3) % 4;
            if (Input.GetKeyDown(KeyCode.DownArrow)) seleccion = (seleccion + 1) % 4;
            if (Input.GetKeyDown(KeyCode.E)) Consumir(seleccion);
            return;
        }
        if (consumo >= 0)
        {
            if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0) { DetenerConsumo(); return; }
            relojConsumo += Time.deltaTime;
            float duracion = consumo == 0 ? 2.2f : consumo == 1 ? 2.8f : consumo == 2 ? 3.6f : 3;
            gesto.Actualizar(relojConsumo / duracion);
            if (relojConsumo >= duracion)
            {
                int tipo = consumo; raciones[tipo]--; resistencia = Mathf.Min(100, resistencia + recupera[tipo]);
                if (tipo == 0) coca = 20;
                DetenerConsumo(); Guardar(); Mostrar(nombres[tipo] + " consumido · resistencia " + Mathf.RoundToInt(resistencia) + "/100");
            }
            return;
        }
        if (coca > 0) coca = Mathf.Max(0, coca - Time.deltaTime);
        if (jugador.EnSuelo && cuerpo.velocity.magnitude > 3.1f)
            resistencia = Mathf.Max(0, resistencia - Time.deltaTime * (coca > 0 ? 1.2f : 1.5f));
        jugador.limitarCarrera = resistencia < 1;
        Clima();
        Vector3 p = jugador.transform.position;
        float piso = terreno.SampleHeight(p) + terreno.transform.position.y;
        bool fueraDeCornisa = numero == 8 && p.z > inicio.position.z + 62 && p.z < llegada.position.z - 35 &&
            p.x > CentroRisco(p.z) + 4.8f;
        tiempoCaida = fueraDeCornisa ? tiempoCaida + Time.deltaTime : 0;
        if (fueraDeCornisa)
        {
            var eje = new Vector3(CentroRisco(p.z), 0, p.z);
            float alturaSegura = terreno.SampleHeight(eje) + terreno.transform.position.y;
            if (tiempoCaida > .2f && p.y < alturaSegura - 2.5f)
            { Morir("Wayra cayó de la cornisa. Vuelve al último punto seguro."); return; }
        }
        if (p.y < piso - 4 || p.y < terreno.transform.position.y - 10) { Morir("Wayra cayó por el risco."); return; }
        if (control < controles.Length && paso > control && p.z >= controles[control].position.z && jugador.EnSuelo)
        {
            seguro = controles[control].position + Vector3.up * .13f; control++; Guardar(); Mostrar("Punto de control · camino seguro");
        }
        if (Input.GetKeyDown(KeyCode.F) && Time.time - ultimoTiro > .75f) LanzarPiedra();
        RecursoValleVientos cerca = null;
        foreach (var r in recursos) if (r != null && r.gameObject.activeSelf && Vector3.Distance(p, r.transform.position) < Radio) { cerca = r; break; }
        AccionCampanaChaski accion = paso < acciones.Length ? acciones[paso] : null;
        bool alLado = accion != null && Vector3.Distance(p, accion.transform.position) < Radio;
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (cerca != null) Recoger(cerca);
            else if (alLado) ActivarAccion(accion);
        }
        teclaE = Input.GetKey(KeyCode.E) && jugador.EnSuelo ? teclaE + Time.deltaTime : 0;
        if (teclaE > .65f) { teclaE = 0; AbrirInventario(); }
        if (Vector2.Distance(new Vector2(p.x, p.z), new Vector2(llegada.position.x, llegada.position.z)) < 2.2f && Mathf.Abs(p.y - llegada.position.y) < 1.6f)
        {
            quieto = cuerpo.velocity.sqrMagnitude < .08f ? quieto + Time.deltaTime : 0;
            if (quieto > .75f) Completar();
        }
    }

    void Clima()
    {
        if (numero == 7)
        {
            float avance = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(inicio.position.z + 15, inicio.position.z + 95, jugador.transform.position.z));
            float salida = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(llegada.position.z - 85, llegada.position.z - 12, jugador.transform.position.z));
            RenderSettings.fogDensity = Mathf.Lerp(Mathf.Lerp(.011f, .062f, avance), .008f, salida);
        }
        if (numero == 9)
        {
            Vector3 p = jugador.transform.position;
            bool expuesto = p.z > inicio.position.z + 55 && p.z < llegada.position.z - 35;
            frio = Mathf.Clamp01(frio + Time.deltaTime * (expuesto ? .025f : -.05f));
            jugador.factorVelocidad = frio > .8f ? .78f : 1;
            if (frio > .8f) resistencia = Mathf.Max(0, resistencia - Time.deltaTime * .6f);
        }
        else if (numero == 11)
        {
            bool loma = jugador.transform.position.z > inicio.position.z + 45 && jugador.transform.position.z < inicio.position.z + 110;
            jugador.factorVelocidad = loma ? .86f : 1;
        }
    }
    void Mostrar(string s) { aviso = s; avisoHasta = Time.time + 7; }
    float CentroRisco(float z)
    {
        float comienzo = inicio.position.z;
        float curva = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(comienzo + 35, comienzo + 80, z)) *
            (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(comienzo + 235, comienzo + 285, z)));
        return inicio.position.x + 5 * Mathf.Sin((z - comienzo) * .012f) +
            2.5f * Mathf.Sin((z - comienzo) * .035f) + 2.2f * Mathf.Sin((z - comienzo) * .052f) * curva;
    }
    public void RecibirDano(float cantidad)
    {
        if (numero != 7 || Bloqueado || Time.time < ultimoDano + 1.3f) return;
        ultimoDano = Time.time; vida = Mathf.Max(0, vida - cantidad);
        Mostrar("¡Espinas! Evita la vegetación al borde del sendero. Vida " + Mathf.RoundToInt(vida) + "/100");
        if (vida <= 0) Morir("Las heridas impiden seguir. Vuelve al último punto seguro.");
    }
    void Morir(string mensaje)
    {
        if (muerto) return;
        muerto = true; posicionAntes = jugador.visual.localPosition; giroAntes = jugador.visual.localRotation;
        Bloquear(true); Mostrar(mensaje);
    }
    public void VistoPorVigia(VigiaCampanaChaski v) { if (Time.time > alertaHasta) { alertaHasta = Time.time + 3; Mostrar("¡Te han visto! Busca cobertura o sigue el camino."); } }
    public float CentroDelSendero(float z) => numero == 8 ? CentroRisco(z) : inicio.position.x;
    public void AlertarGrupo(VigiaCampanaChaski primero)
    {
        foreach (var v in vigias)
            if (v != null && v != primero && !v.Derrotado && Vector3.Distance(v.transform.position, primero.transform.position) < 9f)
                v.UnirsePersecucion();
    }
    public void AvisarVigiaDerrotado() { Mostrar("El enemigo cayó tras dos piedras. El paso está libre."); }
    public void Capturado()
    {
        if (muerto || Bloqueado) return;
        Morir("Te alcanzaron. Reintenta desde el último punto seguro.");
    }
    void Reaparecer()
    {
        muerto = false; vida = 100; tiempoCaida = 0; Time.timeScale = 1; jugador.Reubicar(seguro); Bloquear(false);
        foreach (var v in vigias) if (v != null) v.Reiniciar();
        Mostrar("Vuelves al último punto seguro.");
    }
    void LanzarPiedra()
    {
        if (Bloqueado || !jugador.EnSuelo) return;
        ultimoTiro = Time.time; resistencia = Mathf.Max(0, resistencia - 2);
        Vector3 p = jugador.transform.position + jugador.visual.forward * 11;
        VigiaCampanaChaski blanco = null; float mejor = 25f;
        foreach (var v in vigias)
        {
            if (v == null || v.Derrotado) continue;
            Vector3 delta = v.transform.position - jugador.transform.position;
            float distancia = delta.magnitude;
            if (distancia < 1.8f || distancia > 17 || Vector3.Dot(jugador.visual.forward, delta.normalized) < .64f || distancia >= mejor) continue;
            blanco = v; mejor = distancia;
        }
        if (blanco != null) p = blanco.transform.position;
        p.y = terreno.SampleHeight(p) + terreno.transform.position.y + .15f;
        if (huaraca != null) huaraca.Lanzar(p);
        bool impacto = false, derrotado = false;
        foreach (var v in vigias)
            if (v != null && !v.Derrotado && Vector3.Distance(v.transform.position, p) < 3.1f) { v.RecibirPiedra(); impacto = true; derrotado |= v.Derrotado; }
            else if (v != null && !v.Derrotado && Vector3.Distance(v.transform.position, p) < 14) v.Distraer(p);
        Mostrar(derrotado ? "Dos piedras acertadas · enemigo derrotado." : impacto ? "Primera piedra acertada · falta un golpe." : "Piedra lanzada · los vigías investigan el sonido.");
    }
    void ActivarAccion(AccionCampanaChaski a)
    {
        if (a.orden != paso) return;
        paso++; if (a.abrigo) frio = 0; a.ActivarVisual(); Guardar();
        if (a.pututu && audioNivel != null) audioNivel.TocarPututu();
        else if (audioNivel != null) audioNivel.Confirmar();
        textoDialogo = a.relato; dialogo = !string.IsNullOrEmpty(textoDialogo);
        if (dialogo) Bloquear(true);
        Mostrar(a.titulo);
    }
    void Recoger(RecursoValleVientos r)
    {
        int max = r.tipo == 1 ? 4 : 2;
        if (raciones[r.tipo] >= max) { Mostrar("La chuspa está llena de " + r.Nombre); return; }
        raciones[r.tipo]++; r.gameObject.SetActive(false);
        PlayerPrefs.SetInt(Prefijo + "Recogido." + r.identificador, 1); Guardar(); Mostrar(r.Nombre + " guardado en la chuspa");
        if (audioNivel != null) audioNivel.Confirmar();
    }
    void Consumir(int tipo)
    {
        if (raciones[tipo] < 1) { Mostrar("No tienes " + nombres[tipo]); return; }
        if (tipo != 0 && resistencia >= 99.9f) { Mostrar("La resistencia está completa"); return; }
        CerrarInventario(); consumo = tipo; relojConsumo = 0; Bloquear(true); Cursor.visible = false; gesto.Mostrar(tipo);
    }
    void DetenerConsumo() { consumo = -1; gesto.Ocultar(); Bloquear(false); if (ratonAntes) camara.CapturarRaton(true); else Cursor.visible = true; }
    void AbrirInventario()
    {
        ratonAntes = camara.RatonCapturado; inventario = true; Bloquear(true); Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
    }
    void CerrarInventario() { inventario = false; Time.timeScale = 1; Bloquear(false); if (ratonAntes) camara.CapturarRaton(true); }
    void Pausar(bool valor) { pausa = valor; Time.timeScale = valor ? 0 : 1; Bloquear(valor); }
    void Bloquear(bool valor) { jugador.enabled = !valor; camara.enabled = !valor; if (valor) camara.CapturarRaton(false); }
    void GastarSalto() { resistencia = Mathf.Max(0, resistencia - 3); }
    void Guardar()
    {
        PlayerPrefs.SetInt(Prefijo + "Control", control); PlayerPrefs.SetInt(Prefijo + "Paso", paso);
        PlayerPrefs.SetFloat(Prefijo + "Resistencia", resistencia); PlayerPrefs.SetFloat(Prefijo + "Coca", coca);
        PlayerPrefs.SetFloat(Prefijo + "Vida", vida);
        PlayerPrefs.SetFloat("Chaski.Campana.Resistencia", resistencia); PlayerPrefs.SetFloat("Chaski.Campana.Coca", coca);
        for (int i = 0; i < 4; i++) { PlayerPrefs.SetInt(Prefijo + "Racion" + i, raciones[i]); PlayerPrefs.SetInt("Chaski.Campana.Racion" + i, raciones[i]); }
        PlayerPrefs.Save();
    }
    void Completar()
    {
        terminado = true; Bloquear(true); Guardar(); PlayerPrefs.SetInt(Prefijo + "Completado", 1); PlayerPrefs.Save();
        if (audioNivel != null) audioNivel.Completar(false);
    }
    void Siguiente()
    {
        Time.timeScale = 1;
        if (!string.IsNullOrEmpty(siguienteEscena) && Application.CanStreamedLevelBeLoaded(siguienteEscena))
        {
            ProgresoChaski.EmpezarNivel(numero + 1);
            SceneManager.LoadScene(siguienteEscena);
        }
    }
    void Marco(Rect r) { Color anterior = GUI.color; GUI.color = new Color(.12f, .065f, .03f, .94f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = anterior; }
    void Estilos()
    {
        if (letra != null) return;
        cabecera = new GUIStyle(GUI.skin.label) { font = fuente, fontSize = 29, normal = { textColor = new Color(1, .9f, .7f) } };
        letra = new GUIStyle(cabecera) { fontSize = 20, wordWrap = true };
        boton = new GUIStyle(GUI.skin.button) { font = fuente, fontSize = 22 };
    }
    void OnGUI()
    {
        Estilos(); Matrix4x4 matriz = GUI.matrix; float s = Mathf.Min(Screen.width / 1400f, Screen.height / 850f);
        GUI.matrix = Matrix4x4.Scale(Vector3.one * s); float w = Screen.width / s, h = Screen.height / s;
        if (Bloqueado && consumo < 0)
        {
            Marco(new Rect(0, 0, w, h)); Rect r = new Rect(w / 2 - 450, h / 2 - 280, 900, 560);
            if (manta != null) GUI.DrawTexture(r, manta); Marco(new Rect(r.x + 32, r.y + 32, 836, 496));
            GUI.Label(new Rect(r.x + 60, r.y + 52, 780, 48), numero.ToString("00") + " · " + titulo, cabecera);
            if (muerto)
            {
                GUI.Label(new Rect(r.x + 65, r.y + 145, 750, 130), aviso + " Conservas las provisiones y el quipu.", letra);
                if (GUI.Button(new Rect(r.x + 280, r.y + 380, 340, 62), "Reintentar", boton)) Reaparecer();
            }
            else if (dialogo)
            {
                GUI.Label(new Rect(r.x + 65, r.y + 125, 750, 220), textoDialogo, letra);
                if (GUI.Button(new Rect(r.x + 280, r.y + 380, 340, 62), "Continuar [E]", boton)) { dialogo = false; Bloquear(false); }
            }
            else if (terminado)
            {
                GUI.Label(new Rect(r.x + 65, r.y + 135, 750, 160), numero == 12 ? "Wayra ha confirmado la noticia de la captura de Atahualpa. El pututu recibe respuesta desde otra posta: el mensaje continúa, aunque el destino del Tahuantinsuyo sea incierto." : "Wayra ha superado este tramo. El camino continúa.", letra);
                if (GUI.Button(new Rect(r.x + 60, r.y + 370, 240, 62), "Repetir nivel", boton)) { PlayerPrefs.DeleteKey(Prefijo + "Control"); PlayerPrefs.DeleteKey(Prefijo + "Paso"); Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
                if (GUI.Button(new Rect(r.x + 330, r.y + 370, 240, 62), "Menú principal", boton)) { Time.timeScale = 1; SceneManager.LoadScene("InicioChaski"); }
                if (numero < 12 && GUI.Button(new Rect(r.x + 600, r.y + 370, 240, 62), "Siguiente nivel", boton)) Siguiente();
            }
            else if (pausa)
            {
                if (GUI.Button(new Rect(r.x + 240, r.y + 165, 420, 62), "Reanudar [Esc]", boton)) Pausar(false);
                if (GUI.Button(new Rect(r.x + 240, r.y + 255, 420, 62), "Volver al control", boton)) { Pausar(false); Reaparecer(); }
                if (GUI.Button(new Rect(r.x + 240, r.y + 345, 420, 62), "Menú principal", boton)) { Guardar(); Time.timeScale = 1; SceneManager.LoadScene("InicioChaski"); }
            }
            else if (inventario)
            {
                GUI.Label(new Rect(r.x + 60, r.y + 55, 770, 45), "CHUSPA · ELIGE UNA RACIÓN", cabecera);
                string[] efectos = { "+10 resistencia · gasto −20 % durante 20 s", "+20 resistencia · 2,8 s", "+45 resistencia · 3,6 s", "+30 resistencia · 3 s" };
                for (int i = 0; i < 4; i++) if (GUI.Button(new Rect(r.x + 60, r.y + 120 + i * 72, 780, 60), (seleccion == i ? "→ " : "") + nombres[i] + " × " + raciones[i] + " · " + efectos[i], boton)) { seleccion = i; Consumir(i); }
                GUI.Label(new Rect(r.x + 65, r.y + 430, 770, 40), "Flechas · elegir    E · consumir    Esc · cerrar", letra);
                if (GUI.Button(new Rect(r.x + 300, r.y + 475, 300, 48), "Cerrar", boton)) CerrarInventario();
            }
        }
        else
        {
            Marco(new Rect(20, 20, w - 285, 115)); GUI.Label(new Rect(35, 29, w - 330, 40), numero.ToString("00") + " · " + titulo, cabecera);
            GUI.Label(new Rect(35, 78, w - 330, 45), Time.time < avisoHasta ? aviso : objetivo, letra);
            AccionCampanaChaski a = paso < acciones.Length ? acciones[paso] : null;
            if (a != null && Vector3.Distance(jugador.transform.position, a.transform.position) < Radio)
            { Marco(new Rect(w * .28f, h - 220, w * .44f, 48)); GUI.Label(new Rect(w * .29f, h - 215, w * .42f, 35), "E · " + a.titulo, letra); }
            Rect mini = new Rect(w - 245, 20, 225, 255); Marco(mini); GUI.Label(new Rect(mini.x + 12, 28, 200, 25), "CAMINO · N ↑", letra);
            Rect area = new Rect(mini.x + 12, 60, 200, 170); if (texturaMapa != null) GUI.DrawTexture(area, texturaMapa);
            PuntoMapa(area, jugador.transform.position, Color.white, 11); PuntoMapa(area, llegada.position, new Color(1, .72f, .12f), 9);
            GUI.Label(new Rect(mini.x + 10, 235, 200, 26), Mathf.RoundToInt(Mathf.InverseLerp(inicio.position.z, llegada.position.z, jugador.transform.position.z) * 100) + " % · destino", letra);
            Marco(new Rect(20, h - 130, 400, numero == 9 ? 90 : 62)); GUI.Label(new Rect(30, h - 126, 370, 28), "Resistencia · " + Mathf.RoundToInt(resistencia) + "/100", letra);
            if (numero == 7) { Marco(new Rect(20, h - 180, 400, 45)); GUI.Label(new Rect(30, h - 176, 370, 34), "Vida · " + Mathf.RoundToInt(vida) + "/100", letra); }
            Color c = GUI.color; GUI.color = new Color(.65f, .73f, .3f); GUI.DrawTexture(new Rect(30, h - 91, resistencia * 3.6f, 12), Texture2D.whiteTexture);
            if (numero == 9) { GUI.color = new Color(.55f, .8f, 1); GUI.DrawTexture(new Rect(30, h - 63, frio * 360, 9), Texture2D.whiteTexture); }
            GUI.color = c;
            Marco(new Rect(20, h - 53, w - 40, 34)); GUI.Label(new Rect(28, h - 50, w - 60, 30), "WASD/Flechas · Mover   Ratón · Mirar   Espacio · Saltar   C · Agacharse   E · Interactuar/chuspa   F · Huaraca   Esc · Pausa", letra);
            if (consumo >= 0) { Marco(new Rect(w * .32f, h - 242, w * .36f, 46)); GUI.Label(new Rect(w * .34f, h - 238, w * .32f, 40), "Wayra consume " + nombres[consumo] + "...", letra); }
        }
        GUI.matrix = matriz;
    }
    void PuntoMapa(Rect area, Vector3 p, Color c, int tam)
    {
        if (mapa == null) return; Vector3 v = mapa.WorldToViewportPoint(p); if (v.z <= 0 || v.x < 0 || v.x > 1 || v.y < 0 || v.y > 1) return;
        Color antes = GUI.color; GUI.color = Color.black; GUI.DrawTexture(new Rect(area.x + v.x * area.width - tam / 2 - 2, area.y + (1 - v.y) * area.height - tam / 2 - 2, tam + 4, tam + 4), Texture2D.whiteTexture);
        GUI.color = c; GUI.DrawTexture(new Rect(area.x + v.x * area.width - tam / 2, area.y + (1 - v.y) * area.height - tam / 2, tam, tam), Texture2D.whiteTexture); GUI.color = antes;
    }
    void LateUpdate() { if (mapa != null && Time.frameCount % 20 == 0) mapa.Render(); }
    void OnDestroy()
    {
        if (jugador != null) { jugador.SaltoIniciado -= GastarSalto; jugador.factorVelocidad = 1; jugador.limitarCarrera = false; }
        Time.timeScale = 1; if (manta != null) Destroy(manta); if (mapa != null) Destroy(mapa.gameObject);
        if (texturaMapa != null) { texturaMapa.Release(); Destroy(texturaMapa); }
    }
}
