using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Genera seis escenas independientes a partir de un mismo eje de camino.
// Todas las posiciones decorativas se calculan sobre el terreno definitivo.
public static class ConstruirCampanaFinal
{
    const string Carpeta = "Assets/Niveles/CampanaFinal";
    const string Escenas = "Assets/Scenes/Campana/";
    static readonly string[] Nombres = { "", "", "", "", "", "", "", "SendaNeblina", "RiscosRebeldes", "PunaHelada", "DescensoPeligroso", "LomasDelMar", "UltimoMensaje" };
    static readonly string[] Titulos = { "", "", "", "", "", "", "", "LA SENDA DE LA NEBLINA", "LOS RISCOS REBELDES", "EL ALIENTO DE LA PUNA", "EL DESCENSO PELIGROSO", "LAS LOMAS DEL MAR", "EL ÚLTIMO MENSAJE" };
    static readonly string[] Objetivos = { "", "", "", "", "", "", "", "Busca la posta entre la neblina y repara la señal del camino.", "Cruza los riscos, ayuda a los viajeros y recupera el registro.", "Resiste el frío, encuentra abrigo y lleva el recado por la puna.", "Desciende sin alertar a los vigilantes y lleva el quipu al valle.", "Sigue las lomas hasta el mar y abre el paso de la acequia.", "Investiga la última posta, conserva el mensaje y anuncia el relevo." };
    static readonly int[] Tipos = { 0, 1, 2, 3 };
    static readonly string[][] Acciones = {
        null,null,null,null,null,null,null,
        new[]{ "Revisar las marcas de la senda|WAYRA: La neblina cubre la bifurcación. Las piedras grabadas señalan la dirección de la posta.", "Reparar el mojón caído|WAYRA: La señal vuelve a ser visible para quienes corran detrás de mí.", "Hacer sonar el pututu|WAYRA: ¡La senda está despejada! El sonido guiará al siguiente relevo." },
        new[]{ "Ayudar al viajero|VIAJERO: La cornisa se ha desprendido. Hay una ruta firme junto a la pared de roca.", "Asegurar la cuerda del paso|WAYRA: La cuerda quedó tensa. Ya se puede cruzar sin pisar el borde roto.", "Recuperar el registro|WAYRA: Este registro nombra a los relevistas que faltan. Debo llevarlo conmigo." },
        new[]{ "Hablar con la pastora|PASTORA: El viento corta al llegar a la cima. Descansa junto a las piedras y guarda coca para el ascenso.", "Descansar al abrigo|WAYRA: Mis manos vuelven a responder. Puedo continuar con el quipu protegido.", "Consultar al especialista|ESPECIALISTA: El camino que desciende lleva al valle. No pierdas el recado entre la nieve." },
        new[]{ "Observar la patrulla|WAYRA: Hay vigilantes en el paso. Una piedra lanzada lejos del sendero puede apartarlos.", "Cruzar la zona vigilada|WAYRA: He dejado atrás a la patrulla sin perder el mensaje.", "Entregar la señal al enlace|ENLACE: Más abajo empiezan las lomas. Busca la acequia que conduce al mar." },
        new[]{ "Hablar con la encargada de la acequia|ENCARGADA: El cauce está cerrado. Si mueves la compuerta el agua volverá a los cultivos.", "Abrir la compuerta|WAYRA: El agua vuelve a correr. Ya puedo continuar por el puente de piedra.", "Depositar el registro|ENCARGADA: Guardaré una copia de los nombres. Lleva el quipu a la última posta." },
        new[]{ "Investigar la posta vacía|WAYRA: El relevo no ha llegado. Hay huellas que salen hacia la orilla.", "Encontrar el quipu del relevista|WAYRA: El aviso habla de la captura de Atahualpa. Debo transmitirlo sin añadir rumores.", "Hacer sonar el pututu final|WAYRA: Que responda el camino. El mensaje seguirá con el próximo chaski." }
    };
    static TerrainData bosque;
    static Terrain terreno;
    static Transform raiz;
    static Material rocaMat, tierraMat, cortezaMat, hojasMat, ichuMat, oroMat, aguaMat;
    static Mesh roca, tronco, copa;
    static Mesh mataIchu;
    static Material hojasIchu;
    static TerrainLayer[] capasTerreno;
    static GameObject campamentoSeis;
    static Vector3 posicionCampamentoSeis, llegadaSeis;
    static Material cielo;
    static Transform compuerta;
    static float base838, x838, inicio, fin, nivelMar;
    static int numero;
    static System.Random azar;

    static T Cargar<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static float Aleatorio(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    static string Escena(int n) => Escenas + "Nivel" + n.ToString("00") + "_" + Nombres[n] + ".unity";
    // Cada inicio coincide con el círculo de entrega del capítulo anterior.
    static float Inicio(int n) => 834.2f + (n - 7) * 298;

    [MenuItem("Chasqui/Reparar círculo final del nivel 5")]
    public static void RepararCirculoNivelCinco()
    {
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Campana/Nivel05_MontanaSagrada.unity", OpenSceneMode.Additive);
        var nivel = escena.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<NivelCincoChaski>(true)).First();
        var terrenoCinco = escena.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Terrain>(true)).First();
        var circuloCinco = nivel.circulo;
        Vector3 p = circuloCinco.position;
        p.y = terrenoCinco.SampleHeight(p) + terrenoCinco.transform.position.y + .16f;
        circuloCinco.position = p;
        var mallaVieja = circuloCinco.GetComponent<MeshRenderer>();
        if (mallaVieja != null) mallaVieja.enabled = false;
        var linea = circuloCinco.GetComponent<LineRenderer>();
        if (linea == null) linea = circuloCinco.gameObject.AddComponent<LineRenderer>();
        linea.useWorldSpace = true; linea.loop = true; linea.positionCount = 64;
        linea.startWidth = .14f; linea.endWidth = .14f;
        linea.sharedMaterial = Cargar<Material>("Assets/Niveles/OjosPuma/CirculoLlegada.mat");
        for (int i = 0; i < 64; i++)
        {
            float a = i * Mathf.PI * 2 / 64;
            float x = p.x + Mathf.Cos(a) * 1.4f, z = p.z + Mathf.Sin(a) * 1.4f;
            linea.SetPosition(i, new Vector3(x, terrenoCinco.SampleHeight(new Vector3(x, 0, z)) + terrenoCinco.transform.position.y + .15f, z));
        }
        circuloCinco.gameObject.SetActive(true);
        EditorUtility.SetDirty(nivel); EditorSceneManager.SaveScene(escena); EditorSceneManager.CloseScene(escena, true);
    }

    [MenuItem("Chasqui/Recrear niveles 7 a 12")]
    public static void Recrear()
    {
        for (int n = 7; n <= 12; n++)
        {
            AssetDatabase.DeleteAsset(Escena(n));
            AssetDatabase.DeleteAsset(Carpeta + "/Terreno" + n + ".asset");
            AssetDatabase.DeleteAsset(Carpeta + "/Sendero" + n + ".asset");
            if (n == 11) AssetDatabase.DeleteAsset(Carpeta + "/Acequia11.asset");
            if (n >= 8) { AssetDatabase.DeleteAsset(Carpeta + "/Recorrido" + n.ToString("00") + ".terrainlayer"); AssetDatabase.DeleteAsset(Carpeta + "/Recorrido" + n.ToString("00") + ".png"); }
        }
        Crear();
    }

    [MenuItem("Chasqui/Validar niveles 7 a 12")]
    public static void Validar()
    {
        int problemas = 0;
        Vector3 llegadaAnterior = Vector3.zero;
        var escenaSeis = EditorSceneManager.OpenScene("Assets/Scenes/Campana/Nivel06_OjosPuma.unity", OpenSceneMode.Single);
        var nivelSeis = escenaSeis.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<NivelSeisChaski>(true)).FirstOrDefault();
        Vector3 llegadaNivelSeis = nivelSeis != null && nivelSeis.llegada != null ? nivelSeis.llegada.position : Vector3.zero;
        Vector3 campamentoNivelSeis = nivelSeis != null && nivelSeis.campamento != null ? nivelSeis.campamento.position : Vector3.zero;
        x838 = llegadaNivelSeis.x;
        if (nivelSeis == null || nivelSeis.pumasExtra == null || nivelSeis.pumasExtra.Length != 4) { Debug.LogError("Nivel 6: faltan los cuatro pumas adicionales"); problemas++; }
        if (nivelSeis == null || nivelSeis.recursos == null || nivelSeis.recursos.Length < 12) { Debug.LogError("Nivel 6: faltan provisiones en el bosque"); problemas++; }
        for (int n = 7; n <= 12; n++)
        {
            var s = EditorSceneManager.OpenScene(Escena(n), OpenSceneMode.Single);
            var c = s.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<NivelCampanaChaski>()).FirstOrDefault();
            if (c == null || c.jugador == null || c.vista == null || c.terreno == null || c.inicio == null || c.llegada == null || c.acciones == null || c.acciones.Length != 3 || c.recursos == null || c.recursos.Length < 10 || c.controles == null || c.controles.Length != 2) { Debug.LogError("Nivel " + n + ": referencia esencial ausente"); problemas++; continue; }
            numero = n; inicio = c.inicio.position.z; fin = inicio + 310;
            if (n > 7 && Vector3.Distance(llegadaAnterior, c.inicio.position) > .35f) { Debug.LogError("Nivel " + n + ": el inicio no coincide con la llegada anterior"); problemas++; }
            if (n == 7 && Vector3.Distance(llegadaNivelSeis, c.inicio.position) > .35f) { Debug.LogError("Nivel 7: el inicio no coincide con la llegada del nivel 6"); problemas++; }
            if (n < 12 && c.siguienteEscena != "Nivel" + (n + 1).ToString("00") + "_" + Nombres[n + 1]) { Debug.LogError("Nivel " + n + ": enlace incorrecto"); problemas++; }
            for (int i = 0; i < c.acciones.Length; i++) if (c.acciones[i] == null || c.acciones[i].orden != i) { Debug.LogError("Nivel " + n + ": acción fuera de secuencia " + i + " = " + (c.acciones[i] == null ? "nula" : c.acciones[i].orden.ToString())); problemas++; }
            var objetos = s.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Transform>(true)).ToArray();
            var bases = objetos.Where(o => o.name == "Superficie estable de la piedra").ToArray();
            if (n == 7)
            {
                var tambo = objetos.FirstOrDefault(o => o.name == "Campamento original · continuidad exacta del nivel 6");
                if (tambo == null || Vector3.Distance(tambo.position, campamentoNivelSeis) > .05f ||
                    PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(tambo.gameObject) != Carpeta + "/CampamentoSeis.prefab")
                { Debug.LogError("Nivel 7: el tambo no coincide con el original del nivel 6"); problemas++; }
                if (objetos.Count(o => o.GetComponent<EspinasCampanaChaski>() != null) != 12)
                { Debug.LogError("Nivel 7: faltan espinas del borde del sendero"); problemas++; }
            }
            if (n == 8)
            {
                float z = c.inicio.position.z + 130;
                float x = Centro(z);
                float altoCamino = c.terreno.SampleHeight(new Vector3(x, 0, z));
                float altoCaida = c.terreno.SampleHeight(new Vector3(x + 12, 0, z));
                if (altoCamino - altoCaida < 12) { Debug.LogError("Nivel 8: la cornisa no tiene desnivel suficiente"); problemas++; }
            }
            var camino = objetos.FirstOrDefault(o => o.name == "Camino del Inca · superficie firme");
            if (camino == null || camino.GetComponent<MeshCollider>() == null || camino.GetComponent<MeshCollider>().sharedMesh == null) { Debug.LogError("Nivel " + n + ": camino sin colisión"); problemas++; }
            if (bases.Length != c.recursos.Length) { Debug.LogError("Nivel " + n + ": faltan piedras de provisiones"); problemas++; }
            foreach (var r in c.recursos)
            {
                if (r == null) { problemas++; continue; }
                var baseCercana = bases.OrderBy(b => (new Vector2(b.position.x, b.position.z) - new Vector2(r.transform.position.x, r.transform.position.z)).sqrMagnitude).FirstOrDefault();
                if (baseCercana == null || Vector2.Distance(new Vector2(baseCercana.position.x, baseCercana.position.z), new Vector2(r.transform.position.x, r.transform.position.z)) > .03f || Mathf.Abs(r.transform.position.y - baseCercana.position.y - baseCercana.lossyScale.y) > .025f)
                { Debug.LogError("Nivel " + n + ": provisión " + r.identificador + " flotando o sin piedra"); problemas++; }
            }
            foreach (var o in objetos.Where(o => o.name == "Roca · apoyada en ladera"))
            {
                var render = o.GetComponent<MeshRenderer>(); if (render == null) continue;
                float suelo = c.terreno.SampleHeight(o.position) + c.terreno.transform.position.y;
                if (render.bounds.min.y > suelo + .08f) { Debug.LogError("Nivel " + n + ": roca flotando en " + o.position); problemas++; }
            }
            llegadaAnterior = c.llegada.position;
            Debug.Log("Nivel " + n + " validado: " + c.acciones.Length + " acciones, " + c.recursos.Length + " provisiones, " + c.vigias.Length + " vigías.");
        }
        if (problemas > 0) throw new System.Exception("Campaña con " + problemas + " problemas estructurales.");
        Debug.Log("CAMPAÑA 07-12: enlaces, objetivos y referencias verificados.");
    }

    [MenuItem("Chasqui/Construir niveles 7 a 12")]
    public static void Crear()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets/Niveles", "CampanaFinal");
        ReforzarNivelSeis();
        bosque = Cargar<TerrainData>("Assets/Niveles/OjosPuma/TerrenoBosque.asset");
        if (bosque == null) throw new System.Exception("Falta el terreno del nivel 6.");
        var escenaSeis = EditorSceneManager.OpenScene("Assets/Scenes/Campana/Nivel06_OjosPuma.unity", OpenSceneMode.Additive);
        var nivelSeis = escenaSeis.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<NivelSeisChaski>(true)).First();
        llegadaSeis = nivelSeis.llegada.position;
        posicionCampamentoSeis = nivelSeis.campamento.position;
        string rutaTambo = Carpeta + "/CampamentoSeis.prefab";
        campamentoSeis = PrefabUtility.SaveAsPrefabAsset(nivelSeis.campamento.gameObject, rutaTambo);
        EditorSceneManager.CloseScene(escenaSeis, true);
        x838 = llegadaSeis.x;
        base838 = bosque.GetInterpolatedHeight((x838 + 110) / 220, (llegadaSeis.z - 525) / 365);
        rocaMat = Cargar<Material>("Assets/Personajes/Chasqui/MaterialPiedra.mat");
        tierraMat = Cargar<Material>("Assets/Niveles/SegundoRecorrido/CaminoTierra.mat");
        cortezaMat = Cargar<Material>("Assets/Niveles/Valle/Corteza.mat");
        hojasMat = Cargar<Material>("Assets/Niveles/Valle/Follaje.mat");
        ichuMat = Cargar<Material>("Assets/Niveles/SegundoRecorrido/PajaVolumen.mat");
        oroMat = Cargar<Material>("Assets/Niveles/OjosPuma/CirculoLlegada.mat");
        aguaMat = Cargar<Material>("Assets/Niveles/SegundoRecorrido/AguaArroyo.mat");
        roca = Cargar<Mesh>("Assets/Niveles/Valle/Roca0.asset");
        tronco = Cargar<Mesh>("Assets/Niveles/Valle/Tronco0.asset");
        copa = Cargar<Mesh>("Assets/Niveles/Valle/Copa0.asset");
        hojasIchu = Cargar<Material>("Assets/Niveles/Valle/Ichu.mat");
        mataIchu = Cargar<Mesh>(Carpeta + "/MataIchu.asset");
        if (mataIchu == null) { mataIchu = CrearMataIchu(); AssetDatabase.CreateAsset(mataIchu, Carpeta + "/MataIchu.asset"); }
        capasTerreno = new[] { bosque.terrainLayers[0] };
        cielo = Cargar<Material>(Carpeta + "/CieloCampana.mat");
        if (cielo == null)
        {
            cielo = new Material(Cargar<Material>("Assets/Niveles/Valle/Cielo.mat")) { name = "Cielo de la campaña" };
            cielo.SetColor("_GroundColor", new Color(.56f, .66f, .72f));
            AssetDatabase.CreateAsset(cielo, Carpeta + "/CieloCampana.mat");
        }
        var anterior = SceneManager.GetActiveScene();
        for (int n = 7; n <= 12; n++) if (Cargar<SceneAsset>(Escena(n)) == null) CrearNivel(n);
        var escenas = EditorBuildSettings.scenes.ToList();
        for (int n = 7; n <= 12; n++) if (!escenas.Any(e => e.path == Escena(n))) escenas.Add(new EditorBuildSettingsScene(Escena(n), true));
        EditorBuildSettings.scenes = escenas.ToArray();
        if (anterior.IsValid() && anterior.isLoaded) SceneManager.SetActiveScene(anterior);
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("CAMPAÑA 07-12: escenas, terrenos y rutas creados.");
    }

    [MenuItem("Chasqui/Mejorar pumas y provisiones del nivel 6")]
    public static void ReforzarNivelSeis()
    {
        var s = EditorSceneManager.OpenScene("Assets/Scenes/Campana/Nivel06_OjosPuma.unity", OpenSceneMode.Additive);
        var nivel = s.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<NivelSeisChaski>(true)).First();
        MejorarAspectoPuma(nivel.puma);
        var extras = new List<PumaBosqueChaski>();
        foreach (int z in new[]{612, 666, 747, 793})
        {
            string nombre = "Puma · acecho " + z;
            var animal = s.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<PumaBosqueChaski>(true)).FirstOrDefault(o => o.name == nombre);
            if (animal == null)
            {
                var copia = Object.Instantiate(nivel.puma.gameObject, nivel.puma.transform.parent);
                copia.name = nombre;
                animal = copia.GetComponent<PumaBosqueChaski>();
            }
            float centro = NivelCincoChaski.Centro(525) + 6 * Mathf.Sin((z - 525) * .024f) + 3 * Mathf.Sin((z - 525) * .059f);
            float x = centro + (z == 612 || z == 747 ? -8 : 9);
            var p = new Vector3(x, 0, z);
            p.y = nivel.bosque.SampleHeight(p) + nivel.bosque.transform.position.y + .42f;
            animal.transform.position = p;
            animal.wayra = nivel.jugador.transform; animal.terreno = nivel.bosque; animal.nivel = nivel;
            MejorarAspectoPuma(animal);
            extras.Add(animal);
        }
        nivel.pumasExtra = extras.ToArray();
        var provisiones = nivel.recursos != null ? nivel.recursos.Where(r => r != null).ToList() : new List<RecursoValleVientos>();
        var modeloPorTipo = s.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<RecursoValleVientos>(true))
            .GroupBy(r => r.tipo).ToDictionary(g => g.Key, g => g.First());
        int[] posiciones = { 568, 592, 625, 649, 676, 704, 731, 758, 787, 812 };
        int[] tipos = { 3, 1, 0, 2, 3, 1, 0, 3, 2, 1 };
        for (int i = 0; i < posiciones.Length; i++)
        {
            string id = "bosque-extra-" + i;
            var existente = provisiones.FirstOrDefault(r => r.identificador == id);
            if (existente != null) continue;
            if (!modeloPorTipo.TryGetValue(tipos[i], out var modelo)) continue;
            float z = posiciones[i];
            float centro = NivelCincoChaski.Centro(525) + 6 * Mathf.Sin((z - 525) * .024f) + 3 * Mathf.Sin((z - 525) * .059f);
            float x = centro + (i % 2 == 0 ? -2.7f : 2.7f);
            var p = new Vector3(x, 0, z); p.y = nivel.bosque.SampleHeight(p) + nivel.bosque.transform.position.y;
            var soporte = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            soporte.name = "Piedra baja para provisión " + i;
            soporte.transform.SetParent(nivel.bosque.transform.parent, true);
            soporte.transform.position = p + Vector3.up * .10f;
            soporte.transform.localScale = new Vector3(.7f, .12f, .58f);
            soporte.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Personajes/Chasqui/MaterialPiedra.mat");
            var objeto = Object.Instantiate(modelo.gameObject, soporte.transform.parent);
            objeto.name = "Provisión visible del bosque " + i;
            objeto.transform.position = p + Vector3.up * .34f;
            var recurso = objeto.GetComponent<RecursoValleVientos>(); recurso.identificador = id;
            objeto.SetActive(true); provisiones.Add(recurso);
        }
        nivel.recursos = provisiones.ToArray();
        foreach (var recurso in nivel.recursos)
        {
            if (recurso == null || recurso.transform.position.z < 525) continue;
            var p = recurso.transform.position;
            p.y = nivel.bosque.SampleHeight(p) + nivel.bosque.transform.position.y;
            string nombre = "Apoyo de piedra · " + recurso.identificador;
            var apoyo = s.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == nombre);
            if (apoyo == null)
            {
                var objeto = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                objeto.name = nombre; objeto.transform.SetParent(nivel.bosque.transform.parent, true);
                objeto.transform.localScale = new Vector3(.66f, .11f, .55f);
                objeto.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Personajes/Chasqui/MaterialPiedra.mat");
                apoyo = objeto.transform;
            }
            apoyo.position = p + Vector3.up * .10f;
            recurso.transform.position = p + Vector3.up * .34f;
        }
        EditorUtility.SetDirty(nivel); EditorSceneManager.SaveScene(s);
        EditorSceneManager.CloseScene(s, true);
    }

    static void MejorarAspectoPuma(PumaBosqueChaski animal)
    {
        Material claro = Cargar<Material>("Assets/Niveles/OjosPuma/Pecho_claro_del_puma.mat");
        Material oscuro = Cargar<Material>("Assets/Niveles/OjosPuma/Ojos_y_sombra_del_puma.mat");
        Material pelaje = Cargar<Material>("Assets/Niveles/OjosPuma/Pelaje_del_puma.mat");
        if (claro == null)
        {
            claro = new Material(Shader.Find("Standard")) { name = "Pecho claro del puma", color = new Color(.75f, .61f, .43f) };
            AssetDatabase.CreateAsset(claro, "Assets/Niveles/OjosPuma/Pecho_claro_del_puma.mat");
        }
        GameObject Detalle(string nombre, PrimitiveType forma, Transform padre, Vector3 posicion, Vector3 escala, Material material)
        {
            var existente = padre.Find(nombre);
            if (existente != null) return existente.gameObject;
            var o = GameObject.CreatePrimitive(forma); o.name = nombre; o.transform.SetParent(padre, false);
            o.transform.localPosition = posicion; o.transform.localScale = escala;
            o.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(o.GetComponent<Collider>());
            return o;
        }
        if (animal.cabeza == null) return;
        var cabeza = animal.cabeza;
        Detalle("Hocico claro izquierdo", PrimitiveType.Sphere, cabeza, new Vector3(-.10f, -.1f, .31f), new Vector3(.2f, .15f, .23f), claro);
        Detalle("Hocico claro derecho", PrimitiveType.Sphere, cabeza, new Vector3(.10f, -.1f, .31f), new Vector3(.2f, .15f, .23f), claro);
        animal.mandibula = Detalle("Mandíbula animada", PrimitiveType.Sphere, cabeza, new Vector3(0, -.20f, .23f), new Vector3(.31f, .11f, .26f), claro).transform;
        Detalle("Pecho claro", PrimitiveType.Sphere, animal.transform, new Vector3(0, .02f, .47f), new Vector3(.48f, .49f, .4f), claro);
        Detalle("Lomo musculoso", PrimitiveType.Sphere, animal.transform, new Vector3(0, .19f, -.34f), new Vector3(.63f, .5f, .64f), pelaje);
        foreach (int lado in new[] { -1, 1 })
        {
            Detalle("Interior oreja " + lado, PrimitiveType.Sphere, cabeza, new Vector3(lado * .18f, .20f, .045f), new Vector3(.10f, .14f, .03f), oscuro);
            Detalle("Bigotera " + lado, PrimitiveType.Sphere, cabeza, new Vector3(lado * .19f, -.09f, .38f), new Vector3(.06f, .04f, .025f), oscuro);
        }
        foreach (var pata in new[] { animal.pataDelanteraIzquierda, animal.pataDelanteraDerecha, animal.pataTraseraIzquierda, animal.pataTraseraDerecha })
        {
            if (pata == null) continue;
            Detalle("Zarpa", PrimitiveType.Sphere, pata, new Vector3(0, -.48f, .10f), new Vector3(.23f, .1f, .28f), pelaje);
            for (int dedo = -1; dedo <= 1; dedo++)
                Detalle("Dedo " + dedo, PrimitiveType.Sphere, pata, new Vector3(dedo * .11f, -.52f, .27f), new Vector3(.09f, .06f, .12f), claro);
        }
        EditorUtility.SetDirty(animal);
    }

    static void CrearNivel(int n)
    {
        numero = n; inicio = Inicio(n); fin = inicio + 310; azar = new System.Random(9000 + n); compuerta = null;
        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneManager.SetActiveScene(escena);
        raiz = new GameObject("Nivel " + n.ToString("00") + " · " + Titulos[n]).transform;
        Terreno(); Sendero(); Decoracion(); ElementosPropios(); Limites(); SolYClima();
        var controlador = new GameObject("Misión " + n.ToString("00") + " · jugabilidad").AddComponent<NivelCampanaChaski>();
        controlador.numero = n; controlador.titulo = Titulos[n]; controlador.objetivo = Objetivos[n];
        controlador.siguienteEscena = n < 12 ? "Nivel" + (n + 1).ToString("00") + "_" + Nombres[n + 1] : "";
        controlador.terreno = terreno; controlador.marY = nivelMar;
        var prefab = Cargar<GameObject>("Assets/Personajes/Chasqui/ChasquiJugadorRealista.prefab");
        var heroe = (GameObject)PrefabUtility.InstantiatePrefab(prefab); heroe.name = "Wayra · jugador";
        heroe.transform.position = Suelo(Centro(inicio), inicio) + Vector3.up * .13f;
        controlador.jugador = heroe.GetComponent<ChasquiMovimiento>();
        var cam = new GameObject("Cámara de juego").AddComponent<Camera>(); cam.tag = "MainCamera"; cam.farClipPlane = 450;
        cam.transform.position = heroe.transform.position + new Vector3(0, 2.3f, -4.5f);
        cam.gameObject.AddComponent<AudioListener>(); cam.gameObject.AddComponent<CamaraChasqui>().objetivo = heroe.transform;
        controlador.vista = cam;
        controlador.inicio = Marcador("Inicio · enlace continuo", Centro(inicio), inicio);
        controlador.llegada = Marcador("Entrega · círculo dorado", Centro(fin - 12), fin - 12);
        Circulo(controlador.llegada.position);
        controlador.controles = new[]{ Marcador("Control · primer tramo", Centro(inicio + 100), inicio + 100), Marcador("Control · segundo tramo", Centro(inicio + 213), inicio + 213) };
        controlador.acciones = CrearAcciones(); controlador.recursos = CrearRecursos(); controlador.vigias = CrearVigias(controlador, prefab);
        if (n == 7) CrearEspinas(controlador);
        if (n == 7) CampamentoDelBosque(prefab);
        if (n >= 9) Posta(inicio - 3, n == 11 ? -8 : 8, "Posta del capítulo anterior");
        if (n == 8 || n == 9 || n == 11 || n == 12) Posta(fin - 15, 8, "Posta del relevo");
        if (n == 10) Posta(fin - 16, -8, "Refugio del valle");
        if (n == 12) { Posta(inicio + 103, -11, "Vivienda de piedra junto al mar"); Posta(inicio + 192, 10, "Puesto de vigía de la costa"); }
        if (n == 12) Persona(Centro(fin - 12) + 3.1f, fin - 12, prefab, "Último relevista · espera el mensaje");
        Carteles(); Sonido(controlador);
        EditorSceneManager.SaveScene(escena, Escena(n));
    }

    static float Centro(float z)
    {
        float eje = x838 + 5 * Mathf.Sin((z - 834.2f) * .012f) + 2.5f * Mathf.Sin((z - 834.2f) * .035f);
        if (numero == 8)
        {
            float curva = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(inicio + 35, inicio + 80, z)) *
                (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(fin - 75, fin - 25, z)));
            eje += 2.2f * Mathf.Sin((z - inicio) * .052f) * curva;
        }
        return eje;
    }
    static float Base(float z)
    {
        float[] cambio = { 0, 5, 36, 45, 13, -10, -14 };
        float tramo = Mathf.Max(0, (z - Inicio(7)) / 310);
        int i = Mathf.Clamp(Mathf.FloorToInt(tramo), 0, 5);
        return base838 + Mathf.Lerp(cambio[i], cambio[i + 1], Mathf.Clamp01(tramo - i));
    }
    static float Altura(float x, float z)
    {
        float d = Mathf.Abs(x - Centro(z));
        float hombro = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(5, 48, d));
        float ruido = Mathf.PerlinNoise(x * .025f + 9, z * .022f);
        float relieve = hombro * (2 + 5 * ruido);
        float identidad = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(inicio + 18, inicio + 58, z)) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(fin - 58, fin - 18, z)));
        if (numero == 8 || numero == 10)
        {
            float pared = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7, 29, d)) * identidad;
            relieve += (x < Centro(z) ? 1 : -1) * pared * (numero == 8 ? 15 + 10 * ruido : 10 + 7 * ruido);
            if (numero == 8 && x > Centro(z))
            {
                float borde = 3.0f + .45f * Mathf.Sin(z * .17f) + .28f * Mathf.Sin(z * .53f);
                float corte = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(borde, borde + 7f, d));
                relieve -= 16 * corte * identidad;
                relieve += (Mathf.PerlinNoise(x * .16f + 7, z * .12f) - .5f) * 3.4f * corte * identidad;
            }
        }
        if (numero == 9) relieve = Mathf.Lerp(relieve, hombro * (1 + 2 * ruido), identidad);
        if (numero == 8 && Mathf.Abs(z - (inicio + 175)) < 3.5f && d < 20) relieve -= 6 * (1 - Mathf.SmoothStep(0, 1, Mathf.Abs(z - (inicio + 175)) / 3.5f));
        if (numero == 11 && d < 21)
        {
            float separacion = Mathf.Abs(z - CauceCentro(x));
            if (separacion < CauceAncho(x)) relieve -= 1.3f * (1 - Mathf.SmoothStep(0, 1, separacion / CauceAncho(x)));
        }
        float alto = Base(z) + relieve + .09f * Mathf.Sin(z * .041f);
        if (numero >= 11)
        {
            float costa = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Inicio(11) + 20, Inicio(11) + 90, z));
            float orilla = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(14, 47, x - Centro(z)));
            alto = Mathf.Lerp(alto, Base(Inicio(11) + 150) - 12.35f, costa * orilla);
        }
        if (numero == 7 && z < inicio + 50)
        {
            float delBosque = bosque.GetInterpolatedHeight((x + 110) / 220, (z - 525) / 365);
            alto = Mathf.Lerp(delBosque, alto, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(inicio + 12, inicio + 50, z)));
        }
        return alto;
    }
    static float CauceCentro(float x) => inicio + 149 + .7f * Mathf.Sin(x * .25f) + .3f * Mathf.Sin(x * .53f);
    static float CauceAncho(float x) => 3.2f + .5f * Mathf.Sin(x * .17f);
    static Vector3 Suelo(float x, float z) => new Vector3(x, terreno.SampleHeight(new Vector3(x, 0, z)) + terreno.transform.position.y, z);
    static TerrainLayer CapaDeRecorrido(int n)
    {
        if (n == 7) return capasTerreno[0];
        string nombre = "Recorrido" + n.ToString("00");
        string ruta = Carpeta + "/" + nombre + ".terrainlayer";
        var existente = Cargar<TerrainLayer>(ruta);
        if (existente != null) return existente;
        Color pasto = new Color(.38f, .47f, .29f);
        Color risco = new Color(.22f, .23f, .23f);
        Color puna = new Color(.63f, .62f, .58f);
        Color costa = new Color(.68f, .58f, .40f);
        Color desde = n == 8 ? pasto : n == 9 ? risco : n == 10 ? puna : n == 11 ? risco : costa;
        Color hasta = n == 8 || n == 10 ? risco : n == 9 ? puna : costa;
        var textura = new Texture2D(256, 512, TextureFormat.RGB24, true);
        for (int y = 0; y < 512; y++) for (int x = 0; x < 256; x++)
        {
            float distancia = y * 340f / 511;
            float avance = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(25, n == 11 ? 130 : 105, distancia));
            float grano = .84f + .16f * Mathf.PerlinNoise(x * .13f, y * .11f);
            float rocaVisible = n == 8 || n == 10 ? avance : n == 9 || n == 11 ? 1 - avance : 0;
            float fractura = .74f + .26f * Mathf.PerlinNoise(x * .32f, y * .24f);
            float estrato = .88f + .12f * Mathf.Sin(y * .21f + 3 * Mathf.PerlinNoise(x * .08f, y * .07f));
            grano *= Mathf.Lerp(1, fractura * estrato, rocaVisible);
            textura.SetPixel(x, y, Color.Lerp(desde, hasta, avance) * grano);
        }
        textura.Apply();
        string imagen = Carpeta + "/" + nombre + ".png";
        File.WriteAllBytes(imagen, textura.EncodeToPNG()); Object.DestroyImmediate(textura);
        AssetDatabase.ImportAsset(imagen);
        var capa = new TerrainLayer { name = nombre, diffuseTexture = Cargar<Texture2D>(imagen), tileSize = new Vector2(160, 340), smoothness = .025f };
        AssetDatabase.CreateAsset(capa, ruta);
        return capa;
    }
    static void Terreno()
    {
        const int res = 257, alfa = 256;
        var capas = new[] { CapaDeRecorrido(numero) };
        var data = new TerrainData { name = "Terreno " + numero, heightmapResolution = res, alphamapResolution = alfa, size = new Vector3(160, 180, 340), terrainLayers = capas };
        var h = new float[res, res];
        for (int z = 0; z < res; z++) for (int x = 0; x < res; x++)
        {
            float xx = -80 + x * 160f / (res - 1), zz = inicio - 15 + z * 340f / (res - 1);
            h[z, x] = Mathf.Clamp01((Altura(xx, zz) + 60) / 180);
        }
        data.SetHeights(0, 0, h);
        var a = new float[alfa, alfa, 1];
        for (int z = 0; z < alfa; z++) for (int x = 0; x < alfa; x++) a[z, x, 0] = 1;
        data.SetAlphamaps(0, 0, a);
        AssetDatabase.CreateAsset(data, Carpeta + "/Terreno" + numero + ".asset");
        var o = Terrain.CreateTerrainGameObject(data); o.name = "Terreno · " + Titulos[numero]; o.transform.SetParent(raiz);
        o.transform.position = new Vector3(-80, -60, inicio - 15); terreno = o.GetComponent<Terrain>(); terreno.drawInstanced = true; terreno.detailObjectDistance = 0;
        nivelMar = Base(Inicio(11) + 150) - 12;
    }
    static void Sendero()
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var tierra = new List<int>(); var piedra = new List<int>();
        for (int i = 0; i <= 630; i++) for (int j = 0; j < 5; j++)
        {
            float z = inicio + i * .5f, u = j / 4f;
            float estrecho = numero == 8 ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(inicio + 45, inicio + 85, z)) *
                (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(fin - 70, fin - 30, z))) : 0;
            float x = Centro(z) + (u * 2 - 1) * Mathf.Lerp(2.1f, 1.45f, estrecho);
            var p = Suelo(x, z); p.y += .045f; v.Add(p); uv.Add(new Vector2(u, z / 3));
            if (i > 0 && j < 4)
            {
                int a = (i - 1) * 5 + j, b = i * 5 + j;
                var triangulos = numero == 8 && z >= inicio + 50 ? piedra : tierra;
                triangulos.AddRange(new[]{a,b,a+1,a+1,b,b+1});
            }
        }
        var m = new Mesh { name = "Sendero continuo " + numero }; m.SetVertices(v); m.SetUVs(0, uv);
        m.subMeshCount = numero == 8 ? 2 : 1;
        m.SetTriangles(tierra, 0);
        if (numero == 8) m.SetTriangles(piedra, 1);
        m.RecalculateNormals();
        AssetDatabase.CreateAsset(m, Carpeta + "/Sendero" + numero + ".asset");
        var o = new GameObject("Camino del Inca · superficie firme"); o.transform.SetParent(raiz); o.AddComponent<MeshFilter>().sharedMesh = m;
        var render = o.AddComponent<MeshRenderer>();
        render.sharedMaterials = numero == 8 ? new[]{tierraMat, rocaMat} : new[]{tierraMat};
        o.AddComponent<MeshCollider>().sharedMesh = m;
    }
    static void Decoracion()
    {
        int arboles = numero == 7 ? 135 : numero == 8 ? 8 : numero == 9 ? 2 : numero == 10 ? 14 : numero == 11 ? 45 : 16;
        for (int i = 0; i < arboles; i++)
        {
            float z = Aleatorio(inicio + 15, fin - 20), x = Centro(z) + (i % 2 == 0 ? -1 : 1) * Aleatorio(8, 52);
            if (ZonaLibre(x, z)) continue;
            Arbol(x, z, Aleatorio(.65f, 1.25f));
        }
        int cantidad = numero == 8 || numero == 9 ? 110 : 80;
        for (int i = 0; i < cantidad; i++)
        {
            float z = Aleatorio(inicio + 13, fin - 17), x = Centro(z) + (i % 2 == 0 ? -1 : 1) * Aleatorio(5, 47);
            if (ZonaLibre(x, z)) continue;
            Roca(x, z, Aleatorio(.55f, 2.4f));
        }
        for (int i = 0; i < 190; i++)
        {
            float z = Aleatorio(inicio + 8, fin - 8), x = Centro(z) + (i % 2 == 0 ? -1 : 1) * Aleatorio(5, 38);
            if (ZonaLibre(x, z)) continue;
            var o = new GameObject("Mata de ichu · hojas flexibles"); o.transform.SetParent(raiz); o.transform.position = Suelo(x, z) - Vector3.up * .025f;
            o.transform.rotation = Quaternion.Euler(0, Aleatorio(0, 360), 0); o.transform.localScale = Vector3.one * Aleatorio(.7f, 1.3f);
            o.AddComponent<MeshFilter>().sharedMesh = mataIchu; o.AddComponent<MeshRenderer>().sharedMaterial = hojasIchu;
            if (i % 4 == 0) o.AddComponent<RamasVientoChaski>();
        }
        if (numero >= 11)
        {
            var agua = Bloque("Mar · horizonte occidental", new Vector3(x838 + 135, nivelMar, inicio + 155), new Vector3(200, .08f, 340), aguaMat, raiz);
            Object.DestroyImmediate(agua.GetComponent<Collider>());
        }
    }
    static Mesh CrearMataIchu()
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        for (int hoja = 0; hoja < 11; hoja++)
        {
            float giro = hoja * Mathf.PI * 2 / 11, largo = .42f + .18f * Mathf.Sin(hoja * 2.4f + 1);
            Vector3 fuera = new Vector3(Mathf.Cos(giro), 0, Mathf.Sin(giro));
            Vector3 lado = new Vector3(-fuera.z, 0, fuera.x);
            int baseIndice = v.Count;
            for (int fila = 0; fila < 4; fila++)
            {
                float u = fila / 3f, ancho = .038f * (1 - u) + .003f;
                Vector3 centro = fuera * (.025f + u * u * .18f) + Vector3.up * (u * largo);
                v.Add(centro - lado * ancho); v.Add(centro + lado * ancho);
                uv.Add(new Vector2(0, u)); uv.Add(new Vector2(1, u));
                if (fila > 0)
                {
                    int a = baseIndice + (fila - 1) * 2, b = a + 2;
                    t.AddRange(new[]{a,b,a+1,a+1,b,b+1,a+1,b,a,b+1,b,a+1});
                }
            }
        }
        var m = new Mesh { name = "Ichu · hojas abiertas" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateNormals();
        return m;
    }
    static bool ZonaLibre(float x, float z)
    {
        float lado = Mathf.Abs(x - Centro(z));
        if (numero >= 11 && x > Centro(z) + 22) return true;
        if (z < inicio + 25 || z > fin - 28) return lado < 13;
        for (int i = 0; i < 3; i++) if (Mathf.Abs(z - (inicio + 62 + i * 89)) < 7 && lado < 10) return true;
        for (int i = 0; i < 3; i++) if (Mathf.Abs(z - (inicio + 32 + i * 109)) < 6 && x < Centro(z) && lado < 9) return true;
        if (numero == 8 && Mathf.Abs(z - (inicio + 175)) < 10 && lado < 8) return true;
        if (numero == 11 && Mathf.Abs(z - (inicio + 149)) < 8 && lado < 14) return true;
        return false;
    }
    static void ElementosPropios()
    {
        if (numero == 8)
        {
            float z = inicio + 175, x = Centro(z), y = Base(z) - .04f;
            PasoDePiedra("Pasarela de la cornisa", x, y, z, 10);
            for (int i = 0; i < 34; i++)
            {
                float bordeZ = inicio + 66 + i * 6.1f + Aleatorio(-2.1f, 2.1f);
                float bordeX = Centro(bordeZ) - Aleatorio(5.4f, 11.6f);
                Roca(bordeX, bordeZ, Aleatorio(1.5f, 4.6f));
            }
            for (int i = 0; i < 12; i++)
            {
                float zFinal = fin - 65 + i * 2.9f + Aleatorio(-1.5f, 1.5f);
                Roca(Centro(zFinal) + (i % 2 == 0 ? -1 : 1) * Aleatorio(7, 17), zFinal, Aleatorio(.8f, 3.1f));
            }
            for (int i = 0; i < 22; i++)
            {
                float bordeZ = inicio + 73 + i * 9.3f;
                Vector3 apoyo = Suelo(Centro(bordeZ) - 2.3f, bordeZ);
                var piedra = Bloque("Piedra del muro de contención", apoyo + new Vector3(0, .12f, 0),
                    new Vector3(Aleatorio(.4f, .8f), .33f, Aleatorio(.7f, 1.4f)), rocaMat, raiz);
                piedra.transform.rotation = Quaternion.Euler(0, Aleatorio(-12, 12), Aleatorio(-7, 7));
            }
            foreach (float lado in new[]{-2.4f, 2.4f})
            {
                Bloque("Amarre de cuerda del paso", new Vector3(x + lado, y + .7f, z - 4), new Vector3(.19f, 1.4f, .19f), cortezaMat, raiz);
                Bloque("Amarre de cuerda del paso", new Vector3(x + lado, y + .7f, z + 4), new Vector3(.19f, 1.4f, .19f), cortezaMat, raiz);
            }
        }
        if (numero == 9)
        {
            Posta(inicio + 165, -8, "Abrigo de piedra contra el viento");
            for (int i = 0; i < 16; i++) Roca(Centro(inicio + 85 + i * 8) + (i % 2 == 0 ? -9 : 9), inicio + 85 + i * 8, Aleatorio(1.2f, 2.7f));
        }
        if (numero == 10)
        {
            for (int i = 0; i < 6; i++)
            {
                float z = inicio + 105 + i * 24, x = Centro(z) + (i % 2 == 0 ? -6 : 6);
                Bloque("Muro bajo · cobertura", Suelo(x, z) + Vector3.up * .62f, new Vector3(3.8f, 1.25f, .7f), rocaMat, raiz);
            }
        }
        if (numero == 11)
        {
            float z = inicio + 149, x = Centro(z), y = Base(z);
            Acequia(x, y);
            PasoDePiedra("Paso sobre la acequia", x, y - .05f, z, 6.4f);
            compuerta = Bloque("Compuerta de fibra trenzada", new Vector3(x + 8, y - .4f, CauceCentro(x + 8)), new Vector3(.16f, .9f, 1.6f), ichuMat, raiz).transform;
            foreach (float dz in new[]{-.85f,.85f}) Bloque("Poste de compuerta", new Vector3(x + 8, y, CauceCentro(x + 8) + dz), new Vector3(.16f, 1.6f, .16f), cortezaMat, raiz);
        }
        if (numero == 12)
        {
            float z = fin - 18, x = Centro(z);
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = Suelo(x + (i - 1.5f) * 2.3f, z + 5);
                Bloque("Piedras de señal de la última posta", p + Vector3.up * .65f, new Vector3(1.35f, 1.3f, 1.1f), rocaMat, raiz);
            }
            var mastil = Suelo(x + 7, z + 4);
            Bloque("Mástil del relevo", mastil + Vector3.up * 2.2f, new Vector3(.24f, 4.4f, .24f), cortezaMat, raiz);
            Bloque("Señal de fibra del relevo", mastil + new Vector3(.8f, 3.8f, 0), new Vector3(1.7f, .8f, .08f), ichuMat, raiz);
        }
    }
    static void Acequia(float xCentro, float y)
    {
        var vertices = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        for (int i = 0; i <= 40; i++)
        {
            float x = xCentro - 20 + i, z = CauceCentro(x), ancho = CauceAncho(x) * .56f;
            vertices.Add(new Vector3(x, y - .8f, z - ancho)); vertices.Add(new Vector3(x, y - .8f, z + ancho));
            uv.Add(new Vector2(i * .2f, 0)); uv.Add(new Vector2(i * .2f, 1));
            if (i > 0) { int a = (i - 1) * 2, b = i * 2; tri.AddRange(new[]{a,a+1,b,a+1,b+1,b}); }
        }
        var m = new Mesh { name = "Acequia de cauce irregular" }; m.SetVertices(vertices); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals();
        AssetDatabase.CreateAsset(m, Carpeta + "/Acequia11.asset");
        var o = new GameObject("Agua de acequia · cauce irregular"); o.transform.SetParent(raiz);
        o.AddComponent<MeshFilter>().sharedMesh = m; o.AddComponent<MeshRenderer>().sharedMaterial = Cargar<Material>("Assets/Niveles/SegundoRecorrido/AguaSierra.mat");
        for (int i = 0; i < 12; i++)
        {
            float x = xCentro - 18 + i * 3.1f, z = CauceCentro(x) + (i % 2 == 0 ? -1 : 1) * (CauceAncho(x) + .9f);
            Roca(x, z, .45f + (i % 3) * .2f);
        }
    }
    static void PasoDePiedra(string nombre, float x, float y, float z, float longitud)
    {
        int piezas = Mathf.CeilToInt(longitud / .9f);
        float largo = longitud / piezas;
        for (int i = 0; i < piezas; i++)
        {
            float zz = z - longitud * .5f + (i + .5f) * largo;
            Bloque(nombre + " · losa " + i, new Vector3(x, y, zz), new Vector3(4.45f, .36f, largo - .035f), rocaMat, raiz);
            if (i % 3 == 0)
            {
                var borde = Bloque("Piedra lateral del paso", new Vector3(x - 2.35f, y + .04f, zz), new Vector3(.35f, .44f, largo + .1f), rocaMat, raiz);
                borde.transform.rotation = Quaternion.Euler(0, -3, 0);
            }
        }
    }
    static void Arbol(float x, float z, float e)
    {
        var root = new GameObject("Árbol · queñua"); root.transform.SetParent(raiz); root.transform.position = Suelo(x, z); root.transform.localScale = Vector3.one * e;
        var t = new GameObject("Tronco"); t.transform.SetParent(root.transform, false); t.AddComponent<MeshFilter>().sharedMesh = tronco; t.AddComponent<MeshRenderer>().sharedMaterial = cortezaMat;
        var c = root.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 1.3f; c.height = 2.6f; c.radius = .22f;
        var f = new GameObject("Follaje al viento"); f.transform.SetParent(root.transform, false); f.AddComponent<MeshFilter>().sharedMesh = copa;
        f.AddComponent<MeshRenderer>().sharedMaterial = hojasMat; f.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.TwoSided;
        f.AddComponent<RamasVientoChaski>();
    }
    static void Roca(float x, float z, float e)
    {
        var b = roca.bounds; var o = new GameObject("Roca · apoyada en ladera"); o.transform.SetParent(raiz);
        o.transform.localScale = new Vector3(e / b.size.x, e * .75f / b.size.y, e / b.size.z);
        float apoyo = Suelo(x, z).y, radio = e * .46f;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4;
            apoyo = Mathf.Min(apoyo, Suelo(x + Mathf.Cos(a) * radio, z + Mathf.Sin(a) * radio).y);
        }
        o.transform.position = new Vector3(x, apoyo - b.min.y * o.transform.localScale.y - .12f, z);
        o.transform.rotation = Quaternion.Euler(0, Aleatorio(0, 360), 0);
        o.AddComponent<MeshFilter>().sharedMesh = roca; o.AddComponent<MeshRenderer>().sharedMaterial = rocaMat;
        var c = o.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size * .82f;
    }
    static void Limites()
    {
        for (float z = inicio; z < fin; z += 10) foreach (int lado in new[]{-1,1})
        {
            Vector3 a = Suelo(Centro(z) + lado * 30, z), b = Suelo(Centro(z + 10) + lado * 30, z + 10);
            var o = new GameObject("Límite invisible · 30 m"); o.transform.SetParent(raiz);
            o.transform.SetPositionAndRotation((a + b) * .5f + Vector3.up * 14, Quaternion.LookRotation(b - a));
            o.AddComponent<BoxCollider>().size = new Vector3(.5f, 35, Vector3.Distance(a, b) + .5f);
        }
        var finO = new GameObject("Límite de la escena"); finO.transform.SetParent(raiz);
        finO.transform.position = Suelo(Centro(fin - 1), fin - 1) + Vector3.up * 10; finO.AddComponent<BoxCollider>().size = new Vector3(80, 30, 1);
    }
    static void SolYClima()
    {
        var sol = new GameObject("Sol · luz de la cordillera").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = numero == 7 ? .9f : 1.15f;
        sol.transform.rotation = Quaternion.Euler(42, -28, 0); sol.shadows = LightShadows.Soft;
        RenderSettings.ambientLight = numero == 9 ? new Color(.52f, .59f, .69f) : new Color(.64f, .65f, .62f);
        RenderSettings.skybox = cielo;
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = numero == 7 ? new Color(.48f, .55f, .53f) : numero == 9 ? new Color(.70f, .78f, .82f) : new Color(.64f, .70f, .72f);
        RenderSettings.fogDensity = numero == 7 ? .011f : numero == 9 ? .007f : .0045f;
    }
    static Transform Marcador(string nombre, float x, float z)
    {
        var o = new GameObject(nombre); o.transform.SetParent(raiz); o.transform.position = Suelo(x, z) + Vector3.up * .08f; return o.transform;
    }
    static void Circulo(Vector3 p)
    {
        var o = new GameObject("Círculo dorado · detenerse para entregar"); o.transform.SetParent(raiz);
        var l = o.AddComponent<LineRenderer>(); l.useWorldSpace = true; l.loop = true; l.positionCount = 49; l.widthMultiplier = .18f; l.sharedMaterial = oroMat;
        for (int i = 0; i < 49; i++) { float a = i * Mathf.PI * 2 / 48; l.SetPosition(i, Suelo(p.x + Mathf.Cos(a) * 1.75f, p.z + Mathf.Sin(a) * 1.75f) + Vector3.up * .12f); }
    }
    static AccionCampanaChaski[] CrearAcciones()
    {
        var lista = new List<AccionCampanaChaski>();
        for (int i = 0; i < 3; i++)
        {
            float z = inicio + 62 + i * 89, x = Centro(z) + (i % 2 == 0 ? 1.8f : -1.8f);
            var o = new GameObject("Acción " + (i + 1) + " · " + Titulos[numero]); o.transform.SetParent(raiz); o.transform.position = Suelo(x, z);
            var a = o.AddComponent<AccionCampanaChaski>(); var partes = Acciones[numero][i].Split('|'); a.titulo = partes[0]; a.relato = partes[1]; a.orden = i; a.pututu = (numero == 7 || numero == 12) && i == 2; a.abrigo = numero == 9 && i == 1;
            if (numero == 11 && i == 1) { a.objetoMovil = compuerta; a.desplazamiento = Vector3.up * 1.5f; }
            bool encuentro = (numero == 8 && i == 0) || (numero == 9 && (i == 0 || i == 2)) || (numero == 10 && i == 2) || (numero == 11 && i == 0);
            if (encuentro) Persona(x + (x > Centro(z) ? 1.3f : -1.3f), z, Cargar<GameObject>("Assets/Personajes/Chasqui/ChasquiJugadorRealista.prefab"), "Habitante · " + a.titulo);
            else
            {
                var monolito = Bloque(numero == 11 && i == 1 ? "Mecanismo de compuerta" : numero == 12 && i == 1 ? "Quipu encontrado" : "Piedra señalada", o.transform.position + Vector3.up * .46f, new Vector3(.7f, .9f, .6f), rocaMat, o.transform);
                monolito.transform.rotation = Quaternion.Euler(0, 24, 0);
            }
            lista.Add(a);
        }
        return lista.ToArray();
    }
    static RecursoValleVientos[] CrearRecursos()
    {
        var lista = new List<RecursoValleVientos>();
        for (int i = 0; i < 18; i++)
        {
            float z = inicio + 14 + i * 16.5f, x = Centro(z) + (i % 2 == 0 ? 1 : -1) * (numero == 8 ? 1.15f : 2.9f);
            Vector3 suelo = Suelo(x, z); var b = roca.bounds;
            var apoyo = new GameObject("Piedra pequeña · apoyo de provisión " + i); apoyo.transform.SetParent(raiz);
            apoyo.transform.localScale = new Vector3(.62f / b.size.x, .24f / b.size.y, .62f / b.size.z);
            apoyo.transform.position = suelo - Vector3.up * (b.min.y * apoyo.transform.localScale.y + .07f);
            apoyo.AddComponent<MeshFilter>().sharedMesh = roca; apoyo.AddComponent<MeshRenderer>().sharedMaterial = rocaMat;
            float cima = apoyo.transform.position.y + b.max.y * apoyo.transform.localScale.y;
            var superficie = GameObject.CreatePrimitive(PrimitiveType.Cylinder); superficie.name = "Superficie estable de la piedra";
            superficie.transform.SetParent(raiz); superficie.transform.position = new Vector3(x, cima, z);
            superficie.transform.localScale = new Vector3(.55f, .035f, .55f); superficie.GetComponent<Renderer>().sharedMaterial = rocaMat;
            var r = AspectoRacionChaski.Crear(Tipos[i % 4], false); r.name = "Provisión " + i + " sobre piedra"; r.transform.SetParent(raiz);
            r.transform.position = new Vector3(x, cima + .038f, z);
            var c = r.GetComponent<RecursoValleVientos>(); if (c == null) c = r.AddComponent<RecursoValleVientos>();
            c.tipo = Tipos[i % 4]; c.identificador = "campana-" + numero + "-" + i; lista.Add(c);
        }
        return lista.ToArray();
    }
    static VigiaCampanaChaski[] CrearVigias(NivelCampanaChaski nivel, GameObject prefab)
    {
        if (numero != 8 && numero != 10 && numero != 12) return new VigiaCampanaChaski[0];
        var lista = new List<VigiaCampanaChaski>();
        int cantidad = numero == 8 ? 6 : numero == 10 ? 8 : 8;
        for (int i = 0; i < cantidad; i++)
        {
            int grupo = i / 3, puesto = i % 3;
            float z = inicio + 100 + grupo * 75 + puesto * 4.5f;
            float x = Centro(z) + (puesto - 1) * (numero == 8 ? .75f : 1.6f);
            var o = (GameObject)PrefabUtility.InstantiatePrefab(prefab); o.name = "Vigía · escucha y patrulla"; o.transform.position = Suelo(x, z) + Vector3.up * .12f;
            o.transform.SetParent(raiz); PrepararNPC(o);
            var v = o.AddComponent<VigiaCampanaChaski>(); v.nivel = nivel; v.wayra = nivel.jugador.transform; v.recorrido = numero == 8 ? .5f : 2.5f;
            VestirEnemigo(o, v); lista.Add(v);
        }
        return lista.ToArray();
    }
    static void CrearEspinas(NivelCampanaChaski nivel)
    {
        for (int i = 0; i < 12; i++)
        {
            float z = inicio + 73 + i * 17.2f;
            int lado = i % 2 == 0 ? -1 : 1;
            Vector3 p = Suelo(Centro(z) + lado * 2.65f, z);
            var raizEspina = new GameObject("Espinas · borde de la senda"); raizEspina.transform.SetParent(raiz); raizEspina.transform.position = p;
            var trigger = raizEspina.AddComponent<BoxCollider>(); trigger.isTrigger = true;
            trigger.center = new Vector3(0, .43f, 0); trigger.size = new Vector3(.95f, .85f, 1.25f);
            var amenaza = raizEspina.AddComponent<EspinasCampanaChaski>(); amenaza.nivel = nivel;
            var matEspina = MaterialEnemigo("Espina natural", new Color(.24f, .28f, .12f));
            var matHoja = MaterialEnemigo("Hoja de espino", new Color(.18f, .32f, .14f));
            var mata = GameObject.CreatePrimitive(PrimitiveType.Sphere); mata.name = "Matorral espinoso"; mata.transform.SetParent(raizEspina.transform, false);
            mata.transform.localPosition = new Vector3(0, .26f, 0); mata.transform.localScale = new Vector3(.75f, .48f, .82f);
            mata.GetComponent<Renderer>().sharedMaterial = matHoja; Object.DestroyImmediate(mata.GetComponent<Collider>());
            for (int j = 0; j < 7; j++)
            {
                var rama = GameObject.CreatePrimitive(PrimitiveType.Cylinder); rama.name = "Rama con espinas";
                rama.transform.SetParent(raizEspina.transform, false);
                rama.transform.localPosition = new Vector3((j - 3) * .12f, .40f, (j % 2 == 0 ? -.16f : .17f));
                rama.transform.localScale = new Vector3(.025f, .35f + (j % 3) * .07f, .025f);
                rama.transform.localRotation = Quaternion.Euler((j % 2 == 0 ? 25 : -20), 0, lado * (j - 3) * 12);
                rama.GetComponent<Renderer>().sharedMaterial = matEspina;
                Object.DestroyImmediate(rama.GetComponent<Collider>());
                for (int k = 0; k < 3; k++)
                {
                    var punta = GameObject.CreatePrimitive(PrimitiveType.Capsule); punta.name = "Púa afilada";
                    punta.transform.SetParent(rama.transform, false); punta.transform.localPosition = new Vector3((k % 2 == 0 ? 1 : -1) * .75f, -.45f + k * .42f, 0);
                    punta.transform.localScale = new Vector3(.45f, .22f, .45f);
                    punta.transform.localRotation = Quaternion.Euler(0, 0, k % 2 == 0 ? -55 : 55);
                    punta.GetComponent<Renderer>().sharedMaterial = matEspina; Object.DestroyImmediate(punta.GetComponent<Collider>());
                }
            }
        }
    }

    static Material MaterialEnemigo(string nombre, Color color)
    {
        string ruta = Carpeta + "/" + nombre.Replace(' ', '_') + ".mat";
        var mat = Cargar<Material>(ruta);
        if (mat == null) { mat = new Material(Shader.Find("Standard")) { name = nombre, color = color }; AssetDatabase.CreateAsset(mat, ruta); }
        return mat;
    }

    static void VestirEnemigo(GameObject o, VigiaCampanaChaski v)
    {
        // Los vigías visten túnica de trabajo oscura, sin la lliclla del chaski.
        foreach (var capa in o.GetComponentsInChildren<Cloth>(true)) capa.gameObject.SetActive(false);
        foreach (var t in o.GetComponentsInChildren<Transform>(true))
            if (t.name.Contains("Amarre de la lliclla")) t.gameObject.SetActive(false);
        foreach (var b in o.GetComponentsInChildren<CapaFisicaChasqui>(true)) b.enabled = false;
        var tela = MaterialEnemigo("Tunica de vigia", new Color(.30f, .27f, .20f));
        var cinta = MaterialEnemigo("Cinturon de vigia", new Color(.18f, .12f, .08f));
        var metal = MaterialEnemigo("Piedra pulida del arma", new Color(.20f, .21f, .19f));
        var torso = GameObject.CreatePrimitive(PrimitiveType.Cylinder); torso.name = "Túnica corta del vigía";
        torso.transform.SetParent(o.transform, false); torso.transform.localPosition = new Vector3(0, 1.15f, 0);
        torso.transform.localScale = new Vector3(.43f, .38f, .29f); torso.GetComponent<Renderer>().sharedMaterial = tela;
        Object.DestroyImmediate(torso.GetComponent<Collider>());
        var cinto = GameObject.CreatePrimitive(PrimitiveType.Cylinder); cinto.name = "Cinturón tejido";
        cinto.transform.SetParent(o.transform, false); cinto.transform.localPosition = new Vector3(0, .94f, 0);
        cinto.transform.localScale = new Vector3(.45f, .055f, .32f); cinto.GetComponent<Renderer>().sharedMaterial = cinta;
        Object.DestroyImmediate(cinto.GetComponent<Collider>());
        var brazo = o.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "upper_arm.R" || t.name == "arm.R");
        if (brazo == null) brazo = o.transform;
        v.brazoArma = brazo;
        var mango = GameObject.CreatePrimitive(PrimitiveType.Cylinder); mango.name = "Mango de hacha de piedra";
        mango.transform.SetParent(brazo, false); mango.transform.localPosition = new Vector3(.08f, -.55f, .05f);
        mango.transform.localScale = new Vector3(.045f, .36f, .045f); mango.GetComponent<Renderer>().sharedMaterial = cinta;
        Object.DestroyImmediate(mango.GetComponent<Collider>());
        var cabeza = GameObject.CreatePrimitive(PrimitiveType.Cube); cabeza.name = "Cabeza de hacha de piedra";
        cabeza.transform.SetParent(mango.transform, false); cabeza.transform.localPosition = new Vector3(0, .8f, 0);
        cabeza.transform.localScale = new Vector3(4.5f, .35f, 1.6f); cabeza.GetComponent<Renderer>().sharedMaterial = metal;
        Object.DestroyImmediate(cabeza.GetComponent<Collider>());
    }
    static void Posta(float z, float lado, string nombre)
    {
        float x = Centro(z) + lado; Vector3 p = Suelo(x, z);
        var o = new GameObject(nombre); o.transform.SetParent(raiz); o.transform.position = p;
        Bloque("Cimiento de piedra enterrado", p - Vector3.up * .55f, new Vector3(6, 1.4f, 5), rocaMat, o.transform);
        foreach (float dx in new[]{-2.7f,2.7f})
        {
            Bloque("Pared de piedra", p + new Vector3(dx, 1.1f, 0), new Vector3(.55f, 2.1f, 4.8f), rocaMat, o.transform);
            var techo = Bloque("Techo de ichu trenzado", p + new Vector3(dx * .55f, 2.4f, 0), new Vector3(3.5f, .22f, 5.7f), ichuMat, o.transform);
            techo.transform.rotation = Quaternion.Euler(0, 0, dx > 0 ? -26 : 26);
        }
        Bloque("Pared trasera", p + new Vector3(0, 1.1f, 2.2f), new Vector3(5.7f, 2.1f, .5f), rocaMat, o.transform);
    }
    static void CampamentoDelBosque(GameObject prefab)
    {
        if (campamentoSeis == null) throw new System.Exception("Falta el tambo original del nivel 6.");
        var camp = (GameObject)PrefabUtility.InstantiatePrefab(campamentoSeis);
        camp.name = "Campamento original · continuidad exacta del nivel 6";
        camp.transform.position = posicionCampamentoSeis;
        camp.transform.SetParent(raiz, true);
        // El tambo conserva su aspecto, pero el círculo de entrega pertenece
        // únicamente al final del nivel anterior.
        foreach (var linea in camp.GetComponentsInChildren<LineRenderer>(true))
            if (linea.gameObject.name.Contains("Círculo dorado")) Object.DestroyImmediate(linea.gameObject);
    }
    static void Persona(float x, float z, GameObject prefab, string nombre)
    {
        var o = (GameObject)PrefabUtility.InstantiatePrefab(prefab); o.name = nombre;
        o.transform.position = Suelo(x, z) + Vector3.up * .12f;
        o.transform.rotation = Quaternion.Euler(0, 180, 0); o.transform.SetParent(raiz);
        PrepararNPC(o);
    }
    static void PrepararNPC(GameObject o)
    {
        foreach (var b in o.GetComponentsInChildren<MonoBehaviour>())
            if (b != null && !(b is CabelloMallaChasqui) && !(b is CabelloDinamicoChasqui) && !(b is CapaFisicaChasqui) && !(b is RopaDinamicaChasqui) && !(b is TelaCapaSinCruces) && !(b is VolumenTelaChasqui) && !(b is PosturaNaturalChasqui)) b.enabled = false;
        var cc = o.GetComponent<CharacterController>(); if (cc != null) cc.enabled = false;
        var c = o.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 1; c.height = 1.9f; c.radius = .35f;
    }
    static GameObject Bloque(string nombre, Vector3 p, Vector3 escala, Material mat, Transform padre)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = nombre; o.transform.SetParent(padre); o.transform.position = p;
        o.transform.localScale = escala; o.GetComponent<Renderer>().sharedMaterial = mat; return o;
    }
    static void Carteles()
    {
        foreach (int i in new[]{0,1,2})
        {
            float z = inicio + 32 + i * 109, x = Centro(z) - 4.8f; Vector3 p = Suelo(x, z);
            var root = new GameObject("Letrero tallado · ruta"); root.transform.SetParent(raiz); root.transform.position = p;
            Bloque("Poste", p + Vector3.up * 1.05f, new Vector3(.15f, 2.1f, .15f), cortezaMat, root.transform);
            Bloque("Tabla", p + Vector3.up * 1.9f, new Vector3(2.4f, .75f, .12f), cortezaMat, root.transform);
            var texto = new GameObject("Letras talladas"); texto.transform.SetParent(root.transform); texto.transform.position = p + new Vector3(0, 1.91f, -.075f);
            texto.transform.rotation = Quaternion.identity;
            var m = texto.AddComponent<TextMesh>(); m.text = i == 0 ? "RUTA " + numero.ToString("00") + "\n" + (numero == 7 ? "NEBLINA" : numero == 8 ? "RISCOS" : numero == 9 ? "PUNA" : numero == 10 ? "DESCENSO" : numero == 11 ? "LOMAS" : "LA POSTA") : i == 1 ? "SIGUE EL\nSENDERO" : "POSTA\nADELANTE";
            m.anchor = TextAnchor.MiddleCenter; m.characterSize = .15f; m.fontSize = 32; texto.AddComponent<TextoCartelChasqui>();
        }
    }
    static void Sonido(NivelCampanaChaski nivel)
    {
        var a = nivel.gameObject.AddComponent<AudioPrimeraMision>();
        a.musica = Cargar<AudioClip>("Assets/Audio/Nivel01/Musica/Pan-mart.ogg");
        a.ambiente = Cargar<AudioClip>("Assets/Audio/Nivel01/Ambiente/Viento-arboles-aves.mp3");
        a.pututu = Cargar<AudioClip>("Assets/Audio/Nivel01/Pututu/Caracola-RoofDog.mp3"); nivel.pututu = a.pututu;
        a.pasosTierra = new[]{ Cargar<AudioClip>("Assets/Audio/Nivel01/Pasos/Tierra/Paso_01.ogg"), Cargar<AudioClip>("Assets/Audio/Nivel01/Pasos/Tierra/Paso_02.ogg") };
        a.pasosPiedra = new[]{ Cargar<AudioClip>("Assets/Audio/Nivel01/Pasos/Piedra/Paso_01.ogg"), Cargar<AudioClip>("Assets/Audio/Nivel01/Pasos/Piedra/Paso_02.ogg") };
    }
}
