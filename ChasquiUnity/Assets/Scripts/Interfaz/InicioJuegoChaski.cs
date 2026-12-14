using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class InicioJuegoChaski:MonoBehaviour
{
    public Texture2D portada,menu;
    public Texture2D[] historieta;
    public AudioClip musica,click;
    Font titulo,texto;
    Texture2D tejido;
    AudioSource audioMenu;
    int pantalla,pagina;
    static readonly string[] escenasNivel={"", "Nivel01_PrimeraMision", "Nivel02_PrimerRecorrido", "Nivel03_ValleVientos", "Nivel04_PuenteAbismo", "Nivel05_MontanaSagrada", "Nivel06_OjosPuma", "Nivel07_SendaNeblina", "Nivel08_RiscosRebeldes", "Nivel09_PunaHelada", "Nivel10_DescensoPeligroso", "Nivel11_LomasDelMar", "Nivel12_UltimoMensaje"};
    static readonly string[] nombresNivel={"", "La primera misión", "Primer recorrido", "Valle de los vientos", "Puente del abismo", "Montaña sagrada", "Los ojos del puma", "Senda de neblina", "Riscos rebeldes", "Puna helada", "Descenso peligroso", "Lomas del mar", "Último mensaje"};
    bool comenzar;
    float volumen;
    Vector2 desplazamientoHistoria;
    readonly string[][] dialogos={
        new[]{"Al amanecer, Wayra se presenta en el chaskiwasi.","RELEVISTA: Recibe este quipu y lleva el recado a la siguiente posta.","El mensaje también se transmite de palabra. Wayra escucha con atención."},
        new[]{"RELEVISTA: El paso del río está abierto. Ya pueden enviar las provisiones.","RELEVISTA: Sigue el sendero y anuncia tu llegada con el pututu.","WAYRA: Así lo haré. El mensaje llegará a la próxima posta."},
        new[]{"Wayra guarda el quipu en su chuspa y se despide.","El relevista regresa al chaskiwasi y aparta la estera de la entrada.","Una nueva misión comienza entre caminos, valles y puentes del Tahuantinsuyo."}
    };
    void Start()
    {
        Time.timeScale=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        titulo=Resources.Load<Font>("EstiloInca/TituloTradicional");texto=Resources.Load<Font>("EstiloInca/TextoTradicional");
        tejido=InterfazIncaChasqui.CrearTejido();
        volumen=PlayerPrefs.GetFloat("Chaski.Audio.Volumen",.8f);AudioListener.volume=volumen;
        audioMenu=gameObject.AddComponent<AudioSource>();audioMenu.clip=musica;audioMenu.loop=true;audioMenu.volume=.18f;if(musica!=null)audioMenu.Play();
    }
    void Update()
    {
        if(pantalla==0 && Input.anyKeyDown)pantalla=1;
        else if(Input.GetKeyDown(KeyCode.Escape)){if(pantalla==4)GuardarOpciones();pantalla=1;}
        if(pantalla==3)
        {
            if(Input.GetKeyDown(KeyCode.RightArrow))Avanzar();
            if(Input.GetKeyDown(KeyCode.LeftArrow))pagina=Mathf.Max(0,pagina-1);
        }
    }
    GUIStyle Estilo(int n,bool destacado=false,TextAnchor alineacion=TextAnchor.UpperLeft)
    {
        var s=new GUIStyle(GUI.skin.label){font=destacado?titulo:texto,fontSize=n,wordWrap=true,alignment=alineacion};
        s.normal.textColor=new Color(.99f,.91f,.73f);return s;
    }
    bool Boton(Rect r,string mensaje,bool habilitado=true)
    {
        bool antes=GUI.enabled;GUI.enabled=habilitado;
        var s=new GUIStyle(GUI.skin.button){font=texto,fontSize=24};
        s.normal.textColor=new Color(1,.89f,.65f);s.hover.textColor=Color.white;
        bool pulsado=GUI.Button(r,mensaje,s);GUI.enabled=antes;
        if(pulsado&&click!=null)audioMenu.PlayOneShot(click,.4f);return pulsado;
    }
    static void Oscurecer(Rect r,float alpha)
    {GUI.color=new Color(.055f,.025f,.01f,alpha);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
    void OnGUI()
    {
        var anterior=GUI.matrix;float escala=Mathf.Min(Screen.width/1600f,Screen.height/900f);
        GUI.matrix=Matrix4x4.Scale(Vector3.one*escala);float w=Screen.width/escala,h=Screen.height/escala;
        var fondo=pantalla==0?portada:(menu!=null?menu:portada);
        if(fondo!=null)GUI.DrawTexture(new Rect(0,0,w,h),fondo,ScaleMode.ScaleAndCrop);
        if(pantalla==0)
        {
            Oscurecer(new Rect(0,0,w*.49f,h),.36f);
            GUI.Label(new Rect(65,h*.24f,w*.43f,115),"CHASKI",Estilo(96,true));
            GUI.Label(new Rect(70,h*.24f+120,w*.43f,85),"EL ÚLTIMO MENSAJE",Estilo(37,true));
            GUI.Label(new Rect(70,h*.74f,w*.43f,60),"Pulsa una tecla para comenzar",Estilo(26));
        }
        else if(pantalla==1)Menu(w,h);
        else if(pantalla==2)Historia(w,h);
        else if(pantalla==3)Historieta(w,h);
        else if(pantalla==4)Opciones(w,h);
        else if(pantalla==5)ElegirNivel(w,h);
        GUI.matrix=anterior;
    }
    void Marco(Rect r,string nombre)
    {
        GUI.DrawTexture(r,tejido);Oscurecer(new Rect(r.x+23,r.y+23,r.width-46,r.height-46),.83f);
        GUI.Label(new Rect(r.x+45,r.y+34,r.width-90,60),nombre,Estilo(32,true));
    }
    void Menu(float w,float h)
    {
        var r=new Rect(36,30,480,h-60);Marco(r,"CHASKI");
        GUI.Label(new Rect(81,116,390,65),"EL ÚLTIMO MENSAJE",Estilo(23,true));
        bool continuar=PlayerPrefs.GetInt("Chaski.Campana.Iniciada",0)==1 || PlayerPrefs.HasKey("Chaski.Continuar.Mayor") || PlayerPrefs.GetInt("Chaski.PrimeraMisionCompletada",0)==1 || PlayerPrefs.HasKey("Chaski.Nivel02.Control");
        if(Boton(new Rect(81,215,390,62),"Continuar",continuar))Cargar(EscenaParaContinuar());
        if(Boton(new Rect(81,291,390,62),"Nueva partida")){comenzar=true;pagina=0;pantalla=3;}
        if(Boton(new Rect(81,367,390,62),"Historia"))pantalla=2;
        if(Boton(new Rect(81,443,390,62),"Elegir nivel"))pantalla=5;
        if(Boton(new Rect(81,519,390,62),"Opciones"))pantalla=4;
        if(Boton(new Rect(81,595,390,62),"Salir"))
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
            #else
            Application.Quit();
            #endif
        }
        GUI.Label(new Rect(81,h-118,390,62),"Wayra por los caminos del Tahuantinsuyo",Estilo(18));
    }
    void ElegirNivel(float w,float h)
    {
        var r=new Rect(w*.08f,35,w*.84f,h-70);Marco(r,"ELEGIR NIVEL");
        GUI.Label(new Rect(r.x+55,r.y+93,r.width-110,40),"Acceso temporal para probar cualquier tramo del camino",Estilo(23));
        float ancho=(r.width-150)/3f;
        for(int n=1;n<=12;n++)
        {
            int columna=(n-1)%3,fila=(n-1)/3;
            var botonNivel=new Rect(r.x+55+columna*(ancho+20),r.y+150+fila*115,ancho,78);
            if(Boton(botonNivel,n.ToString("00")+" · "+nombresNivel[n],Application.CanStreamedLevelBeLoaded(escenasNivel[n]))) { ProgresoChaski.EmpezarNivel(n); Cargar(escenasNivel[n]); }
        }
        GUI.Label(new Rect(r.x+55,r.yMax-118,r.width-110,36),"El nivel elegido empieza desde el inicio. Continuar conserva el mayor avance.",Estilo(19));
        if(Boton(new Rect(r.x+55,r.yMax-76,250,52),"Volver"))pantalla=1;
    }
    void Historia(float w,float h)
    {
        var r=new Rect(w*.09f,45,w*.82f,h-90);Marco(r,"EL CAMINO DE WAYRA");
        const string historia =
            "Año 1533. En una comunidad cercana a Cusco, Wayra recibe su primer encargo como chaski: llevar un quipu y un recado oral a la siguiente posta. El paso del río está abierto y las provisiones pueden continuar su camino. Para llegar, atraviesa el pueblo, sus cultivos y los senderos de la sierra.\n\n"+
            "En la posta descubre que el relevista esperado no ha regresado. Wayra sigue la pista por un valle ventoso, cruza un arroyo y administra la coca, la cancha, el ch'arki y el agua que guarda en su chuspa. En una quebrada encuentra la chuspa y una sandalia de otro corredor, pero no sabe qué le ocurrió.\n\n"+
            "Al ascender a la montaña, un viajero herido le cuenta que algunos hombres buscan a los mensajeros. Wayra atraviesa el bosque, evita a un puma y hace sonar su pututu. La respuesta lo guía hacia una posta entre la neblina, donde restaura una señal interrumpida. Más adelante, cruza riscos, ayuda a viajeros y recupera un registro de entregas alterado.\n\n"+
            "En la puna, una especialista compara los registros y advierte que algunos avisos fueron desviados. Wayra protege el quipu auténtico y desciende por caminos vigilados. Tras varios días y relevos entre regiones, llega a las lomas de la costa, abre el paso de una acequia y entrega las pruebas a una encargada de confianza.\n\n"+
            "En la última posta encuentra la cuerda de señal cortada. Reúne testimonios y muestra el registro a un especialista en quipus. Un funcionario de esta historia había aprovechado la crisis para desviar mensajes; al descubrirlo, la señal del camino vuelve a funcionar. Wayra toca el pututu y otras postas responden.\n\n"+
            "Entonces llega un chaski agotado con una noticia que Wayra no puede cambiar: Atahualpa ha muerto en Cajamarca. El camino continúa entre incertidumbre y pérdida. Wayra permanece junto a quienes siguen llevando avisos hacia la sierra y la costa. El último sonido del pututu recibe una respuesta lejana.\n\n"+
            "Wayra, los personajes y esta misión son ficticios. El Qhapaq Ñan, los relevos de chaskis y la muerte de Atahualpa pertenecen al contexto histórico; el juego no presenta esta aventura como un hecho documentado.";
        var textoHistoria=Estilo(23);
        float ancho=r.width-140;
        float altoTexto=textoHistoria.CalcHeight(new GUIContent(historia),ancho)+24;
        var zona=new Rect(r.x+55,r.y+112,r.width-110,r.height-235);
        desplazamientoHistoria=GUI.BeginScrollView(zona,desplazamientoHistoria,new Rect(0,0,ancho,altoTexto));
        GUI.Label(new Rect(0,0,ancho,altoTexto),historia,textoHistoria);
        GUI.EndScrollView();
        if(Boton(new Rect(r.x+55,r.yMax-100,240,55),"Volver"))pantalla=1;
    }
    void Historieta(float w,float h)
    {
        Oscurecer(new Rect(0,0,w,h),.92f);
        GUI.Label(new Rect(40,14,w-80,46),"EL PRIMER ENCARGO · "+(pagina+1)+" / 3",Estilo(27,true));
        var area=new Rect(40,70,w-80,h-340);
        if(historieta!=null&&pagina<historieta.Length)GUI.DrawTexture(area,historieta[pagina],ScaleMode.ScaleToFit);
        float ancho=(w-110)/3;
        for(int i=0;i<3;i++)
        {
            var r=new Rect(40+i*(ancho+15),h-250,ancho,140);Oscurecer(r,.8f);
            GUI.Label(new Rect(r.x+12,r.y+10,r.width-24,r.height-20),(i+1)+" · "+dialogos[pagina][i],Estilo(22));
        }
        if(Boton(new Rect(40,h-87,220,55),"Volver al menú")){pantalla=1;comenzar=false;}
        if(Boton(new Rect(w/2-250,h-87,220,55),"← Anterior",pagina>0))pagina--;
        if(Boton(new Rect(w/2+30,h-87,220,55),pagina==2?(comenzar?"Comenzar →":"Terminar →"):"Siguiente →"))Avanzar();
        if(comenzar&&Boton(new Rect(w-260,h-87,220,55),"Omitir y jugar"))Nueva();
    }
    void Avanzar(){if(pagina<2)pagina++;else if(comenzar)Nueva();else pantalla=1;}
    void Nueva()
    {
        for(int n=7;n<=12;n++)
        {
            string p="Chaski.Nivel"+n.ToString("00")+".";
            foreach(string clave in new[]{"Control","Paso","Completado","Resistencia","Vida","Coca","Racion0","Racion1","Racion2","Racion3"})PlayerPrefs.DeleteKey(p+clave);
            for(int i=0;i<13;i++)PlayerPrefs.DeleteKey(p+"Recogido.campana-"+n+"-"+i);
        }
        PlayerPrefs.DeleteKey("Chaski.Enlace34.Pendiente");
        PlayerPrefs.DeleteKey("Chaski.Enlace45.Pendiente");
        PlayerPrefs.DeleteKey("Chaski.Enlace56.Pendiente");
        foreach(string nivel in new[]{"Chaski.Nivel05.","Chaski.Nivel06."})
        {
            foreach(string clave in new[]{"Control","Completado","Registro","Resistencia","Coca","Puma","Racion0","Racion1","Racion2","Racion3"})PlayerPrefs.DeleteKey(nivel+clave);
            for(int i=0;i<14;i++){PlayerPrefs.DeleteKey(nivel+"Recogido.montana-racion-"+i);PlayerPrefs.DeleteKey(nivel+"Recogido.montana-extra-"+i);PlayerPrefs.DeleteKey(nivel+"Recogido.bosque-"+i);}
        }
        foreach(string k in new[]{"Control","Completado","Registro","Inventario","ChuspaPreparada","ControlRes","Resistencia","Coca","EntradaRes","EntradaCoca","Racion0","Racion1","Racion2","Racion3","EntradaRacion0","EntradaRacion1","EntradaRacion2","EntradaRacion3","Recogido.cancha-mirador","Recogido.agua-estribo","Recogido.charki-orilla","Recogido.agua-montana","Recogido.charki-montana"})PlayerPrefs.DeleteKey("Chaski.Nivel04."+k);
        foreach(string k in new[]{"Resistencia","Coca","Racion0","Racion1","Racion2","Racion3"})PlayerPrefs.DeleteKey("Chaski.Campana."+k);
        foreach(string clave in new[]{"Control","Completado","Registro","Resistencia","Coca","Racion0","Racion1","Racion2","Racion3","Recogido.cancha-ladera","Recogido.cancha-refugio","Recogido.agua-refugio","Recogido.charki-desvio","Recogido.coca-ladera","Recogido.agua-tramo-medio","Recogido.charki-sendero","Recogido.cancha-tramo-final"})PlayerPrefs.DeleteKey("Chaski.Nivel03."+clave);
        foreach(string clave in new[]{"Chaski.PrimeraMisionCompletada","Chaski.Nivel02.Control","Chaski.Nivel02.X","Chaski.Nivel02.Y","Chaski.Nivel02.Z","Chaski.Nivel02.Completado","Chaski.Nivel02.Registro"})PlayerPrefs.DeleteKey(clave);
        ProgresoChaski.NuevaPartida();PlayerPrefs.SetInt("Chaski.Campana.Iniciada",1);PlayerPrefs.Save();Cargar("Nivel01_PrimeraMision");
    }
    void Opciones(float w,float h)
    {
        var r=new Rect(w/2-390,h/2-280,780,560);Marco(r,"OPCIONES");
        GUI.Label(new Rect(r.x+60,r.y+125,660,45),"Volumen general · "+Mathf.RoundToInt(volumen*100)+" %",Estilo(25));
        volumen=GUI.HorizontalSlider(new Rect(r.x+60,r.y+190,660,35),volumen,0,1);AudioListener.volume=volumen;
        GUI.Label(new Rect(r.x+60,r.y+255,660,160),"Nivel 1: W / ↑ avanzar · S / ↓ retroceder\nNivel 2: WASD / flechas · ratón para mirar\nEspacio: saltar · C: agacharse\nE: interactuar / pututu · Esc: pausa",Estilo(23));
        if(Boton(new Rect(r.x+230,r.y+450,320,55),"Guardar y volver")){GuardarOpciones();pantalla=1;}
    }
    void GuardarOpciones(){PlayerPrefs.SetFloat("Chaski.Audio.Volumen",volumen);PlayerPrefs.Save();}
    static void Cargar(string nombre){Time.timeScale=1;SceneManager.LoadScene(nombre);}
    static string EscenaParaContinuar()
    {
        int mayor=ProgresoChaski.NivelMasAlto();
        if(mayor>=1&&mayor<escenasNivel.Length&&Application.CanStreamedLevelBeLoaded(escenasNivel[mayor]))return escenasNivel[mayor];
        string[] nombres={"","","","","","","","SendaNeblina","RiscosRebeldes","PunaHelada","DescensoPeligroso","LomasDelMar","UltimoMensaje"};
        for(int n=12;n>=7;n--)
        {
            string escena="Nivel"+n.ToString("00")+"_"+nombres[n];
            if(Application.CanStreamedLevelBeLoaded(escena) && (PlayerPrefs.GetInt("Chaski.Nivel"+n.ToString("00")+".Control",0)>0 || PlayerPrefs.GetInt("Chaski.Nivel"+(n-1).ToString("00")+".Completado",0)==1))return escena;
        }
        if(PlayerPrefs.GetInt("Chaski.Nivel05.Completado",0)==1)return "Nivel06_OjosPuma";
        if(PlayerPrefs.GetInt("Chaski.Nivel04.Completado",0)==1)return "Nivel05_MontanaSagrada";
        if(PlayerPrefs.GetInt("Chaski.Nivel03.Completado",0)==1)return "Nivel04_PuenteAbismo";
        if(PlayerPrefs.GetInt("Chaski.Nivel02.Completado",0)==1)return "Nivel03_ValleVientos";
        return PlayerPrefs.GetInt("Chaski.PrimeraMisionCompletada",0)==1?"Nivel02_PrimerRecorrido":"Nivel01_PrimeraMision";
    }
    void OnDestroy(){if(tejido!=null)Destroy(tejido);}
}
