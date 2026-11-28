using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RepararNivelSeis
{
    const string Ruta = ConstruirOjosDelPuma.Ruta;

    [InitializeOnLoadMethod]
    static void Preparar() => EditorApplication.update += EsperarModoEdicion;

    static void EsperarModoEdicion()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        EditorApplication.update -= EsperarModoEdicion;
        RepararSiHaceFalta();
    }

    static void RepararSiHaceFalta()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var escena = AssetDatabase.LoadAssetAtPath<SceneAsset>(Ruta);
        if (escena == null) return;
        if (PlayerPrefs.GetInt("Chaski.Editor.ReparacionNivel06", 0) == 2) return;
        Reparar();
    }

    [MenuItem("Chasqui/Reparar unión, techo y llegada del nivel 6")]
    public static void Reparar()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var abierta = SceneManager.GetActiveScene();
        bool yaAbierta = abierta.path == Ruta;
        var escena = yaAbierta ? abierta : EditorSceneManager.OpenScene(Ruta, OpenSceneMode.Additive);
        var nivel = escena.GetRootGameObjects().Select(o => o.GetComponent<NivelSeisChaski>()).FirstOrDefault(o => o != null);
        if (nivel == null) return;
        var terrenos = escena.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Terrain>()).ToArray();
        var bosque = terrenos.First(t => t.name == "Terreno · bosque andino");
        var anterior = terrenos.First(t => t != bosque);
        var datos = bosque.terrainData;
        int n = datos.heightmapResolution;
        var alturas = new float[n, n];
        float inicioX = NivelCincoChaski.Centro(525);
        for (int z = 0; z < n; z++) for (int x = 0; x < n; x++)
        {
            float xx = bosque.transform.position.x + x * datos.size.x / (n - 1);
            float zz = bosque.transform.position.z + z * datos.size.z / (n - 1);
            float centro = inicioX + 6 * Mathf.Sin((zz - 525) * .024f) + 3 * Mathf.Sin((zz - 525) * .059f);
            float borde = anterior.SampleHeight(new Vector3(xx, 0, 525)) + anterior.transform.position.y;
            float ladera = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7, 55, Mathf.Abs(xx - centro)));
            float entrada = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(525, 555, zz));
            float altura = borde + (zz - 525) * .019f + entrada * ladera * (2.5f + 5 * Mathf.PerlinNoise(xx * .035f + 7, zz * .028f));
            alturas[z, x] = Mathf.Clamp01((altura - bosque.transform.position.y) / datos.size.y);
        }
        datos.SetHeights(0, 0, alturas);
        EditorUtility.SetDirty(datos);
        nivel.bosque = bosque;

        var campamento = nivel.campamento;
        ReconstruirTambo(campamento, nivel);
        if (nivel.llegada == null)
        {
            var circulo = new GameObject("Círculo dorado · llegada al campamento");
            circulo.transform.SetParent(campamento);
            var linea = circulo.AddComponent<LineRenderer>();
            linea.useWorldSpace = false; linea.loop = true; linea.positionCount = 64;
            linea.startWidth = .11f; linea.endWidth = .11f;
            const string rutaMaterial = "Assets/Niveles/OjosPuma/CirculoLlegada.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(rutaMaterial);
            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, .72f, .12f, 1f) };
                AssetDatabase.CreateAsset(material, rutaMaterial);
            }
            linea.sharedMaterial = material; linea.startColor = material.color; linea.endColor = material.color;
            for (int i = 0; i < 64; i++)
            {
                float a = i * Mathf.PI * 2 / 64;
                linea.SetPosition(i, new Vector3(Mathf.Cos(a) * 1.15f, 0, Mathf.Sin(a) * 1.15f));
            }
            nivel.llegada = circulo.transform;
        }
        // El círculo queda en el sendero, delante del tambo y sin piedras ni suelo encima.
        float llegadaZ = campamento.position.z - 3.8f;
        float llegadaX = campamento.position.x - 5f;
        nivel.llegada.position = new Vector3(llegadaX,
            bosque.SampleHeight(new Vector3(llegadaX, 0, llegadaZ)) + bosque.transform.position.y + .18f, llegadaZ);
        var guardia = nivel.guardia;
        if (guardia != null)
        {
            guardia.position = campamento.position + new Vector3(-.2f, .12f, -2.9f);
            guardia.rotation = Quaternion.Euler(0, 180, 0);
        }
        EditorUtility.SetDirty(nivel);
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        if (!yaAbierta) EditorSceneManager.CloseScene(escena, true);
        PlayerPrefs.SetInt("Chaski.Editor.ReparacionNivel06", 2);
        Debug.Log("NIVEL06_REPARADO: terreno continuo, tambo de piedra e ichu y llegada despejada.");
    }

    static void ReconstruirTambo(Transform campamento, NivelSeisChaski nivel)
    {
        var piedra = nivel.piedraMaterial;
        var ichu = AssetDatabase.LoadAssetAtPath<Material>("Assets/Niveles/SegundoRecorrido/PajaVolumen.mat");
        if (piedra == null || ichu == null) return;
        var viejo = campamento.Find("Tambo de piedra e ichu");
        if (viejo != null) Object.DestroyImmediate(viejo.gameObject);
        foreach (Transform hijo in campamento.Cast<Transform>().ToArray())
            if (hijo.name == "Suelo de piedra" || hijo.name == "Pilar de piedra" || hijo.name == "Techo de ichu")
                Object.DestroyImmediate(hijo.gameObject);
        var tambo = new GameObject("Tambo de piedra e ichu").transform;
        tambo.SetParent(campamento, false);
        Bloque("Cimiento", tambo, new Vector3(0, -.18f, 0), new Vector3(5.4f, .36f, 4.8f), piedra);
        // Entrada abierta hacia el sendero; las cuatro paredes sostienen un tejado a dos aguas.
        for (int fila = 0; fila < 4; fila++)
        {
            float y = .27f + fila * .53f;
            for (int i = 0; i < 8; i++)
            {
                float z = -1.95f + i * .56f;
                Bloque("Piedra lateral", tambo, new Vector3(-2.25f, y, z), new Vector3(.48f, .50f, .53f), piedra);
                Bloque("Piedra lateral", tambo, new Vector3(2.25f, y, z), new Vector3(.48f, .50f, .53f), piedra);
            }
            for (int i = 0; i < 8; i++)
            {
                float x = -1.96f + i * .56f;
                Bloque("Piedra del fondo", tambo, new Vector3(x, y, 2.12f), new Vector3(.53f, .50f, .48f), piedra);
                if (Mathf.Abs(x) > .85f)
                    Bloque("Piedra de entrada", tambo, new Vector3(x, y, -2.12f), new Vector3(.53f, .50f, .48f), piedra);
            }
        }
        Bloque("Dintel de entrada", tambo, new Vector3(0, 2.28f, -2.12f), new Vector3(2.1f, .28f, .5f), piedra);
        for (int lado = -1; lado <= 1; lado += 2)
        {
            float x = lado * 1.21f;
            var tejado = Bloque("Faldón de ichu", tambo, new Vector3(x, 2.86f, 0), new Vector3(2.9f, .19f, 5.18f), ichu);
            tejado.transform.localRotation = Quaternion.Euler(0, 0, -lado * 23f);
            for (int fila = 0; fila < 17; fila++)
            {
                float z = -2.45f + fila * .305f;
                var hilera = Bloque("Hilera trenzada de ichu", tambo, new Vector3(x, 2.99f, z), new Vector3(2.9f, .075f, .24f), ichu);
                hilera.transform.localRotation = tejado.transform.localRotation;
            }
            for (int i = 0; i < 22; i++)
                Bloque("Fleco de ichu", tambo, new Vector3(lado * 2.52f, 2.26f - (i % 3) * .045f, -2.53f + i * .24f),
                    new Vector3(.045f, .35f + (i % 4) * .045f, .055f), ichu);
        }
        Bloque("Cumbrera de ichu", tambo, new Vector3(0, 3.36f, 0), new Vector3(.32f, .25f, 5.2f), ichu);
    }

    static GameObject Bloque(string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material material)
    {
        var objeto = GameObject.CreatePrimitive(PrimitiveType.Cube);
        objeto.name = nombre;
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = escala;
        objeto.GetComponent<Renderer>().sharedMaterial = material;
        if (nombre == "Hilera trenzada de ichu" || nombre == "Fleco de ichu")
            Object.DestroyImmediate(objeto.GetComponent<Collider>());
        return objeto;
    }
}
