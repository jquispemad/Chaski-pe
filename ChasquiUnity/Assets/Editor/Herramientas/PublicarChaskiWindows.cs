using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PublicarChaskiWindows
{
    [MenuItem("Chasqui/Compilar versión Windows")]
    public static void Compilar()
    {
        var proyecto = Directory.GetParent(Application.dataPath).FullName;
        var carpeta = Path.Combine(proyecto, "Builds", "Windows");
        Directory.CreateDirectory(carpeta);
        var escenas = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (escenas.Length != 13 || !escenas[0].EndsWith("InicioChaski.unity"))
            throw new InvalidOperationException("La compilación requiere la portada y los 12 niveles en orden.");

        var opciones = new BuildPlayerOptions
        {
            scenes = escenas,
            locationPathName = Path.Combine(carpeta, "Chaski.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var resultado = BuildPipeline.BuildPlayer(opciones);
        var resumen = resultado.summary;
        var texto = "Resultado: " + resumen.result + Environment.NewLine +
                    "Escenas: " + escenas.Length + Environment.NewLine +
                    "Errores: " + resumen.totalErrors + Environment.NewLine +
                    "Advertencias: " + resumen.totalWarnings + Environment.NewLine +
                    "Tamaño: " + resumen.totalSize + " bytes" + Environment.NewLine;
        File.WriteAllText(Path.Combine(carpeta, "resultado-compilacion.txt"), texto);
        Debug.Log(texto);
        if (resumen.result != BuildResult.Succeeded)
            throw new Exception("No se pudo compilar Chaski para Windows. " + texto);
    }
}
