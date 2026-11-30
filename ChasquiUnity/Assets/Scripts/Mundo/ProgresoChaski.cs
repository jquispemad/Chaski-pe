using UnityEngine;

public static class ProgresoChaski
{
    const string Mayor = "Chaski.Continuar.Mayor";

    public static int NivelMasAlto()
    {
        int nivel = Mathf.Clamp(PlayerPrefs.GetInt(Mayor, 1), 1, 12);
        if (PlayerPrefs.GetInt("Chaski.PrimeraMisionCompletada", 0) == 1) nivel = Mathf.Max(nivel, 2);
        for (int n = 2; n <= 12; n++)
        {
            string p = "Chaski.Nivel" + n.ToString("00") + ".";
            if (PlayerPrefs.GetInt(p + "Control", 0) > 0 || PlayerPrefs.GetInt(p + "Completado", 0) == 1)
                nivel = Mathf.Max(nivel, n);
            if (n < 12 && PlayerPrefs.GetInt(p + "Completado", 0) == 1)
                nivel = Mathf.Max(nivel, n + 1);
        }
        return nivel;
    }

    public static void Registrar(int nivel)
    {
        PlayerPrefs.SetInt(Mayor, Mathf.Max(NivelMasAlto(), nivel));
        PlayerPrefs.Save();
    }

    public static void EmpezarNivel(int nivel)
    {
        Registrar(nivel);
        if (nivel == 1) PlayerPrefs.DeleteKey("Chaski.PrimeraMisionCompletada");
        string p = "Chaski.Nivel" + nivel.ToString("00") + ".";
        foreach (string clave in new[] { "Control", "Paso", "Registro", "Puma", "Vida", "Resistencia", "Coca", "ControlRes", "Inventario", "ChuspaPreparada", "EntradaRes", "EntradaCoca" })
            PlayerPrefs.DeleteKey(p + clave);
        for (int i = 0; i < 4; i++)
        {
            PlayerPrefs.DeleteKey(p + "Racion" + i);
            PlayerPrefs.DeleteKey(p + "EntradaRacion" + i);
        }
        for (int i = 0; i < 32; i++)
        {
            PlayerPrefs.DeleteKey(p + "Recogido.campana-" + nivel + "-" + i);
            PlayerPrefs.DeleteKey(p + "Recogido.montana-racion-" + i);
            PlayerPrefs.DeleteKey(p + "Recogido.montana-extra-" + i);
            PlayerPrefs.DeleteKey(p + "Recogido.bosque-" + i);
            PlayerPrefs.DeleteKey(p + "Recogido.bosque-extra-" + i);
        }
        if (nivel == 3)
            foreach (string id in new[] { "cancha-ladera", "cancha-refugio", "agua-refugio", "charki-desvio", "coca-ladera", "agua-tramo-medio", "charki-sendero", "cancha-tramo-final" })
                PlayerPrefs.DeleteKey(p + "Recogido." + id);
        if (nivel == 4)
            foreach (string id in new[] { "cancha-mirador", "agua-estribo", "charki-orilla", "agua-montana", "charki-montana" })
                PlayerPrefs.DeleteKey(p + "Recogido." + id);
        if (nivel == 2)
            foreach (string clave in new[] { "Chaski.Nivel02.Control", "Chaski.Nivel02.X", "Chaski.Nivel02.Y", "Chaski.Nivel02.Z", "Chaski.Nivel02.Registro" }) PlayerPrefs.DeleteKey(clave);
        foreach (string clave in new[] { "Chaski.Enlace34.Pendiente", "Chaski.Enlace45.Pendiente", "Chaski.Enlace56.Pendiente" }) PlayerPrefs.DeleteKey(clave);
        PlayerPrefs.Save();
    }

    public static void NuevaPartida() { PlayerPrefs.DeleteKey(Mayor); }
}
