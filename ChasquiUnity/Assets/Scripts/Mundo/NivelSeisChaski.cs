using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(40)]
public sealed class NivelSeisChaski : MonoBehaviour
{
    public ChasquiMovimiento jugador;
    public Camera vista;
    public Terrain bosque;
    public Transform inicio, campamento, guardia, llegada;
    public Transform[] controles;
    public RecursoValleVientos[] recursos;
    public PumaBosqueChaski puma;
    public PumaBosqueChaski[] pumasExtra;
    public Material piedraMaterial;

    const string Prefijo = "Chaski.Nivel06.";
    readonly int[] raciones = new int[4];
    readonly string[] nombres = { "Coca", "Cancha", "Ch’arki", "Agua" };
    readonly int[] recupera = { 10, 20, 45, 30 };
    readonly float[] duracion = { 2.2f, 2.8f, 3.6f, 3f };
    readonly string[] dialogo = {
        "GUARDIÁN: Escuché al puma y te vi llegar. El sendero estaba cerrado desde anoche.",
        "WAYRA: Lo ahuyenté con una piedra. Busco al corredor que desapareció después de cruzar la montaña.",
        "GUARDIÁN: Unos hombres pasaron hacia las aldeas. Evita el camino abierto: vigilan a los mensajeros."
    };

    CamaraChasqui camara;
    CharacterController cuerpo;
    ConsumoChaski gesto;
    AudioPrimeraMision audioNivel;
    AudioSource rugido;
    AudioClip clipRugido;
    Texture2D manta;
    Font fuente;
    GUIStyle titulo, texto, boton;
    Camera mapa;
    RenderTexture imagenMapa;
    float siguienteMapa, resistencia, coca, mantenerE, tiempoConsumo, ultimoTiro, tiempoPiedra, avisoHasta, tiempoMuerte, quieto;
    int etapa, consumiendo = -1, elegido, frase = -1;
    bool pausa, selector, muerto, terminado, pumaSuperado, ratonAnterior;
    Vector3 puntoControl, inicioPiedra, finPiedra;
    Vector3 posicionVisualAntesDeCaer;
    Quaternion giroVisualAntesDeCaer;
    GameObject piedra;
    Transform brazoLanzador, codoLanzador, manoLanzadora;
    GameObject huaraca, bolsaHuaraca;
    LineRenderer cuerdas;
    float comienzoLanzamiento;
    bool tiroPendiente;
    string aviso = "";
    public bool Bloqueado => pausa || selector || muerto || terminado || frase >= 0;

    void Start()
    {
        Time.timeScale = 1;
        if (bosque == null)
        {
            var objeto = GameObject.Find("Terreno · bosque andino");
            if (objeto != null) bosque = objeto.GetComponent<Terrain>();
        }
        camara = vista.GetComponent<CamaraChasqui>();
        cuerpo = jugador.GetComponent<CharacterController>();
        audioNivel = GetComponent<AudioPrimeraMision>();
        gesto = jugador.gameObject.AddComponent<ConsumoChaski>();
        foreach (var t in jugador.GetComponentsInChildren<Transform>())
        {
            if (t.name == "upper_arm.R") brazoLanzador = t;
            else if (t.name == "forearm.R") codoLanzador = t;
            else if (t.name == "hand.R") manoLanzadora = t;
        }
        CrearHuaraca();
        jugador.SaltoIniciado += GastarSalto;
        jugador.reaparecerAutomaticamente = false;
        fuente = FuenteCastellanaChaski.Obtener();
        manta = InterfazIncaChasqui.CrearTejido();

        bool enlace = PlayerPrefs.GetInt("Chaski.Enlace56.Pendiente", 0) == 1;
        etapa = enlace ? 0 : Mathf.Clamp(PlayerPrefs.GetInt(Prefijo + "Control", 0), 0, controles.Length);
        resistencia = Mathf.Clamp(PlayerPrefs.GetFloat(enlace ? "Chaski.Campana.Resistencia" : Prefijo + "Resistencia", 100), 0, 100);
        coca = Mathf.Clamp(PlayerPrefs.GetFloat(enlace ? "Chaski.Campana.Coca" : Prefijo + "Coca", 0), 0, 20);
        for (int i = 0; i < 4; i++) raciones[i] = Mathf.Clamp(PlayerPrefs.GetInt(enlace ? "Chaski.Campana.Racion" + i : Prefijo + "Racion" + i, 0), 0, i == 1 ? 4 : 2);
        pumaSuperado = !enlace && PlayerPrefs.GetInt(Prefijo + "Puma", 0) == 1;
        foreach (var r in recursos) if (r != null && PlayerPrefs.GetInt(Prefijo + "Recogido." + r.identificador, 0) == 1) r.gameObject.SetActive(false);
        if (pumaSuperado) foreach (var animal in TodosLosPumas()) animal.gameObject.SetActive(false);

        Vector3 posicion = etapa > 0 ? controles[etapa - 1].position : inicio.position;
        if (enlace)
        {
            posicion = new Vector3(PlayerPrefs.GetFloat("Chaski.Enlace56.X"), PlayerPrefs.GetFloat("Chaski.Enlace56.Y"), PlayerPrefs.GetFloat("Chaski.Enlace56.Z"));
            jugador.visual.rotation = Quaternion.Euler(0, PlayerPrefs.GetFloat("Chaski.Enlace56.GiroPersonaje"), 0);
            PlayerPrefs.DeleteKey("Chaski.Enlace56.Pendiente");
        }
        posicion.y += .12f;
        jugador.Reubicar(posicion);
        camara.RestaurarOrientacion(enlace ? PlayerPrefs.GetFloat("Chaski.Enlace56.GiroCamara") : camara.Giro, enlace ? PlayerPrefs.GetFloat("Chaski.Enlace56.Inclinacion") : camara.Inclinacion);
        puntoControl = posicion;
        posicionVisualAntesDeCaer = jugador.visual.localPosition;
        giroVisualAntesDeCaer = jugador.visual.localRotation;
        if (puma != null) { puma.wayra = jugador.transform; puma.terreno = bosque; puma.nivel = this; }
        if (pumasExtra != null) foreach (var animal in pumasExtra) if (animal != null) { animal.wayra = jugador.transform; animal.terreno = bosque; animal.nivel = this; }
        CrearMapa();
        CrearRugido();
        AvisarPuma("El viajero señaló el sendero del bosque. Sigue sus huellas; no pierdas el aviso.");
        Guardar();
    }

    void CrearMapa()
    {
        mapa = new GameObject("Minimapa · bosque del puma").AddComponent<Camera>();
        mapa.enabled = false; mapa.orthographic = true; mapa.orthographicSize = 255; mapa.aspect = 1;
        mapa.nearClipPlane = .1f; mapa.farClipPlane = 330; mapa.allowHDR = false; mapa.allowMSAA = false;
        mapa.transform.SetPositionAndRotation(new Vector3(0, 230, 645), Quaternion.Euler(90, 0, 0));
        imagenMapa = new RenderTexture(256, 256, 16); mapa.targetTexture = imagenMapa;
    }

    void CrearRugido()
    {
        rugido = puma.gameObject.AddComponent<AudioSource>(); rugido.spatialBlend = .8f; rugido.maxDistance = 35; rugido.volume = .5f; rugido.playOnAwake = false;
        const int frecuencia = 22050; float[] muestras = new float[frecuencia];
        float ruido = 0;
        for (int i = 0; i < muestras.Length; i++)
        {
            float t = i / (float)frecuencia, envolvente = Mathf.Sin(Mathf.PI * t) * Mathf.Clamp01(t * 9);
            ruido = Mathf.Lerp(ruido, Random.Range(-1f, 1f), .04f);
            muestras[i] = envolvente * (Mathf.Sin(2 * Mathf.PI * (82 - 21 * t) * t) * .35f + ruido * .23f);
        }
        clipRugido = AudioClip.Create("Rugido grave del puma", muestras.Length, 1, frecuencia, false);
        clipRugido.SetData(muestras, 0);
    }

    public void Rugir() { if (rugido != null && clipRugido != null) rugido.PlayOneShot(clipRugido); }
    public void AvisarPuma(string mensaje) { aviso = mensaje; avisoHasta = Time.time + 7; }
    System.Collections.Generic.IEnumerable<PumaBosqueChaski> TodosLosPumas()
    {
        if (puma != null) yield return puma;
        if (pumasExtra != null) foreach (var animal in pumasExtra) if (animal != null) yield return animal;
    }
    public void PumaAhuyentado(PumaBosqueChaski animal)
    {
        pumaSuperado = TodosLosPumas().All(x => !x.gameObject.activeSelf || x.Ahuyentado);
        if (pumaSuperado) { PlayerPrefs.SetInt(Prefijo + "Puma", 1); Guardar(); AvisarPuma("Los pumas se alejan. El paso al campamento está libre."); }
        else AvisarPuma("Un puma huye, pero aún se oyen otros en el bosque.");
        audioNivel.Confirmar();
    }
    public void AtaqueDelPuma() { if (pumaSuperado || muerto) return; muerto = true; tiempoMuerte = 0; posicionVisualAntesDeCaer = jugador.visual.localPosition; giroVisualAntesDeCaer = jugador.visual.localRotation; BloquearJugador(true); Rugir(); }

    public bool OcultoPorRoca(Vector3 desde, Vector3 hasta)
    {
        Vector3 a = desde + Vector3.up * .7f, b = hasta + Vector3.up * 1.1f, direccion = b - a;
        if (Physics.Raycast(a, direccion.normalized, out var golpe, direccion.magnitude - .5f, ~0, QueryTriggerInteraction.Ignore))
        {
            string n = golpe.collider.name;
            return n.StartsWith("Roca") || n.StartsWith("Piedra") || n.StartsWith("Montaña");
        }
        return false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (selector) { CerrarChuspa(); return; }
            if (!muerto && !terminado) Pausar(!pausa);
        }
        if (pausa || terminado) return;
        if (muerto)
        {
            tiempoMuerte += Time.deltaTime;
            float caída = Mathf.SmoothStep(0, 1, Mathf.Clamp01(tiempoMuerte / .8f));
            jugador.visual.localPosition = posicionVisualAntesDeCaer + Vector3.down * (.5f * caída);
            jugador.visual.localRotation = giroVisualAntesDeCaer * Quaternion.Euler(65 * caída, 0, 0);
            return;
        }
        if (frase >= 0) { if (Input.GetKeyDown(KeyCode.E)) AvanzarDialogo(); return; }
        if (selector)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.LeftArrow)) elegido = (elegido + 3) % 4;
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.RightArrow)) elegido = (elegido + 1) % 4;
            if (Input.GetKeyDown(KeyCode.E)) Consumir(elegido);
            return;
        }
        if (consumiendo >= 0)
        {
            if (QuiereMoverse()) { CancelarConsumo(); return; }
            tiempoConsumo += Time.deltaTime; gesto.Actualizar(tiempoConsumo / duracion[consumiendo]);
            if (tiempoConsumo >= duracion[consumiendo])
            {
                int tipo = consumiendo; raciones[tipo]--; resistencia = Mathf.Min(100, resistencia + recupera[tipo]); if (tipo == 0) coca = 20;
                CancelarConsumo(); Guardar(); AvisarPuma(nombres[tipo] + " consumido · resistencia " + Mathf.RoundToInt(resistencia) + " / 100");
            }
            return;
        }

        if (tiroPendiente && Time.time - comienzoLanzamiento >= .43f) { tiroPendiente = false; CrearPiedraLanzada(); }
        if (piedra != null)
        {
            tiempoPiedra += Time.deltaTime;
            piedra.transform.position = Vector3.Lerp(inicioPiedra, finPiedra, Mathf.Clamp01(tiempoPiedra / .42f)) + Vector3.up * Mathf.Sin(Mathf.Clamp01(tiempoPiedra / .42f) * Mathf.PI) * .55f;
            piedra.transform.Rotate(420 * Time.deltaTime, 230 * Time.deltaTime, 0);
            if (tiempoPiedra >= .42f)
            {
                Destroy(piedra); piedra = null;
                foreach (var animal in TodosLosPumas()) if (animal.gameObject.activeSelf && Vector3.Distance(finPiedra, animal.transform.position + Vector3.up * .5f) < 2.3f) animal.Ahuyentar();
            }
        }
        if (coca > 0) coca = Mathf.Max(0, coca - Time.deltaTime);
        if (jugador.EnSuelo && cuerpo.velocity.magnitude > 3.1f) resistencia = Mathf.Max(0, resistencia - Time.deltaTime * (coca > 0 ? 1.2f : 1.5f));
        jugador.limitarCarrera = resistencia <= .1f || jugador.limitarCarrera && resistencia < 15;
        Vector3 pos = jugador.transform.position;
        if (pos.y < bosque.transform.position.y - 7) { Reintentar(); return; }
        if (!pumaSuperado && pos.z > 805 && TodosLosPumas().All(x => x.transform.position.z < pos.z - 28 || !x.gameObject.activeSelf))
        {
            pumaSuperado = true; PlayerPrefs.SetInt(Prefijo + "Puma", 1); Guardar();
            foreach (var animal in TodosLosPumas()) animal.gameObject.SetActive(false);
            AvisarPuma("Wayra dejó atrás al puma sin provocarlo.");
        }
        if (etapa < controles.Length && pos.z >= controles[etapa].position.z && jugador.EnSuelo) { puntoControl = controles[etapa++].position + Vector3.up * .12f; Guardar(); AvisarPuma("Punto de control · camino seguro"); }

        if (Input.GetKeyDown(KeyCode.F)) LanzarPiedra();
        RecursoValleVientos cercano = null; float distancia = 3.2f;
        foreach (var r in recursos)
        {
            if (r == null || !r.gameObject.activeSelf || Mathf.Abs(pos.y - r.transform.position.y) > 2) continue;
            float d = Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(r.transform.position.x, r.transform.position.z));
            if (d < distancia) { distancia = d; cercano = r; }
        }
        if (cercano != null && Input.GetKeyDown(KeyCode.E))
        {
            int max = cercano.tipo == 1 ? 4 : 2;
            if (raciones[cercano.tipo] >= max) AvisarPuma("La chuspa está llena de " + cercano.Nombre);
            else { raciones[cercano.tipo]++; cercano.gameObject.SetActive(false); PlayerPrefs.SetInt(Prefijo + "Recogido." + cercano.identificador, 1); Guardar(); audioNivel.Confirmar(); AvisarPuma(cercano.Nombre + " guardado en la chuspa"); }
        }
        mantenerE = Input.GetKey(KeyCode.E) && jugador.EnSuelo ? mantenerE + Time.deltaTime : 0;
        if (mantenerE > .6f) { mantenerE = 0; ratonAnterior = camara.RatonCapturado; selector = true; BloquearJugador(true); Time.timeScale = 0; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

        if (pumaSuperado && llegada != null && Vector3.Distance(pos, llegada.position) < 1.7f)
        {
            quieto = cuerpo.velocity.sqrMagnitude < .05f ? quieto + Time.deltaTime : 0;
            if (quieto >= .7f) { frase = 0; BloquearJugador(true); }
        }
    }

    void LanzarPiedra()
    {
        if (piedra != null || tiroPendiente || Time.time - ultimoTiro < 1.1f || !jugador.EnSuelo) return;
        ultimoTiro = Time.time; resistencia = Mathf.Max(0, resistencia - 2);
        comienzoLanzamiento = Time.time; tiroPendiente = true;
        if (huaraca != null) huaraca.SetActive(true);
    }
    void CrearPiedraLanzada()
    {
        piedra = GameObject.CreatePrimitive(PrimitiveType.Sphere); piedra.name = "Piedra lanzada con huaraca";
        Destroy(piedra.GetComponent<Collider>()); piedra.transform.localScale = Vector3.one * .16f;
        if (piedraMaterial != null) piedra.GetComponent<Renderer>().sharedMaterial = piedraMaterial;
        inicioPiedra = manoLanzadora != null ? manoLanzadora.position : jugador.transform.position + Vector3.up * 1.35f + jugador.visual.forward * .45f;
        var objetivo = TodosLosPumas().Where(x => x.gameObject.activeSelf && !x.Ahuyentado && Vector3.Distance(jugador.transform.position, x.transform.position) < 24)
            .OrderBy(x => Vector3.Distance(jugador.transform.position, x.transform.position)).FirstOrDefault();
        Vector3 hacia = objetivo != null ? objetivo.transform.position - jugador.transform.position : jugador.visual.forward;
        bool alcance = objetivo != null && Vector3.Dot(jugador.visual.forward, hacia.normalized) > .15f && !OcultoPorRoca(inicioPiedra, objetivo.transform.position);
        finPiedra = alcance ? objetivo.transform.position + Vector3.up * .5f : inicioPiedra + jugador.visual.forward * 16;
        tiempoPiedra = 0;
        AvisarPuma(alcance ? "Wayra lanza una piedra con la huaraca." : "La piedra no alcanza al puma. Apunta hacia él y evita las rocas.");
    }
    void CrearHuaraca()
    {
        if (manoLanzadora == null) return;
        huaraca = new GameObject("Huaraca de fibra · mano derecha");
        huaraca.transform.SetParent(manoLanzadora, false);
        huaraca.transform.localPosition = Vector3.zero;
        cuerdas = huaraca.AddComponent<LineRenderer>();
        cuerdas.useWorldSpace = false;
        cuerdas.positionCount = 3;
        cuerdas.startWidth = .018f; cuerdas.endWidth = .018f;
        cuerdas.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        cuerdas.startColor = new Color(.48f, .29f, .11f);
        cuerdas.endColor = cuerdas.startColor;
        bolsaHuaraca = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bolsaHuaraca.name = "Bolsa trenzada de la huaraca";
        bolsaHuaraca.transform.SetParent(huaraca.transform, false);
        bolsaHuaraca.transform.localScale = new Vector3(.13f, .045f, .09f);
        Destroy(bolsaHuaraca.GetComponent<Collider>());
        bolsaHuaraca.GetComponent<Renderer>().sharedMaterial = new Material(cuerdas.sharedMaterial) { color = new Color(.39f, .23f, .09f) };
        huaraca.SetActive(false);
    }

    void Consumir(int tipo)
    {
        if (raciones[tipo] <= 0) { AvisarPuma("No tienes " + nombres[tipo]); return; }
        if (tipo != 0 && resistencia >= 99.9f) { AvisarPuma("La resistencia está completa."); return; }
        CerrarChuspa(); consumiendo = tipo; tiempoConsumo = 0; BloquearJugador(true); camara.CapturarRaton(ratonAnterior); gesto.Mostrar(tipo);
    }
    void CancelarConsumo() { consumiendo = -1; gesto.Ocultar(); BloquearJugador(false); }
    void CerrarChuspa() { selector = false; Time.timeScale = 1; BloquearJugador(false); if (ratonAnterior) camara.CapturarRaton(true); }
    void GastarSalto() { resistencia = Mathf.Max(0, resistencia - 3); }
    void BloquearJugador(bool valor) { jugador.enabled = !valor; camara.enabled = !valor; if (valor) { camara.CapturarRaton(false); jugador.empujeExterior = Vector3.zero; } }
    void Pausar(bool valor) { pausa = valor; Time.timeScale = valor ? 0 : 1; BloquearJugador(valor); }
    static bool QuiereMoverse() => Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);

    void AvanzarDialogo()
    {
        audioNivel.Confirmar();
        if (++frase < dialogo.Length) return;
        frase = -1; terminado = true; PlayerPrefs.SetInt(Prefijo + "Completado", 1); Guardar(); audioNivel.Completar();
    }
    void Reintentar()
    {
        muerto = false; tiempoMuerte = 0; frase = -1; Time.timeScale = 1;
        if (piedra != null) Destroy(piedra); piedra = null; tiroPendiente = false;
        jugador.visual.localPosition = posicionVisualAntesDeCaer;
        jugador.visual.localRotation = giroVisualAntesDeCaer;
        jugador.Reubicar(puntoControl); BloquearJugador(false);
        if (!pumaSuperado) foreach (var animal in TodosLosPumas()) { animal.gameObject.SetActive(true); animal.Reiniciar(); }
        AvisarPuma("Vuelves al último punto seguro. Las provisiones se conservan.");
    }
    void Guardar()
    {
        PlayerPrefs.SetFloat(Prefijo + "Resistencia", resistencia); PlayerPrefs.SetFloat(Prefijo + "Coca", coca); PlayerPrefs.SetInt(Prefijo + "Control", etapa);
        PlayerPrefs.SetFloat("Chaski.Campana.Resistencia", resistencia); PlayerPrefs.SetFloat("Chaski.Campana.Coca", coca);
        for (int i = 0; i < 4; i++) { PlayerPrefs.SetInt(Prefijo + "Racion" + i, raciones[i]); PlayerPrefs.SetInt("Chaski.Campana.Racion" + i, raciones[i]); }
        PlayerPrefs.Save();
    }
    void Panel(Rect r) { var c = GUI.color; GUI.color = new Color(.12f, .06f, .025f, .93f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = c; }
    void PrepararEstilos()
    {
        if (titulo != null) return;
        titulo = new GUIStyle(GUI.skin.label) { font = fuente, fontSize = 29, normal = { textColor = new Color(1, .91f, .72f) } };
        texto = new GUIStyle(titulo) { fontSize = 20, wordWrap = true };
        boton = new GUIStyle(GUI.skin.button) { font = fuente, fontSize = 22 };
    }
    void OnGUI()
    {
        PrepararEstilos();
        Matrix4x4 anterior = GUI.matrix; float s = Mathf.Min(Screen.width / 1400f, Screen.height / 850f); GUI.matrix = Matrix4x4.Scale(Vector3.one * s);
        float w = Screen.width / s, h = Screen.height / s;
        if (pausa || selector || (muerto && tiempoMuerte >= 1.3f) || terminado || frase >= 0)
        {
            Panel(new Rect(0, 0, w, h)); var r = new Rect(w / 2 - 450, h / 2 - 280, 900, 560); if (manta != null) GUI.DrawTexture(r, manta); Panel(new Rect(r.x + 30, r.y + 30, r.width - 60, r.height - 60));
            if (muerto)
            {
                GUI.Label(new Rect(r.x + 60, r.y + 65, 770, 50), "EL PUMA TE ALCANZÓ", titulo);
                GUI.Label(new Rect(r.x + 60, r.y + 165, 770, 100), "Busca cobertura entre las rocas o ahuyéntalo con la huaraca.", texto);
                if (tiempoMuerte > 1 && GUI.Button(new Rect(r.x + 270, r.y + 375, 360, 65), "Reintentar", boton)) Reintentar();
            }
            else if (frase >= 0)
            {
                GUI.Label(new Rect(r.x + 60, r.y + 80, 770, 210), dialogo[frase], texto);
                if (GUI.Button(new Rect(r.x + 270, r.y + 385, 360, 65), "Continuar [E]", boton)) AvanzarDialogo();
            }
            else if (terminado)
            {
                GUI.Label(new Rect(r.x + 60, r.y + 65, 770, 55), "EL BOSQUE QUEDÓ ATRÁS", titulo);
                GUI.Label(new Rect(r.x + 60, r.y + 150, 770, 120), "Wayra conoce el peligro que espera en las aldeas. Debe proteger el quipu y seguir adelante.", texto);
                if (GUI.Button(new Rect(r.x + 90, r.y + 370, 300, 60), "Repetir nivel", boton)) { PlayerPrefs.DeleteKey(Prefijo + "Control"); SceneManager.LoadScene("Nivel06_OjosPuma"); }
                if (GUI.Button(new Rect(r.x + 495, r.y + 370, 300, 60), "Menú principal", boton)) SceneManager.LoadScene("InicioChaski");
                if (Application.CanStreamedLevelBeLoaded("Nivel07_SendaNeblina") && GUI.Button(new Rect(r.x + 300, r.y + 450, 300, 60), "Siguiente nivel", boton)) { Time.timeScale = 1; ProgresoChaski.EmpezarNivel(7); SceneManager.LoadScene("Nivel07_SendaNeblina"); }
            }
            else if (pausa)
            {
                GUI.Label(new Rect(r.x + 60, r.y + 65, 770, 55), "DESCANSO EN EL BOSQUE", titulo);
                if (GUI.Button(new Rect(r.x + 200, r.y + 165, 500, 65), "Reanudar [Esc]", boton)) Pausar(false);
                if (GUI.Button(new Rect(r.x + 200, r.y + 260, 500, 65), "Volver al punto seguro", boton)) { Pausar(false); Reintentar(); }
                if (GUI.Button(new Rect(r.x + 200, r.y + 355, 500, 65), "Menú principal", boton)) { Time.timeScale = 1; Guardar(); SceneManager.LoadScene("InicioChaski"); }
            }
            else if (selector)
            {
                GUI.Label(new Rect(r.x + 60, r.y + 55, 770, 45), "CHUSPA · ELIGE UNA RACIÓN", titulo);
                string[] efectos = { "+10 resistencia · gasto −20 % durante 20 s", "+20 resistencia · 2,8 s", "+45 resistencia · 3,6 s", "+30 resistencia · 3 s" };
                for (int i = 0; i < 4; i++) if (GUI.Button(new Rect(r.x + 60, r.y + 120 + i * 72, 780, 60), (elegido == i ? "→ " : "") + nombres[i] + " × " + raciones[i] + " · " + efectos[i], boton)) { elegido = i; Consumir(i); }
                GUI.Label(new Rect(r.x + 65, r.y + 430, 770, 40), "Flechas · elegir    E · consumir    Esc · cerrar", texto);
                if (GUI.Button(new Rect(r.x + 300, r.y + 475, 300, 48), "Cerrar", boton)) CerrarChuspa();
            }
        }
        else
        {
            Panel(new Rect(18, 18, w - 280, 112)); GUI.Label(new Rect(35, 29, w - 320, 40), "06 · LOS OJOS DEL PUMA", titulo);
            GUI.Label(new Rect(35, 76, w - 320, 40), Time.time < avisoHasta ? aviso : pumaSuperado ? "Llega al campamento al final del bosque." : "Sigue el sendero y observa al puma antes de acercarte.", texto);
            var mini = new Rect(w - 245, 18, 225, 255); Panel(mini); GUI.Label(new Rect(mini.x + 12, 26, 200, 30), "BOSQUE · N ↑", texto);
            var areaMapa = new Rect(mini.x + 12, 60, 201, 170);
            if (imagenMapa != null) GUI.DrawTexture(areaMapa, imagenMapa, ScaleMode.StretchToFill);
            MarcadorMapa(areaMapa, jugador.transform.position, Color.white, 10);
            if (llegada != null) MarcadorMapa(areaMapa, llegada.position, new Color(1f, .75f, .15f), 9);
            float progreso = Mathf.Clamp01((jugador.transform.position.z - inicio.position.z) / (campamento.position.z - inicio.position.z));
            GUI.Label(new Rect(mini.x + 12, 236, 205, 26), Mathf.RoundToInt(progreso * 100) + " % · campamento", texto);
            Panel(new Rect(20, h - 132, 410, 65)); GUI.Label(new Rect(30, h - 128, 390, 27), "Resistencia · " + Mathf.RoundToInt(resistencia) + " / 100", texto);
            var color = GUI.color; GUI.color = new Color(.66f, .73f, .3f); GUI.DrawTexture(new Rect(32, h - 93, resistencia * 3.8f, 12), Texture2D.whiteTexture); GUI.color = color;
            Panel(new Rect(20, h - 55, w - 40, 36)); GUI.Label(new Rect(30, h - 52, w - 60, 33), "WASD / Flechas · Mover    Ratón · Mirar    Espacio · Saltar    C · Agacharse    F · Huaraca    E · Recoger / chuspa    Esc · Pausa", texto);
        }
        GUI.matrix = anterior;
    }
    void MarcadorMapa(Rect area, Vector3 posicion, Color color, float tamano)
    {
        if (mapa == null) return;
        Vector3 punto = mapa.WorldToViewportPoint(posicion);
        if (punto.z <= 0 || punto.x < 0 || punto.x > 1 || punto.y < 0 || punto.y > 1) return;
        Color antes = GUI.color; GUI.color = Color.black;
        GUI.DrawTexture(new Rect(area.x + punto.x * area.width - tamano / 2 - 2, area.y + (1 - punto.y) * area.height - tamano / 2 - 2, tamano + 4, tamano + 4), Texture2D.whiteTexture);
        GUI.color = color;
        GUI.DrawTexture(new Rect(area.x + punto.x * area.width - tamano / 2, area.y + (1 - punto.y) * area.height - tamano / 2, tamano, tamano), Texture2D.whiteTexture);
        GUI.color = antes;
    }
    void LateUpdate()
    {
        if (brazoLanzador != null && ultimoTiro > 0 && !Bloqueado && Time.time - comienzoLanzamiento < .8f)
        {
            float fase = Mathf.Clamp01((Time.time - comienzoLanzamiento) / .8f);
            float carga = Mathf.SmoothStep(0, 1, Mathf.Clamp01(fase / .36f));
            float golpe = Mathf.SmoothStep(0, 1, Mathf.Clamp01((fase - .36f) / .22f));
            float regreso = 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((fase - .58f) / .42f));
            float angulo = Mathf.Lerp(-45, 72, golpe) * carga * regreso;
            brazoLanzador.localRotation *= Quaternion.Euler(angulo, -18 * carga * regreso, -24 * carga * regreso);
            if (codoLanzador != null) codoLanzador.localRotation *= Quaternion.Euler(-34 * carga * regreso, 0, 0);
            if (huaraca != null)
            {
                huaraca.SetActive(fase < .58f);
                float giro = fase < .36f ? fase / .36f : (fase - .36f) / .22f;
                Vector3 extremo = new Vector3(Mathf.Sin(giro * Mathf.PI * 2) * .35f, -.36f + Mathf.Cos(giro * Mathf.PI * 2) * .14f, .13f);
                cuerdas.SetPosition(0, Vector3.zero);
                cuerdas.SetPosition(1, extremo);
                cuerdas.SetPosition(2, new Vector3(.05f, 0, .02f));
                bolsaHuaraca.transform.localPosition = extremo;
            }
        }
        else if (huaraca != null && huaraca.activeSelf) huaraca.SetActive(false);
        if (mapa != null && Time.unscaledTime > siguienteMapa) { siguienteMapa = Time.unscaledTime + .45f; mapa.Render(); }
    }
    void OnDestroy()
    {
        if (jugador != null) { jugador.SaltoIniciado -= GastarSalto; jugador.limitarCarrera = false; }
        Time.timeScale = 1;
        if (manta != null) Destroy(manta); if (mapa != null) Destroy(mapa.gameObject); if (imagenMapa != null) { imagenMapa.Release(); Destroy(imagenMapa); }
        if (clipRugido != null) Destroy(clipRugido);
    }
}
