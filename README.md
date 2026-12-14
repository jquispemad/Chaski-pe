# Chaski: El último mensaje

Videojuego de aventura en desarrollo sobre Wayra, un joven chaski que lleva un quipu y un recado entre postas del Tawantinsuyu. Su viaje cruza pueblo, valle, quebrada, bosque, niebla, riscos, puna y costa. Wayra y su misión son ficción situada durante la crisis histórica de 1533.

## Descargar y jugar

[**Descargar Chaski para Windows (ZIP)**](https://github.com/jquispemad/Chaski-pe/releases/latest/download/Chaski-Windows.zip) · [Página del proyecto (HTML)](index.html) · [Ver versiones](https://github.com/jquispemad/Chaski-pe/releases)

Extrae el ZIP completo y ejecuta `Chaski.exe`. Conserva `Chaski_Data` y los demás archivos junto al ejecutable. Requiere Windows de 64 bits. Esta publicación es un prototipo: las doce escenas están incluidas, pero la campaña completa aún necesita pruebas de juego y ajustes.

## Controles

| Acción | Teclas |
| --- | --- |
| Moverse | WASD o flechas |
| Saltar | Espacio |
| Agacharse | C |
| Interactuar y recoger | E |
| Huaraca | F, cuando esté disponible |
| Mirar | Ratón en niveles de cámara libre |
| Pausa y liberar cursor | Esc |

El nivel 1 tiene cámara lateral y movimiento 2.5D. Los niveles siguientes utilizan cámara en tercera persona. Las provisiones se guardan en la chuspa y recuperan resistencia.

## Abrir en Unity

1. Instala **Unity 6000.3.24f1** con soporte de compilación Windows y **Git LFS**.
2. Clona el repositorio y prepara las fuentes locales:

   ```powershell
   git clone https://github.com/jquispemad/Chaski-pe.git
   cd Chaski-pe
   git lfs install
   git lfs pull
   powershell -ExecutionPolicy Bypass -File .\Tools\PrepararProyecto.ps1
   ```

3. Abre `ChasquiUnity` como proyecto en Unity Hub. La escena inicial es `Assets/Scenes/Inicio/InicioChaski.unity`.
4. Para crear una versión Windows, usa el menú **Chasqui > Compilar versión Windows**. La salida se crea en `ChasquiUnity/Builds/Windows`.

La preparación copia las fuentes Georgia de Windows a la instalación local; sus archivos comerciales no están incluidos en Git.

## Organización

- `Art/Blender`: modelo fuente y materiales del personaje.
- `ChasquiUnity/Assets`: escenas, personajes, terreno, audio, interfaz y código.
- `ChasquiUnity/Packages` y `ChasquiUnity/ProjectSettings`: configuración compartida del proyecto.
- `Docs`: [diseño narrativo y de niveles](Docs/DISENO_DEL_JUEGO.md), [estructura](Docs/ESTRUCTURA.md) y [recursos](Docs/RECURSOS.md).
- `Tools`: preparación de una copia nueva.
- `index.html`: página pública del juego.

Las carpetas locales `PRESENTACION`, `Informe`, `voice-audio`, `Builds` y las cachés de Unity quedan fuera del repositorio. Los recursos grandes se almacenan con Git LFS; conserva sus `.meta` al moverlos dentro de Unity.
