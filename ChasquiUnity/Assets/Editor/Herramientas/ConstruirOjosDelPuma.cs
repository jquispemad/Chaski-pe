using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ConstruirOjosDelPuma
{
    public const string Ruta = "Assets/Scenes/Campana/Nivel06_OjosPuma.unity";
    const string Carpeta = "Assets/Niveles/OjosPuma";
    static Terrain terreno, anterior;
    static Transform mundo;
    static Material piedra, camino, tronco, hojas, paja, pelaje, oscuro, vientre, hocico, interiorOreja;
    static Mesh roca, troncoMesh, copaMesh;
    static float inicioX;

    [InitializeOnLoadMethod]
    static void Preparar() => EditorApplication.delayCall += () => { if (!EditorApplication.isPlayingOrWillChangePlaymode && AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta) == null) Crear(); };

    [MenuItem("Chasqui/Abrir nivel 6 · Los ojos del puma")]
    public static void Abrir()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta) == null) Crear();
        EditorSceneManager.OpenScene(Ruta);
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta);
    }

    static T Cargar<T>(string ruta) where T : Object => AssetDatabase.LoadAssetAtPath<T>(ruta);
    static float Centro(float z) => z <= 525 ? NivelCincoChaski.Centro(z) : inicioX + 6 * Mathf.Sin((z - 525) * .024f) + 3 * Mathf.Sin((z - 525) * .059f);
    static float Alto(float x, float z)
    {
        float borde = anterior.SampleHeight(new Vector3(x, 0, 524.8f)) + anterior.transform.position.y;
        float distancia = Mathf.Abs(x - Centro(z));
        float ladera = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7, 55, distancia));
        float entrada = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(525, 555, z));
        return borde + (z - 525) * .019f + entrada * ladera * (2.5f + 5 * Mathf.PerlinNoise(x * .035f + 7, z * .028f));
    }
    static Vector3 Piso(float x, float z)
    {
        float y = z < 525 ? anterior.SampleHeight(new Vector3(x, 0, z)) + anterior.transform.position.y : terreno.SampleHeight(new Vector3(x, 0, z)) + terreno.transform.position.y;
        return new Vector3(x, y, z);
    }

    public static void Crear()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || Cargar<SceneAsset>(Ruta) != null) return;
        if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets/Niveles", "OjosPuma");
        if (!AssetDatabase.CopyAsset(ConstruirMontanaSagrada.Ruta, Ruta)) throw new System.Exception("No se pudo copiar el final del nivel 5 para el inicio del bosque.");
        var escenaAnterior = SceneManager.GetActiveScene();
        var e = EditorSceneManager.OpenScene(Ruta, OpenSceneMode.Additive);
        SceneManager.SetActiveScene(e);
        var fuente = e.GetRootGameObjects().Select(o => o.GetComponent<NivelCincoChaski>()).First(o => o != null);
        anterior = e.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Terrain>()).First();
        inicioX = NivelCincoChaski.Centro(525);
        piedra = Cargar<Material>("Assets/Personajes/Chasqui/MaterialPiedra.mat");
        camino = Cargar<Material>("Assets/Niveles/SegundoRecorrido/CaminoTierra.mat");
        tronco = Cargar<Material>("Assets/Niveles/Valle/Corteza.mat");
        hojas = Cargar<Material>("Assets/Niveles/Valle/Follaje.mat");
        paja = Cargar<Material>("Assets/Niveles/SegundoRecorrido/PajaVolumen.mat");
        roca = Cargar<Mesh>("Assets/Niveles/Valle/Roca0.asset");
        troncoMesh = Cargar<Mesh>("Assets/Niveles/Valle/Tronco0.asset");
        copaMesh = Cargar<Mesh>("Assets/Niveles/Valle/Copa0.asset");
        pelaje = Material("Pelaje del puma", new Color(.59f, .38f, .20f));
        oscuro = Material("Ojos y sombra del puma", new Color(.12f, .09f, .055f));
        vientre = Material("Pecho claro del puma", new Color(.72f, .58f, .39f));
        hocico = Material("Hocico claro del puma", new Color(.79f, .69f, .53f));
        interiorOreja = Material("Interior oscuro de oreja", new Color(.31f, .18f, .13f));

        // La zona de llegada del nivel 5 permanece en sus coordenadas originales.
        var nivel = fuente.gameObject.AddComponent<NivelSeisChaski>();
        nivel.jugador = fuente.jugador; nivel.vista = fuente.vista;
        nivel.inicio = fuente.circulo; nivel.inicio.gameObject.SetActive(false);
        nivel.piedraMaterial = piedra;
        nivel.jugador.name = "Wayra · bosque del puma";
        fuente.gameObject.name = "Misión 06 · los ojos del puma";
        Object.DestroyImmediate(fuente);
        foreach (var o in e.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Transform>(true)))
            if (o.name == "Límite de posta" || o.name == "Límite de salida") o.gameObject.SetActive(false);

        mundo = new GameObject("Nivel 06 · bosque y campamento").transform;
        CrearTerreno(); nivel.bosque = terreno; CrearSendero(); CrearBosque(); CrearRocas(); CrearLimites(); CrearCampamento(nivel); CrearPuma(nivel);
        nivel.controles = new[] { Marcador("Control · entrada del bosque", 580), Marcador("Control · antes del puma", 635), Marcador("Control · claro seguro", 770) };
        CrearRaciones(nivel);
        var ambiente = new GameObject("Audio · viento entre árboles").AddComponent<AudioSource>(); ambiente.transform.position = Piso(Centro(670), 670);
        ambiente.clip = Cargar<AudioClip>("Assets/Audio/Nivel01/Ambiente/Viento-arboles-aves.mp3"); ambiente.loop = true; ambiente.playOnAwake = true; ambiente.spatialBlend = 0; ambiente.volume = .045f;
        RenderSettings.fog = true; RenderSettings.fogDensity = .011f; RenderSettings.fogColor = new Color(.55f, .62f, .59f);
        EditorSceneManager.SaveScene(e);
        var escenas = EditorBuildSettings.scenes.ToList();
        if (!escenas.Any(s => s.path == Ruta)) escenas.Add(new EditorBuildSettingsScene(Ruta, true));
        EditorBuildSettings.scenes = escenas.ToArray();
        EditorSceneManager.playModeStartScene = Cargar<SceneAsset>(Ruta);
        AssetDatabase.SaveAssets();
        if (escenaAnterior.IsValid() && escenaAnterior.isLoaded) SceneManager.SetActiveScene(escenaAnterior);
        EditorSceneManager.CloseScene(e, true);
        RepararNivelSeis.Reparar();
        Debug.Log("NIVEL06_CREADO: enlace con el nivel 5, bosque, puma, campamento, controles y provisiones.");
    }

    static Material Material(string nombre, Color color)
    {
        var m = new Material(Shader.Find("Standard")) { name = nombre, color = color, enableInstancing = true };
        AssetDatabase.CreateAsset(m, Carpeta + "/" + nombre.Replace(' ', '_') + ".mat"); return m;
    }
    static void CrearTerreno()
    {
        var data = new TerrainData { name = "Bosque andino", heightmapResolution = 513, alphamapResolution = 256, size = new Vector3(220, 100, 365), terrainLayers = anterior.terrainData.terrainLayers };
        var h = new float[513, 513];
        for (int z = 0; z < 513; z++) for (int x = 0; x < 513; x++)
        {
            float xx = -110 + x * 220f / 512, zz = 525 + z * 365f / 512;
            h[z, x] = Mathf.Clamp01(Alto(xx, zz) / 100f);
        }
        data.SetHeights(0, 0, h);
        var capas = new float[256, 256, data.terrainLayers.Length];
        for (int z = 0; z < 256; z++) for (int x = 0; x < 256; x++)
        {
            float xx = -110 + x * 220f / 255, zz = 525 + z * 365f / 255;
            float sendero = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.8f, 3.2f, Mathf.Abs(xx - Centro(zz))));
            capas[z, x, 0] = 1 - sendero; capas[z, x, 1] = sendero;
        }
        data.SetAlphamaps(0, 0, capas);
        AssetDatabase.CreateAsset(data, Carpeta + "/TerrenoBosque.asset");
        var o = Terrain.CreateTerrainGameObject(data); o.name = "Terreno · bosque andino"; o.transform.SetParent(mundo); o.transform.position = new Vector3(-110, 0, 525);
        terreno = o.GetComponent<Terrain>(); terreno.materialTemplate = anterior.materialTemplate; terreno.drawInstanced = true; terreno.detailObjectDistance = 0;
    }
    static void CrearSendero()
    {
        var vertices = new List<Vector3>(); var uv = new List<Vector2>(); var triangulos = new List<int>();
        for (int i = 0; i <= 680; i++) for (int j = 0; j < 7; j++)
        {
            float z = 510 + i * .5f, u = j / 6f, x = Centro(z) + (u * 2 - 1) * 1.9f;
            var p = Piso(x, z); p.y += .055f; vertices.Add(p); uv.Add(new Vector2(u, z / 3));
            if (i == 0 || j == 6) continue;
            int a = (i - 1) * 7 + j, b = i * 7 + j; triangulos.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
        }
        var mesh = new Mesh { name = "Sendero continuo del bosque" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangulos, 0); mesh.SetUVs(0, uv); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, Carpeta + "/SenderoBosque.asset");
        var o = new GameObject("Sendero · tierra y piedra"); o.transform.SetParent(mundo); o.AddComponent<MeshFilter>().sharedMesh = mesh; o.AddComponent<MeshRenderer>().sharedMaterial = camino; o.AddComponent<MeshCollider>().sharedMesh = mesh;
    }
    static void CrearBosque()
    {
        var azar = new System.Random(616);
        for (int i = 0; i < 145; i++)
        {
            float z = 534 + (float)azar.NextDouble() * 295;
            float lado = (i % 2 == 0 ? -1 : 1) * (7 + (float)azar.NextDouble() * 39);
            if (z > 813 && Mathf.Abs(lado) < 14) continue;
            float x = Centro(z) + lado; Vector3 p = Piso(x, z); float escala = .75f + (float)azar.NextDouble() * .7f;
            var root = new GameObject("Árbol · queñua del bosque"); root.transform.SetParent(mundo); root.transform.position = p; root.transform.localScale = Vector3.one * escala;
            var t = new GameObject("Tronco"); t.transform.SetParent(root.transform, false); t.AddComponent<MeshFilter>().sharedMesh = troncoMesh; t.AddComponent<MeshRenderer>().sharedMaterial = tronco;
            var c = root.AddComponent<CapsuleCollider>(); c.center = Vector3.up * 1.3f; c.height = 2.6f; c.radius = .23f;
            var copa = new GameObject("Follaje"); copa.transform.SetParent(root.transform, false); copa.AddComponent<MeshFilter>().sharedMesh = copaMesh;
            var r = copa.AddComponent<MeshRenderer>(); r.sharedMaterial = hojas; r.shadowCastingMode = ShadowCastingMode.TwoSided;
            if (i % 4 == 0) copa.AddComponent<RamasVientoChaski>();
        }
    }
    static void CrearRocas()
    {
        var azar = new System.Random(617); var b = roca.bounds;
        for (int i = 0; i < 100; i++)
        {
            float z = 535 + (float)azar.NextDouble() * 305;
            float lado = (i % 2 == 0 ? -1 : 1) * (3.9f + (float)azar.NextDouble() * 34);
            if (z > 818 && Mathf.Abs(lado) < 10) continue;
            float x = Centro(z) + lado, ancho = .8f + (float)azar.NextDouble() * 2.8f, alto = .55f + (float)azar.NextDouble() * 2.1f;
            var o = new GameObject("Roca · cobertura del bosque"); o.transform.SetParent(mundo); o.transform.rotation = Quaternion.Euler(0, (float)azar.NextDouble() * 360, 0);
            o.transform.localScale = new Vector3(ancho / b.size.x, alto / b.size.y, ancho * .9f / b.size.z);
            o.AddComponent<MeshFilter>().sharedMesh = roca; o.AddComponent<MeshRenderer>().sharedMaterial = piedra;
            var p = Piso(x, z); o.transform.position = p - Vector3.up * (b.min.y * o.transform.localScale.y + .14f);
            var c = o.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size;
        }
    }
    static void CrearLimites()
    {
        for (int z = 525; z < 855; z += 6) foreach (int lado in new[] { -1, 1 })
        {
            var a = Piso(Centro(z) + lado * 31, z); var b = Piso(Centro(z + 6) + lado * 31, z + 6);
            var o = new GameObject("Barrera invisible · 30 m del sendero"); o.transform.SetParent(mundo); o.transform.SetPositionAndRotation((a + b) * .5f + Vector3.up * 12, Quaternion.LookRotation(b - a));
            o.AddComponent<BoxCollider>().size = new Vector3(.5f, 35, Vector3.Distance(a, b) + .5f);
        }
        var final = new GameObject("Límite del bosque"); final.transform.SetParent(mundo); final.transform.position = Piso(Centro(856), 856) + Vector3.up * 10;
        final.AddComponent<BoxCollider>().size = new Vector3(100, 30, 1);
    }
    static Transform Marcador(string nombre, float z)
    {
        var o = new GameObject(nombre); o.transform.SetParent(mundo); o.transform.position = Piso(Centro(z), z) + Vector3.up * .08f; return o.transform;
    }
    static void CrearCampamento(NivelSeisChaski nivel)
    {
        float z = 838, x = Centro(z) + 5; Vector3 p = Piso(x, z);
        var camp = new GameObject("Campamento · guardián del sendero"); camp.transform.SetParent(mundo); camp.transform.position = p;
        nivel.campamento = camp.transform;
        Bloque("Suelo de piedra", p + Vector3.up * .08f, new Vector3(6, .15f, 5), piedra, camp.transform);
        foreach (float lado in new[] { -1.5f, 1.5f })
        {
            Bloque("Pilar de piedra", p + new Vector3(lado, 1.05f, 1.7f), new Vector3(.55f, 2.1f, .55f), piedra, camp.transform);
            var techo = Bloque("Techo de ichu", p + new Vector3(lado * .55f, 2.2f, 1.7f), new Vector3(2.6f, .22f, 4.5f), paja, camp.transform);
            techo.transform.rotation = Quaternion.Euler(0, 0, lado > 0 ? -26 : 26);
        }
        var prefab = Cargar<GameObject>("Assets/Personajes/Chasqui/ChasquiJugadorRealista.prefab");
        var npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab); npc.name = "Guardián · campamento del bosque"; npc.transform.position = p + new Vector3(0, .12f, 2.4f);
        npc.transform.rotation = Quaternion.Euler(0, 180, 0); npc.transform.SetParent(camp.transform, true);
        foreach (var c in npc.GetComponentsInChildren<MonoBehaviour>()) if (c != null && !(c is CabelloMallaChasqui) && !(c is CabelloDinamicoChasqui) && !(c is CapaFisicaChasqui) && !(c is RopaDinamicaChasqui) && !(c is TelaCapaSinCruces)) c.enabled = false;
        var cc = npc.GetComponent<CharacterController>(); if (cc != null) cc.enabled = false;
        nivel.guardia = npc.transform;
    }
    static GameObject Bloque(string nombre, Vector3 p, Vector3 escala, Material mat, Transform padre)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = nombre; o.transform.SetParent(padre); o.transform.position = p; o.transform.localScale = escala; o.GetComponent<Renderer>().sharedMaterial = mat; return o;
    }
    static void CrearRaciones(NivelSeisChaski nivel)
    {
        // Los modelos de comida ya existen en la escena copiada: se reutilizan como prefabs de ocasión.
        var modelos = mundo.gameObject.scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<RecursoValleVientos>(true)).GroupBy(r => r.tipo).ToDictionary(g => g.Key, g => g.First());
        var lista = new List<RecursoValleVientos>(); float[] z = { 555, 608, 662, 722, 790, 824 }; int[] tipos = { 1, 3, 0, 2, 3, 1 };
        for (int i = 0; i < z.Length; i++)
        {
            if (!modelos.TryGetValue(tipos[i], out var baseRacion)) continue;
            var o = Object.Instantiate(baseRacion.gameObject, mundo); o.name = "Provisión del bosque · " + i;
            float x = Centro(z[i]) + (i % 2 == 0 ? -2.8f : 2.8f); o.transform.position = Piso(x, z[i]) + Vector3.up * .5f;
            var r = o.GetComponent<RecursoValleVientos>(); r.identificador = "bosque-" + i; o.SetActive(true); lista.Add(r);
        }
        nivel.recursos = lista.ToArray();
    }
    static GameObject Parte(string nombre, PrimitiveType forma, Transform padre, Vector3 p, Vector3 escala, Material mat)
    {
        var o = GameObject.CreatePrimitive(forma); o.name = nombre; o.transform.SetParent(padre, false); o.transform.localPosition = p; o.transform.localScale = escala;
        o.GetComponent<Renderer>().sharedMaterial = mat; Object.DestroyImmediate(o.GetComponent<Collider>()); return o;
    }
    static void CrearPuma(NivelSeisChaski nivel)
    {
        float z = 690; var root = new GameObject("Puma · guardián del bosque"); root.transform.SetParent(mundo); root.transform.position = Piso(Centro(z) + 8, z) + Vector3.up * .42f;
        root.transform.rotation = Quaternion.Euler(0, 210, 0);
        var ai = root.AddComponent<PumaBosqueChaski>(); ai.wayra = nivel.jugador.transform; ai.terreno = terreno; ai.nivel = nivel; nivel.puma = ai;
        var c = root.AddComponent<CapsuleCollider>(); c.direction = 2; c.center = new Vector3(0, .1f, 0); c.height = 1.5f; c.radius = .38f;
        ai.cuerpo = Parte("Cuerpo · respiración", PrimitiveType.Capsule, root.transform, new Vector3(0, .12f, 0), new Vector3(.65f, .76f, .56f), pelaje).transform;
        ai.cuerpo.localRotation = Quaternion.Euler(90, 0, 0);
        Parte("Pecho y garganta", PrimitiveType.Sphere, root.transform, new Vector3(0, .02f, .48f), new Vector3(.48f, .53f, .39f), vientre);
        Parte("Lomo musculoso", PrimitiveType.Sphere, root.transform, new Vector3(0, .22f, -.35f), new Vector3(.64f, .51f, .66f), pelaje);
        ai.cabeza = Parte("Cabeza · atención", PrimitiveType.Sphere, root.transform, new Vector3(0, .32f, .81f), new Vector3(.48f, .42f, .46f), pelaje).transform;
        Parte("Hocico izquierdo", PrimitiveType.Sphere, ai.cabeza, new Vector3(-.10f, -.10f, .29f), new Vector3(.20f, .16f, .23f), hocico);
        Parte("Hocico derecho", PrimitiveType.Sphere, ai.cabeza, new Vector3(.10f, -.10f, .29f), new Vector3(.20f, .16f, .23f), hocico);
        ai.mandibula = Parte("Mandíbula · mordida", PrimitiveType.Sphere, ai.cabeza, new Vector3(0, -.19f, .22f), new Vector3(.29f, .10f, .28f), vientre).transform;
        Parte("Nariz", PrimitiveType.Sphere, ai.cabeza, new Vector3(0, -.04f, .42f), new Vector3(.13f, .08f, .08f), oscuro);
        foreach (int lado in new[] { -1, 1 })
        {
            Parte("Oreja", PrimitiveType.Sphere, ai.cabeza, new Vector3(lado * .18f, .19f, -.03f), new Vector3(.17f, .22f, .13f), pelaje);
            Parte("Interior de oreja", PrimitiveType.Sphere, ai.cabeza, new Vector3(lado * .18f, .20f, .045f), new Vector3(.10f, .14f, .03f), interiorOreja);
            Parte("Ojo", PrimitiveType.Sphere, ai.cabeza, new Vector3(lado * .16f, .055f, .35f), new Vector3(.07f, .045f, .05f), oscuro);
            Parte("Bigotera", PrimitiveType.Sphere, ai.cabeza, new Vector3(lado * .18f, -.10f, .39f), new Vector3(.07f, .04f, .025f), oscuro);
            foreach (int delantero in new[] { -1, 1 })
            {
                var pata = new GameObject("Pata · articulación").transform; pata.SetParent(root.transform, false); pata.localPosition = new Vector3(lado * .28f, -.12f, delantero * .48f);
                Parte("Pata", PrimitiveType.Capsule, pata, new Vector3(0, -.25f, 0), new Vector3(.18f, .3f, .18f), pelaje);
                Parte("Zarpa", PrimitiveType.Sphere, pata, new Vector3(0, -.48f, .10f), new Vector3(.22f, .10f, .27f), pelaje);
                for (int dedo = -1; dedo <= 1; dedo++)
                    Parte("Dedo de zarpa", PrimitiveType.Sphere, pata, new Vector3(dedo * .11f, -.52f, .28f), new Vector3(.09f, .06f, .12f), vientre);
                if (delantero > 0 && lado < 0) ai.pataDelanteraIzquierda = pata;
                if (delantero > 0 && lado > 0) ai.pataDelanteraDerecha = pata;
                if (delantero < 0 && lado < 0) ai.pataTraseraIzquierda = pata;
                if (delantero < 0 && lado > 0) ai.pataTraseraDerecha = pata;
            }
        }
        ai.cola = new GameObject("Cola · balanceo").transform; ai.cola.SetParent(root.transform, false); ai.cola.localPosition = new Vector3(0, .08f, -.74f);
        var cola = Parte("Cola", PrimitiveType.Capsule, ai.cola, new Vector3(0, 0, -.37f), new Vector3(.11f, .42f, .11f), pelaje); cola.transform.localRotation = Quaternion.Euler(90, 0, 0);
        Parte("Punta de cola", PrimitiveType.Sphere, ai.cola, new Vector3(0, 0, -.74f), new Vector3(.15f, .15f, .15f), oscuro);
    }
}
