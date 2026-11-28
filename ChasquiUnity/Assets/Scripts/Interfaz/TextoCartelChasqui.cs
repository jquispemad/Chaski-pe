using UnityEngine;

[RequireComponent(typeof(TextMesh))]
public sealed class TextoCartelChasqui : MonoBehaviour
{
    static Material materialTallado;
    TextMesh texto;
    MeshRenderer letras;
    bool ajustar;

    void OnEnable()
    {
        texto = GetComponent<TextMesh>();
        letras = GetComponent<MeshRenderer>();
        texto.font = FuenteCastellanaChaski.Obtener();
        if (materialTallado == null)
        {
            var shader = Shader.Find("Chasqui/Texto de letreros");
            materialTallado = new Material(shader != null ? shader : texto.font.material.shader);
            materialTallado.name = "Texto tallado con profundidad";
        }
        materialTallado.mainTexture = texto.font.material.mainTexture;
        letras.sharedMaterial = materialTallado;
        Font.textureRebuilt += Actualizar;
        ajustar = true;
    }

    void OnDisable() { Font.textureRebuilt -= Actualizar; }

    void Actualizar(Font fuente)
    {
        if (texto == null || fuente != texto.font) return;
        materialTallado.mainTexture = fuente.material.mainTexture;
        ajustar = true;
    }

    void LateUpdate()
    {
        if (!ajustar || letras == null) return;
        var tabla = BuscarTabla();
        if (tabla == null) return;
        var tamano = letras.bounds.size;
        if (tamano.x < .001f || tamano.y < .001f) return;
        var disponible = tabla.bounds.size;
        float factor = Mathf.Min(1f, Mathf.Min(disponible.x * .84f / tamano.x,
                                                 disponible.y * .66f / tamano.y));
        transform.localScale *= factor;
        ajustar = false;
    }

    Renderer BuscarTabla()
    {
        if (transform.parent != null)
        {
            foreach (var r in transform.parent.GetComponentsInChildren<MeshRenderer>())
                if (EsTabla(r)) return r;
        }
        Renderer cercana = null;
        float distancia = 36f;
        foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (!EsTabla(r) || r.gameObject.scene != gameObject.scene) continue;
            float d = (r.transform.position - transform.position).sqrMagnitude;
            if (d < distancia) { distancia = d; cercana = r; }
        }
        return cercana;
    }

    bool EsTabla(Renderer r)
    {
        if (r == letras) return false;
        string nombre = r.name.ToLowerInvariant();
        return nombre.Contains("tabla") || nombre.Contains("tablilla") || nombre == "letrero de ruta";
    }
}
