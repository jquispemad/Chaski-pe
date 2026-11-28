# CHASKI: EL ÚLTIMO MENSAJE

**Videojuego de aventura, acción y supervivencia histórica**

**Ambientación:** Tawantinsuyu durante la crisis de 1532–1533. La misión de Wayra es ficción; la captura y la muerte de Atahualpa pertenecen al contexto histórico documentado.
**Recorrido principal:** Cusco → Apurímac → Vilcashuamán → vertiente occidental → costa central. Las distancias entre regiones se comprimen mediante relevos y transiciones de tiempo, sin presentarlas como una sola carrera de Wayra.
**Personaje principal:** Wayra («viento» en quechua), un joven chasqui que recibe su primera misión oficial.

## Dirección del proyecto

**Inicio implementado:** `Assets/Scenes/Inicio/InicioChaski.unity` contiene portada, menú principal, resumen narrativo, historieta ilustrada y controles de volumen. Nueva partida reproduce la historieta (con opción de omitir) y comienza el nivel 1; Continuar utiliza el progreso disponible. Las ilustraciones son fondos y los textos y botones son interactivos en Unity. La navegación hacia los niveles existentes requiere una revisión integral después de los cambios de campaña descritos aquí; no afirmar que los niveles 7–12 ya están construidos.

La historia de Wayra transcurre en 1533. Su misión, el desvío local de mensajes y los personajes son ficticios. Cusco, Apurímac y Vilcashuamán orientan la ruta antes del descenso a la costa; cada mapa representa solo un tramo, con relevos y el paso de días entre regiones. El juego no presentará una conspiración inventada como explicación histórica de la caída del Tawantinsuyu.

La introducción es una historieta. La **primera escena jugable** es el pueblo en **2.5D**. Wayra y el entorno usan modelos 3D, y el jugador avanza o retrocede por el eje del sendero, sin desplazamiento lateral ni movimiento libre en profundidad. La cámara mira desde un costado y sigue a Wayra suavemente por el sendero, con ángulo y altura constantes. Wayra queda cerca del centro y se deja algo de espacio para ver los obstáculos que vienen. El ratón no gira la cámara. Esta sección dura unos tres minutos y culmina con la entrega del quipu.

El **nivel 2** continúa en tercera persona en un recorrido diseñado para su misión. **Nivel01_Valle** queda como borrador de referencia. De él podemos reutilizar el personaje, senderos, piedras, vegetación, letreros, casas, materiales y el puente pequeño según lo que necesite cada nivel. El gran puente del nivel 4 tendrá su propio cruce. Antes de devolver el control en el nivel 2, un plano muestra la salida de la posta desde atrás de Wayra y aparecen las ayudas de cámara y salto.

**Implementación actual.** El proyecto tiene escenas de trabajo para los niveles 1–6, además del Valle como borrador reutilizable. Este documento es la dirección narrativa y jugable; no certifica que cada escena esté completa. Los niveles 7–12 están descritos aquí para construirlos posteriormente.

## Resumen de los 12 niveles

1. **La primera misión:** Wayra atraviesa su pueblo en 2.5D, aprende a saltar y agacharse, y recibe en la posta su primer quipu y recado oral.
2. **El primer recorrido:** Sale del pueblo, cruza cultivos y un puente de ichu, entrega el aviso en otra posta y descubre que falta el relevista esperado.
3. **El valle de los vientos:** Sigue la pista por un valle ventoso, administra coca, cancha, ch’arki y agua, cruza el arroyo y pregunta por el chaski desaparecido.
4. **El puente del abismo:** Desciende por la quebrada, supera un largo puente de fibras y encuentra la chuspa y la sandalia abandonadas del corredor.
5. **La montaña sagrada:** Asciende desde ese hallazgo, esquiva un desprendimiento y llega a un tambo donde un viajero herido le habla de ataques a las postas.
6. **Los ojos del puma:** Cruza un bosque andino, evita a un puma y aprende a usar la huaraca para ahuyentar peligros sin detener su misión.
7. **La senda de la neblina:** Sale del campamento del puma, cruza un bosque nuboso y aprende a orientarse entre bancos de niebla sin perder el sendero.
8. **El filo de los riscos:** Recorre una cornisa y un paso de piedra hasta una posta dañada; rescata el registro que indica un desvío de los mensajes.
9. **El tambo de la puna:** Asciende a una planicie fría de altura, gestiona abrigo y provisiones y compara su quipu con una copia sospechosa.
10. **El descenso vigilado:** Desciende por quebradas de la vertiente occidental mientras hombres armados intentan interceptar el quipu auténtico.
11. **Donde termina la montaña:** Cruza las lomas con garúa, alcanza el valle costero y ve por primera vez el mar; reúne pruebas antes de la entrega.
12. **El silencio del pututu:** Llega a una posta administrativa de la costa, descubre quién desvió mensajes locales y entrega el quipu; la noticia histórica de la muerte de Atahualpa llega por otro relevo y Wayra vuelve a activar la red de mensajeros.

Los niveles 1–6 cuentan con escenas de trabajo que requieren pruebas y mejoras antes de considerarse definitivas. Los niveles 7–12 son diseño pendiente de implementación. La intriga, los personajes, la ruta concreta y el sabotaje son ficción situada en 1533. El viaje entre la sierra y la costa abarca más distancia y tiempo que lo mostrado en cada mapa; las transiciones y los relevos lo harán explícito.

## Historia completa de Wayra

En 1533, mientras las noticias de la crisis del Tawantinsuyu viajan de posta en posta, Wayra recibe su primer encargo como chasqui cerca de Cusco. Debe llevar un quipu y repetir un recado oral a través de una cadena de relevos. Su madre le entrega comida para el camino; el encargado de la posta le recuerda que el mensaje importa tanto como la persona que lo lleva. Wayra cree que su tarea terminará en la siguiente estación.

Allí falta el relevista esperado. Nadie sabe con certeza si se perdió, huyó o fue detenido. Wayra continúa hacia el valle de los vientos y encuentra indicios contradictorios: una posta sin respuesta, personas que preguntan por los corredores y señales alteradas. Aprende a administrar cancha, ch’arki, agua y coca. Cruza una quebrada por un puente de fibras y halla la chuspa y una sandalia de otro chasqui. No encuentra un cuerpo ni afirma que el dueño haya muerto.

El ascenso a la montaña lo lleva hasta un viajero herido. Este vio hombres buscando mensajeros, pero ignora quién los envió. Wayra entra en el bosque, evita a un puma y usa la huaraca para alejarlo sin matarlo. Un guardián del sendero le indica el camino a una posta cubierta de niebla. Allí la señal del pututu ha sido interrumpida. Wayra restaura la señal y oye una respuesta débil desde las rocas.

La ruta siguiente atraviesa riscos y un tambo dañado. Wayra auxilia a dos supervivientes y recupera un registro de entregas que muestra que algunos bultos y avisos fueron desviados. En la puna, una especialista en quipus compara ese registro con el que Wayra protege y con una copia presentada por otro mensajero. Identifica una alteración local de la ruta y le pide llevar el aviso auténtico a una encargada de confianza del valle costero. El significado de los nudos en esta escena pertenece a la ficción y lo explica una especialista del relato; el jugador no «descifra» quipus históricos por intuición.

Wayra desciende por quebradas vigiladas. Quienes quieren arrebatarle el quipu conocen los caminos y usan señales robadas. Él los evita, distrae a algunos con la huaraca y escapa por un paso antiguo. Tras varios días y relevos entre regiones, atraviesa lomas con garúa, llega a un valle cultivado y ve el océano Pacífico por primera vez. La encargada del depósito costero confirma que una parte de las entregas fue redirigida antes de llegar al puesto administrativo.

En la última posta, Wayra encuentra la cuerda de señal cortada y a un guardia herido. Reúne testimonios y marcas de carga, protege el quipu auténtico y muestra las pruebas a un quipucamayoc. Un funcionario ficticio intentó aprovechar la crisis para desviar mensajes de su región. Su detención permite restaurar esa señal, pero no explica ni resuelve la guerra ni la invasión que afectan al Tawantinsuyu. Wayra toca el pututu, recibe respuesta desde otras postas y entrega copias corregidas a dos relevistas.

Entonces llega desde el norte un chasqui agotado con una noticia histórica: Atahualpa murió en Cajamarca. Wayra no presencia el hecho ni puede cambiarlo. Permanece en el camino con quienes todavía llevan avisos hacia la sierra y la costa. La cámara deja a los dos relevistas corriendo, mientras otra nota de pututu responde desde lejos. La historia termina con pérdida e incertidumbre, y con personas que siguen comunicándose.

**Separación entre historia y ficción.** La red vial andina, la función de los mensajeros, la captura de Atahualpa en 1532 y su muerte en julio de 1533 pertenecen al contexto histórico [H1, H3, H11]. Wayra, su familia, sus compañeros, el funcionario, los mensajes particulares, las conversaciones y la secuencia concreta de lugares son ficción. No llamar «últimos chasquis» a un grupo documentado ni atribuirles un final individual que las fuentes no sostienen.

## INTRODUCCIÓN — HISTORIETA INICIAL

Antes de comenzar el juego aparece una historieta animada, con dibujos inspirados en los Andes y narración en español.

- **Viñeta 1 — El Tahuantinsuyo:** Se observan montañas, pueblos, templos y caminos. El narrador explica cómo el Estado inca amplió y conectó caminos andinos que hoy conocemos como Qhapaq Ñan.
- **Viñeta 2 — Los mensajeros del Inca:** Aparecen varios chasquis corriendo y entregándose mensajes mediante relevos. Se explica su importancia para comunicar los territorios del imperio.
- **Viñeta 3 — Sus herramientas:** Se muestra el equipo de Wayra: pututu, quipu, ojotas y chuspa. La huaraca se presenta como parte de su equipo ficticio, no como identificación del oficio.
- **Viñeta 4 — Los peligros:** Un chasqui atraviesa montañas, puentes colgantes, lluvias y territorios peligrosos. Se muestran pumas y hombres armados.
- **Viñeta 5 — Nuestro protagonista:** En un pequeño pueblo cercano a Cusco, Wayra despierta mientras su madre prepara alimentos. Un mensajero anuncia que debe presentarse en el chaskiwasi.
- **Viñeta 6 — Comienza la aventura:** Wayra recoge sus pertenencias y sale de casa. Aparece el título del videojuego.

---

## CAPÍTULO I — EL ÚLTIMO MENSAJE

### NIVEL 1 — La primera misión

**Meta del jugador.** Llegar desde la vivienda de Wayra hasta el chaskiwasi y recibir su primer encargo. El pueblo está cerca de Cusco. La historieta se reproduce antes del nivel y su duración se mide aparte.

**Duración objetivo.** Cerca de tres minutos en una primera partida. Los tiempos son orientativos. El jugador puede detenerse y volver sobre sus pasos.

#### 0:00–0:25 — La vivienda

Al amanecer, Wayra está junto a la puerta. Se oye a los vecinos empezar el día y su madre le entrega la chuspa. Un aviso breve indica «Ve a la posta». La madre dice «Ya te esperan. Sigue el sendero junto a los cultivos». El jugador toma el control antes de salir de casa.

**Encuadre.** La vivienda ocupa el fondo y la salida se distingue por la luz exterior. Mostrar W o ↑ cuando el jugador toma el control y S o ↓ si se detiene junto a la puerta.

#### 0:25–1:00 — La calle del pueblo

Wayra pasa junto a viviendas de piedra y techos de paja. Un vecino mueve una cesta y una llama descansa detrás de un cerco. Ambos quedan fuera del espacio de paso. Una piedra baja ocupa el sendero y enseña a saltar con Espacio. Dejar suelo libre antes y después para repetir el salto. Tras cruzarla, el jugador puede volver hacia la casa.

#### 1:00–1:40 — Los cultivos

El sendero pasa al pie de los andenes. Una viga baja obliga a agacharse con C. La cámara deja ver el espacio libre al otro lado. Al soltar C bajo la viga, Wayra sigue agachado hasta tener espacio para ponerse de pie. Tras pasar, un agricultor señala la posta. Su diálogo es opcional y aporta contexto sin retener al jugador.

#### 1:40–2:20 — El camino alto

Una subida corta conecta los cultivos con la posta. El jugador puede subir caminando o saltar un escalón bajo. El techo de la posta se ve al fondo desde el inicio de este tramo. Una llamada de pututu cerca de la entrada anuncia el destino. Guardar un punto de control antes de la subida.

#### 2:20–3:00 — El primer encargo

El jugador entra en el círculo amarillo junto al relevista y se queda quieto un segundo. La entrega es automática y el recado aparece en un panel con la tipografía del Valle.

> «Lleva este quipu a la próxima posta. Di que el paso del río sigue abierto y que pueden enviar provisiones».

El nivel termina al recibir el encargo. Mostrar «Quipu recibido» y guardar el avance con el objeto entregado. Cerrar con una vista al camino que sale del pueblo. La salida habilita el nivel 2 cuando esté disponible.

#### Cámara y controles

- Wayra avanza con W o ↑ y retrocede con S o ↓ por el eje del sendero. A/D y las flechas laterales quedan desactivadas en el pueblo.
- Espacio permite saltar y C agacharse desde el inicio. La entrega se activa al detenerse en el círculo amarillo.
- La cámara lateral sigue a Wayra tanto al avanzar como al retroceder. Conserva la altura al saltar y el ratón no la gira.
- El personaje se orienta en el sentido del movimiento. El escenario mantiene profundidad visual con casas, cultivos y montañas fuera del plano jugable.

#### Recursos y prueba del nivel

Reutilizar el personaje de Wayra, la chuspa, las piedras, la vegetación y las casas del Valle. Preparar para esta escena un interior sencillo, andenes visibles, viga baja, entrada de la posta y una animación breve de entrega. Usar al inicio geometría simple para medir el recorrido.

Probar una primera partida de aproximadamente 2:45–3:15. Medir desde que el jugador recibe el control hasta que acepta el quipu. Ajustar distancias y diálogos si el recorrido es demasiado corto o largo. Comprobar que se pueda retroceder entre encuadres, salir de debajo de la viga y recibir el quipu una sola vez. La duración se consigue con recorrido y acciones, evitando esperas obligatorias.

### NIVEL 2 — El primer recorrido

**Estado de implementación.** Primera versión jugable creada en `Assets/Scenes/Campana/Nivel02_PrimerRecorrido.unity`: recorrido 3D, cultivos, ladera, montones escalonados, paso bajo, arroyo con puente trenzado reutilizado del Valle, refugio y posta. Incluye entrega inicial animada del quipu con subtítulos por hablante; el relevista camina al chaskiwasi, aparta una estera de fibras atada al dintel, entra y la deja caer de nuevo antes de habilitar el movimiento; sendero visible, sombras de hojas y barreras invisibles que siguen el camino a 30 metros de sus costados. Las rocas decorativas se asientan usando los vértices de la malla y la altura real del terreno. Las cuatro viviendas tienen mampostería de piedra gris con bloques biselados en relieve y juntas, conservando sus colisiones y los techos de ichu, ahora con haces superpuestos y aleros irregulares. El mismo modelo de vivienda se reutiliza en el nivel 1. Incluye cámara con colisiones, minimapa, tres puntos de control, registro opcional, pututu con E, diálogo y manta final. El botón del nivel 1 carga esta escena. Se reutiliza el modelo de chaski para los personajes secundarios como representación provisional; los diálogos son escritos. La duración objetivo de 7–9 minutos requiere medir partidas humanas y ajustar el recorrido, no está validada. La animación específica de tocar el pututu queda pendiente de acabado.

**Modalidad.** Entorno 3D con cámara en tercera persona.  
**Escenario.** Camino entre campos de cultivo, laderas, una quebrada pequeña y una posta.  
**Duración objetivo.** Entre 7 y 9 minutos en una primera partida, incluida la llegada.  
**Escena prevista.** `Nivel02_PrimerRecorrido.unity`.  
**Objetivo principal.** Llevar el quipu y el recado oral a la siguiente posta.

#### Historia y propósito

Wayra sale con el encargo que recibió al terminar el primer nivel. Debe comunicar que el paso del río está abierto y que pueden enviar provisiones. Al llegar descubre que el relevista esperado no está. La responsable de la posta recibe el aviso, conserva el registro de llegada y le pide continuar hasta otra estación para averiguar qué ocurrió.

El nivel enseña a recorrer un espacio con profundidad, controlar la cámara, reconocer el camino y anunciarse con el pututu. El misterio se introduce mediante la ausencia del relevista y una respuesta incompleta de la responsable.

#### Inicio — La salida del pueblo · 0:00–0:45

Se muestra una toma breve de Wayra saliendo del chaskiwasi. El relevo que le dio el quipu dice:

> «Sigue el camino hasta la siguiente posta. Al llegar, anuncia tu presencia con el pututu».

La cámara se coloca detrás de Wayra antes de devolver el control. Un tramo ancho y despejado permite probar WASD o flechas en las cuatro direcciones y mirar con el ratón. Mostrar la ayuda de cámara solo al comenzar. El primer letrero se distingue desde la salida.

**Objetivo visible.** «Entrega el mensaje en la próxima posta».

#### Tramo 1 — Entre cultivos · 0:45–2:00

El sendero pasa entre andenes y una zona de pastoreo cercada. Los cultivos quedan a los costados y las viviendas en explanadas propias. Pequeños muros y desniveles orientan al jugador hacia el camino.

Hay un tronco bajo para saltar, un canal estrecho y una roca grande que permite elegir entre subir por piedras escalonadas o rodear por una variante más larga. Las piedras tienen superficies de apoyo visibles y contacto con el suelo.

Un agricultor ofrece un comentario opcional:

> «La posta está después del paso de agua. Hoy no he oído responder a su pututu».

**Punto de control.** Al terminar los cultivos, antes de entrar en la zona de rocas.

#### Tramo 2 — La ladera de piedra · 2:00–3:30

El camino sube por una ladera. El jugador ve el inicio y el final de cada grupo de obstáculos antes de entrar. Dos montones de piedras escalonados permiten enlazar saltos sobre superficies estables. Entre ambos hay un descanso de terreno llano.

La altura de cada apoyo aumenta gradualmente. Como guía inicial, los desniveles consecutivos serán de 0.30–0.50 metros, con apoyos de al menos 1.2 metros de profundidad. La separación horizontal se comprobará con el salto real de Wayra y se reducirá si exige una carrera demasiado precisa.

Al final aparece un paso bajo de madera inclinado, visible desde la cámara de aproximación. Un cartel tallado indica «PASO BAJO · MANTÉN C». La abertura tiene margen para la cápsula agachada y bloquea al personaje de pie. Al salir recupera su altura cuando queda espacio libre.

**Opcional.** En un mirador cercano hay un registro educativo sobre el relevo de mensajes. Se alcanza con un desvío corto que vuelve al sendero.

#### Tramo 3 — El paso de agua · 3:30–5:00

Un arroyo cruza una depresión pequeña. El sonido del agua aumenta al acercarse y el camino permite detenerse para observar. El cruce principal utiliza un paso corto de piedras y una pasarela firme, con barandas o bordes que hagan reconocible el acceso.

La superficie de paso permanece estable. El salto mayor del cruce será menor que la distancia máxima comprobada durante las pruebas. Una caída en una zona peligrosa devuelve al control anterior con el quipu y los objetivos conservados.

Un pequeño refugio después del cruce da un momento de descanso y muestra la posta a distancia. Wayra observa el destino durante unos segundos, con control del jugador.

**Punto de control.** Antes del cruce y otro al alcanzar el refugio.

#### Tramo 4 — El camino de la posta · 5:00–6:30

El último tramo combina curvas amplias, piedras bajas y una pequeña subida. Los obstáculos están más espaciados para permitir que el jugador vuelva a correr. La entrada del chaskiwasi se distingue por su techo de ichu, su letrero tallado y una explanada despejada.

Las casas quedan sobre suelo nivelado. La zona de llegada tiene espacio para detenerse junto a la responsable. El minimapa muestra el destino y la distancia que falta.

Al entrar en una zona de aviso aparece «Pulsa E para anunciar tu llegada». Wayra se detiene para tocar el pututu durante una animación breve. La acción tiene subtítulo y señal visual. Puede repetirse después de unos segundos si el jugador quiere oírla de nuevo.

La responsable sale al encuentro o gira hacia Wayra. El círculo amarillo de entrega se hace visible junto a ella.

#### Llegada — La posta sin relevista · 6:30–8:00

Wayra entra en el círculo y se queda quieto un segundo. Se detiene su desplazamiento y comienza el diálogo.

> **Wayra.** «Traigo el quipu de la posta del pueblo. El paso del río sigue abierto y pueden enviar provisiones».
>
> **Responsable.** «Esperábamos a otro corredor para tomar el relevo. Todavía no ha regresado».
>
> **Wayra.** «¿Cuándo salió?»
>
> **Responsable.** «Antes del amanecer. Lleva este aviso hasta la estación del valle. Pregunta si llegó allí».

La responsable toma el registro, confirma la recepción del recado y prepara un nuevo encargo. La desaparición queda como pregunta para el siguiente nivel. El personaje demuestra preocupación mediante gestos y pausas breves.

Al cerrar el diálogo aparece la manta bordada con el resultado y los botones de navegación. Guardar el nivel completado antes de mostrarla.

**Texto principal.** «MENSAJE ENTREGADO».  
**Texto secundario.** «La posta recibió tu aviso. Un nuevo relevo te espera».  
**Botones.** Repetir nivel, Inicio y Siguiente nivel. Cada botón se habilita cuando su destino esté disponible. El siguiente corresponde al nivel 3.

#### Controles y cámara

- WASD o flechas permiten moverse en el plano del suelo.
- El ratón gira la cámara. Al iniciar, la cámara apunta al primer tramo del camino.
- Espacio permite saltar y C agacharse.
- E activa el pututu en la zona señalada y avanza los diálogos cuando corresponda.
- Esc libera el cursor y permite acceder a los controles de interfaz.

La cámara mantiene distancia suficiente para ver los apoyos de salto y evita atravesar suelo, árboles o edificios. Al chocar con un obstáculo visual, acerca la vista de manera gradual y recupera la distancia al salir. El jugador puede reducir sensibilidad y movimiento de cámara.

Los mensajes de tutorial se ocultan al completar la acción y reaparecen solo si el jugador se queda detenido ante el obstáculo.

#### Mapa y orientación

Minimapa en la esquina superior derecha con vista aérea del recorrido completo, marcador del jugador, posta de destino y distancia restante. Los caminos y los cruces deben verse a su escala de lectura. El sentido del marcador se corresponde con la orientación usada por el mapa y su indicador de rumbo.

Cada bifurcación tiene un letrero tallado y una referencia visual del paisaje. Los desvíos opcionales regresan al camino principal. La dirección del objetivo puede consultarse con una ayuda opcional.

#### Recursos y coleccionables

El quipu se conserva como objeto de misión desde el inicio. Solo se retira del inventario al confirmar la entrega. La responsable proporciona el siguiente encargo dentro de la misma escena de cierre.

Se propone un coleccionable educativo en el mirador y un punto de descanso en el refugio. Comida y resistencia se introducirán cuando el sistema común esté implementado. La ruta principal se balancea para completarse con los controles básicos.

#### Distribución y límites del mapa

Recorrido orientativo de 400–500 metros, ajustado para la duración objetivo. La mayor parte sigue el sendero central, con dos desvíos breves. Las montañas lejanas aportan profundidad y los límites jugables se integran mediante pendientes, cercos y zonas inaccesibles visibles.

Distribuir viviendas en explanadas, cultivos en andenes y obstáculos de salto en tramos de camino con espacio. Mantener despejadas puertas, letreros, controles de reaparición y el círculo de llegada.

El Valle existente sirve de fuente de rocas, vegetación, materiales, construcciones y caminos. La nueva composición sigue esta secuencia de aprendizaje.

#### Sonido, luz y ambiente

Mañana luminosa con sombras legibles. Se oyen pasos según la superficie, viento suave, agua al acercarse al cruce y actividad agrícola distante. El pututu tiene una respuesta visual y un subtítulo para orientar también sin audio.

El techo usa el acabado de ichu trenzado con filtrado. La vegetación mantiene hojas reconocibles y evita hebras tan finas que produzcan líneas o parpadeo a distancia.

#### Guardado y condiciones de finalización

Guardar en la salida, antes de la ladera, antes del agua y en el refugio. Al reaparecer, Wayra queda sobre suelo seguro con resistencia recuperada si ese sistema está activo.

La entrega requiere haber pasado por el recorrido y estar quieto en el círculo de la responsable. El pututu abre la interacción de llegada. Tras recibir el mensaje se marca el nivel completado y se desbloquea el nivel 3 cuando esté instalado.

Los coleccionables son opcionales. El nivel se puede repetir y el guardado impide duplicar recompensas.

#### Pruebas para aceptar el nivel

1. Completar una primera partida en 7–9 minutos, incluidos tutoriales y llegada.
2. Comprobar cada salto con el personaje actual, desde velocidades normales y con margen para aterrizar.
3. Confirmar que las piedras están apoyadas, que la cápsula no atraviesa los obstáculos y que se puede salir del paso bajo.
4. Verificar cámara y minimapa al avanzar, retroceder y rodear las rocas.
5. Recorrer la escena durante varios minutos para revisar rayitas, parpadeos y rendimiento.
6. Probar cada reaparición y la entrega del quipu una sola vez.
7. Comprobar pausa, omitir diálogo, manta final y navegación disponible.

### NIVEL 3 — El valle de los vientos

**Estado:** primera versión jugable implementada en Unity (17 de noviembre de 2026). Comienza saliendo de la segunda posta, sin repetir la entrega del quipu; reproduce la casa, responsable, vegetación y relieve del final del nivel 2 al inicio, y después continúa por una bajada curva entre afloramientos rocosos, recorrido propio de unos 500 m, terreno sin hierba de líneas, sendero, casas de piedra e ichu, ráfagas con abrigo y respuesta de la capa, nueve piedras de cruce, cuatro controles, coca, cancha, ch’arki y agua con inventario y gestos de consumo. Incluye minimapa, pausa, registro opcional, pututu, diálogo y manta final. El nivel 2 permite continuar a esta escena y el menú reconoce su progreso. El nivel 4 permanece deshabilitado hasta crearlo.

**Verificación realizada:** compilación en el editor, 241 muestras de suelo y nueve apoyos del arroyo sin errores en la comprobación geométrica; prueba en Play de devolución de control, referencias de audio, efectos de los cuatro consumibles, apoyo en ladera y transición del diálogo al panel final. Estas comprobaciones no sustituyen una partida humana completa: quedan por medir la duración, el rendimiento y el acabado de las animaciones durante todo el recorrido.

**Ajustes verificados:** el diálogo del caminante conserva prioridad sobre avisos de control; la escena arranca apoyada junto a la responsable de la posta anterior, no contiene arco ni entrega repetida y los cuatro consumibles muestran geometría, terminan el gesto y devuelven el control sin duplicar el gasto de inventario. Resistencia rebalanceada a 1,5 puntos/s corriendo y 3 por salto. El ajuste de los letreros se aplica al renderizar el texto y al reconstruirse su fuente.

**Corrección del agua suspendida:** el objeto del arroyo conservaba por error una traslación de +5 m en Y y +1,96 m en X al adaptar el inicio del nivel. Se restableció su transformación y se proyectó la superficie sobre el TerrainCollider con una separación de 0,018 m; se verificó en Play con rayos de colisión y vista oblicua del cauce. Se excluye el arroyo de las futuras traslaciones del pueblo.

**Caudal aumentado (18 de noviembre de 2026):** agua del cruce a 0,28 m, aproximadamente un metro por encima de la versión anterior, con mayor anchura y riberas adaptadas al nivel. Los nueve apoyos quedan al menos 0,22 m por encima del agua. Los apoyos tienen pequeñas variaciones laterales y de giro; 45 rocas decorativas se distribuyen con posiciones y tamaños irregulares, asentadas sobre el terreno. Compilación y guardado en Unity completados sin errores.

**Río y final revisados:** agua con pendiente suave dentro de un lecho excavado y riberas de piedra, sin láminas suspendidas. El final está en un abrigo abierto de ichu y piedra junto a una quebrada, con pretil y paredes rocosas; no repite la casa del nivel 2. En pausa el puntero queda libre y la cámara no captura clics. Durante el juego, doble clic activa la cámara. Desde la revisión del 18/11/2026, esperar o descansar no recupera resistencia: se utilizan las provisiones repartidas por el camino.

**Continuidad visual:** el nivel 3 comienza en la misma posta donde se entregó el quipu al terminar el nivel 2; conserva su distribución y no repite la entrega. Tras salir aparece el nuevo recorrido. No hay arco de agacharse en este nivel. Los avisos de interacción se muestran aparte del diálogo para que no lo borren; los textos de los letreros se ajustan a la tabla con márgenes.

**Escena creada:** `Assets/Scenes/Campana/Nivel03_ValleVientos.unity`. Para probar directamente: menú de Unity **Chasqui → Abrir nivel 3 · Valle de los vientos**, después Play. Para iniciar la campaña: **Chasqui → Abrir portada y menú principal**.
**Modalidad:** 3D, cámara en tercera persona con ratón.
**Duración objetivo:** 7–9 minutos en una primera partida, sin contar reintentos prolongados.
**Longitud orientativa:** 450–550 metros de ruta principal y dos desvíos opcionales cortos. Ajustar después de medir una partida con la velocidad real del personaje.
**Objetivo:** llevar el nuevo aviso a la estación del valle y preguntar por el relevista desaparecido.
**Tema jugable:** interpretar el viento, elegir un momento seguro para avanzar y administrar el esfuerzo sin perder el mensaje.

#### Continuidad con el nivel 2

Al terminar el nivel 2, la responsable de la posta recibe el recado sobre el río y encarga a Wayra seguir hasta la estación del valle porque el relevista no ha regresado. Al comenzar el nivel 3, Wayra ya lleva ese aviso; no se repite la entrega ni aparece otro emisor. Wayra conserva este encargo como objeto de misión; el quipu anterior ya fue recibido. No duplicar quipus entre escenas ni presentar el nuevo registro como una traducción escrita de cada frase.

El nivel introduce indicios de personas que observan los caminos. Su identidad todavía es desconocida. La misión transcurre en 1533, pero Wayra aún no conoce la noticia que llegará al final. No mostrar armas de fuego ni una batalla española en este tramo: los hechos y personajes locales de la aventura son ficticios.

#### Estructura y ritmo del recorrido

**Inicio — El encargo continúa · 0:00–0:35.**

Una secuencia breve muestra la salida de la posta. Si se llega desde el nivel 2, evitar repetir toda la entrega anterior: la responsable confirma el destino, Wayra ajusta su chuspa y mira hacia el valle.

> **Responsable:** «Lleva este aviso a la estación del valle. Pregunta por el corredor que salió antes del amanecer».
>
> **Wayra:** «Si pasó por allí, encontraré noticias de él».
>
> **Responsable:** «El viento arrecia en la ladera. Busca abrigo antes de seguir».

Subtítulos con nombre del hablante y tiempo suficiente para leer. La cámara pasa de un plano de ambos personajes a la vista de juego mediante una transición suave. Devolver el control al terminar. Permitir omitir la secuencia; omitirla debe dejar al personaje en el mismo punto, con el encargo recibido y los controles activos.

**Tramo 1 — El valle abierto · 0:35–1:45.**

El camino desciende suavemente entre andenes y árboles. Un agricultor trabaja fuera del sendero, con ropa de labor, sin capa ni accesorios de chaski. Los cultivos tienen hojas reconocibles y los árboles quedan fuera de las parcelas.

Hay dos obstáculos separados: un tronco bajo y una pequeña acumulación de piedras escalonadas. Presentarlos con espacio para ver el aterrizaje. No colocar obstáculos delante de una puerta o de un cartel.

La capa, las copas y el sonido del aire muestran una primera ráfaga leve. Aquí el viento es principalmente visual y sonoro: el jugador aprende a reconocerlo sin riesgo de caída.

> **Ayuda breve:** «Observa las plantas y escucha el viento antes de entrar en la ladera».

**Punto de control 1:** explanada al final de los cultivos, aproximadamente a los 100 metros.

**Tramo 2 — La ladera expuesta · 1:45–3:15.**

El sendero recorre una ladera con vistas al valle. Su parte transitable mide inicialmente 3–4 metros de ancho, con rocas de abrigo en dos ensanchamientos. La cámara debe mostrar el siguiente refugio antes de abandonar el anterior.

Las ráfagas tienen tres fases legibles: aviso, intensidad máxima y calma. Propuesta inicial: 1,5 segundos de aviso, 3 segundos de ráfaga y 4–5 segundos de calma, con variación pequeña. Las señales visuales y sonoras coinciden con el momento de la fuerza física.

Durante la primera ráfaga expuesta se indica:

> «Mantén C para agacharte. Refúgiate junto a las rocas cuando sople con fuerza».

Agacharse reduce la influencia del viento y la velocidad. El abrigo de una roca ancha elimina el empuje al estar detrás de ella respecto a la dirección de la ráfaga. El viento puede desviar ligeramente al personaje, pero no debe quitarle por completo el control ni empujarlo fuera de un salto inevitable. No introducir sacudidas intensas de cámara ni rayas rojas en pantalla.

**Punto de control 2:** refugio de piedra antes del cruce de agua, aproximadamente a los 210 metros.

**Tramo 3 — El arroyo de la quebrada · 3:15–4:35.**

Un arroyo nace en una grieta del cerro, desciende por un cauce irregular y atraviesa el valle. Las orillas muestran piedra húmeda, tierra y algunas plantas anchas; evitar rectángulos de agua y extremos visibles del río.

El cruce de este nivel utiliza tres o cuatro apoyos grandes y un paso de piedra corto. Reservar el gran puente colgante como elemento principal del nivel 4. Los apoyos deben sobresalir del agua y tener áreas de aterrizaje claras.

Propuesta inicial: desniveles consecutivos de 0,25–0,40 metros y huecos de 0,5–0,8 metros, sujetos a pruebas con el salto actual. Cada apoyo tendrá al menos 1,4 metros de profundidad útil. El tramo se puede completar sin potenciadores.

El viento baja de intensidad en el cruce. No combinar ráfaga máxima y salto obligatorio en la primera presentación del arroyo.

El agua profunda devuelve al control anterior con un fundido breve. No fingir natación si no está implementada. El agua poco profunda, si existe, tiene suelo y contacto claramente definidos. La condición de caída depende del cauce real, no de una franja rectangular invisible.

**Punto de control 3:** margen segura después del cruce, aproximadamente a los 285 metros.

**Tramo 4 — El refugio del caminante · 4:35–5:45.**

Un refugio de piedra y techo de ichu ofrece una pausa. Una persona del camino puede comentar que vio a alguien vigilar el sendero desde una loma. No hay combate en este nivel.

> **Caminante:** «Vi a dos hombres en la loma. Miraban a quienes pasaban, pero no bajaron al camino».
>
> **Wayra:** «¿Llevaban el quipu de alguna posta?»
>
> **Caminante:** «No alcancé a verlo. Sigue con cuidado».

La conversación es opcional y se activa con E cerca del personaje. No convertir su frase en un letrero de madera. La ruta principal continúa visible y despejada.

Aquí se presenta un punto de descanso y un pequeño abastecimiento opcional. Ver las reglas de resistencia y recursos más abajo. Si el jugador omite la interacción, puede seguir hasta la posta.

**Tramo 5 — La última ráfaga · 5:45–7:00.**

Un recorrido algo más abierto combina dos refugios naturales, una sección baja para agacharse y una última subida corta. El jugador aplica lo aprendido: observa la ráfaga, alcanza el abrigo, espera o avanza agachado y vuelve a correr al llegar la calma.

El paso bajo tiene un dintel inclinado visible y altura compatible con la cápsula agachada. De pie bloquea el paso; agachado permite cruzar en ambos sentidos. Colocar las rocas y muros para orientar, manteniendo una alternativa clara si el diseño no exige cruzarlo.

Al abandonar la ladera se distingue la posta y cambia el sonido: menos viento, más ambiente de la explanada. No añadir enemigos que aparezcan de golpe ni persecución todavía.

**Punto de control 4:** explanada de aproximación a la posta, aproximadamente a los 420 metros.

**Llegada — La noticia incompleta · 7:00–8:15.**

A unos 15 metros de la entrada aparece «E · Anunciar llegada». Wayra se detiene, toma el pututu de la cintura, lo lleva a la boca, toca y lo guarda. La música baja durante el sonido y recupera su volumen al acabar. Los subtítulos indican «[Suena el pututu]».

La persona encargada de la estación aparece en la entrada o gira hacia Wayra. Se activa el círculo amarillo junto a ella, sin colocarlo sobre una roca o una pendiente. Para entregar, Wayra debe estar dentro, sobre suelo y quieto durante un segundo.

> **Wayra:** «Traigo un aviso de la posta anterior. Busco al corredor que salió antes del amanecer».
>
> **Encargado:** «No llegó a tomar el relevo. Un caminante lo vio seguir hacia la quebrada».
>
> **Wayra:** «¿Hacia el puente?»
>
> **Encargado:** «Sí. Y otros hombres preguntaron por él. Lleva este registro a la posta del otro lado. Allí podrán decirte más».

La entrega del nuevo registro se muestra de forma visible, con una sola transferencia. El encargado recibe el aviso de Wayra y proporciona el encargo siguiente. No mostrar un inventario que siga reteniendo el objeto ya entregado.

Una toma breve del camino hacia la quebrada prepara el nivel 4. No mostrar todavía las pertenencias abandonadas: ese descubrimiento pertenece al siguiente nivel.

#### Resistencia, descanso y potenciadores

Estos sistemas son nuevos respecto a los niveles anteriores y deben implementarse y probarse antes de anunciarlos al jugador. No dejar objetos recogibles sin un efecto real.

- **Resistencia:** 100 puntos. Caminar no consume; correr consume 1,5 puntos por segundo; saltar consume 3. Desde el nivel 3 no hay regeneración gratuita al esperar, descansar ni volver a un control. Si se agota, Wayra puede caminar hasta las siguientes provisiones; no queda inmóvil ni pierde un salto que ya comenzó. Recuperar al menos 15 permite volver a correr.
- **Refugios y controles:** protegen del viento y guardan el avance; no reponen resistencia. Mantener E permite abrir la chuspa y consumir lo recogido.
- **Presentación de los consumibles:** cuencos abiertos, granos de maíz tostado, hojas curvadas con nervadura, tiras de carne seca y vaso de cerámica con agua visible. El gesto lleva la mano desde la chuspa hacia la boca, mantiene una breve fase de masticar o beber y baja el brazo. Durante el gesto, una cámara cercana de tres cuartos permite ver la acción y evita obstáculos; al terminar vuelve al seguimiento.

- **Agua — recuperación moderada:** una ración repone hasta 30 puntos de resistencia al completar una animación de beber de 3 segundos. Se encuentra en un recipiente junto al refugio. No da bonificaciones temporales ni se bebe desde una bolsa de tela.
- **Cancha — recuperación rápida:** una porción de maíz tostado repone hasta 20 puntos al completar una animación de comer de 2,8 segundos. Es el alimento más frecuente y permite recuperar un esfuerzo corto sin una pausa larga. No modifica la velocidad ni el gasto de resistencia.
- **Ch’arki — recuperación mayor:** una ración de carne deshidratada repone hasta 45 puntos al completar una animación de comer de 3,6 segundos. Es menos frecuente que la cancha y conviene reservarla para después de un tramo exigente. No aumenta la resistencia máxima ni concede velocidad adicional.
- **Hojas de coca — recuperación pequeña y ahorro temporal:** recuperan hasta 10 puntos y reducen un 20 % el gasto al correr durante 20 segundos, de 1,5 a 1,2 puntos por segundo. No cambian el coste del salto, la velocidad ni su altura. Ambos efectos comienzan al completar el gesto de 2,2 segundos. El temporizador se detiene en pausa; no acumular activaciones. Son reglas ficticias de balance.

**Diferencia de uso:** cancha para una recuperación pequeña y rápida; agua para una recuperación intermedia; ch’arki para una recuperación mayor que requiere más tiempo; coca para gastar menos al correr durante un periodo breve. Son reglas ficticias de balance, no equivalencias nutricionales, afirmaciones médicas ni efectos históricos comprobados.

**Distribución implementada:** ninguna provisión junto al inicio. En los metros 80, 125, 185, 245, 310, 365, 420 y 465 hay respectivamente cancha, coca, ch’arki, agua, cancha, agua, ch’arki y cancha. Están a 2,1 m del eje del sendero sobre apoyos accesibles. La separación máxima es de 65 m. Hay suministros para sostener la carrera y los saltos previstos; no exigir que el jugador encuentre comida escondida o atraviese cultivos.

**Chuspa e interacción:** E guarda una ración cercana sin consumirla. Mantener E abre el selector también junto a las provisiones. Elegir con las flechas y confirmar con E; Esc cierra sin consumir. El selector pausa el movimiento y los temporizadores. Capacidad: cuatro canchas y dos de cada otro recurso. Al terminar el gesto se actualizan barra y contador y se muestra la recuperación efectiva; también se guarda la resistencia.

**Consumo y animaciones:** consumir solo sobre suelo y fuera de saltos, ráfagas expuestas e interacciones de misión. Wayra toma la ración de su recipiente, realiza la acción y vuelve a guardarlo. Cancelar al moverse; si se cancela antes de completarse, no descontar el objeto ni aplicar su efecto. Descontar y aplicar una sola vez al terminar. Agua, cancha y ch’arki no se consumen con la resistencia completa, nunca superan los 100 puntos y no otorgan efectos acumulables. La coca sí puede activarse con la resistencia completa para preparar un tramo.

Si hay varios objetos cerca, seleccionar uno a la vez y mostrar su nombre antes de interactuar. Ninguno debe confundirse con el quipu de misión. Durante la cinemática y la pausa no se pueden recoger ni consumir recursos. Al guardar partida, conservar cantidades de cada ración y tiempo restante de la coca para evitar duplicaciones al cargar.

**Balance:** los consumibles sostienen la carrera; caminar permite alcanzar provisiones si se agota la resistencia. Los refugios no dan energía. Verificar con partidas humanas el gasto por desvíos y saltos adicionales.

#### Coleccionable educativo opcional

Un mirador protegido, conectado al camino mediante un desvío de 10–15 metros, contiene un registro sobre la comunicación mediante relevos. Activarlo con E abre una ficha de lectura con diseño de manta y un botón para cerrar.

Texto propuesto:

> «Los recados recorrían largas distancias mediante relevos entre mensajeros. El recorrido dependía de caminos, postas y personas que conocían el territorio».

Contabilizar «Registros 0/1» y guardar su descubrimiento una sola vez. Los datos históricos y los nombres locales que se incorporen a la ficha deberán verificarse con fuentes antes de publicar. La ficha no atribuye una fecha exacta de origen al oficio.

#### Animaciones y actuación

**Entrega inicial y final.** Los personajes miran primero a su interlocutor y después al objeto. Un hombro inicia el gesto, el brazo se extiende con aceleración suave y el receptor responde con un pequeño retraso. El quipu permanece sujeto hasta el momento de contacto y cambia de mano una sola vez. Evitar brazos sincronizados como espejo, codos que se invierten, muñecas caídas y cordones que flotan. Añadir respiración y movimientos sutiles de cabeza, sin balancear todo el cuerpo continuamente.

**Caminar y correr.** Ajustar la velocidad de la animación al desplazamiento real; sin pies hacia atrás ni deslizamiento perceptible. Al girar, reducir la marcha, orientar el cuerpo y acelerar otra vez. El personaje no cruza un muro para alcanzar una marca de animación.

**Viento.** En ráfaga, inclinar ligeramente torso y cabeza contra el aire, con brazos que ayudan al equilibrio. Los pies mantienen apoyo. Agacharse entra y sale con transición; bajo un techo se conserva la postura baja hasta poder levantarse.

**Salto.** Anticipación corta, impulso, fase aérea, recepción con flexión de rodillas y retorno al movimiento. No reproducir aterrizaje antes de tocar suelo ni fijar la duración del vuelo independientemente de la física.

**Pututu.** Sacar de la cintura, sujetar, acercar a la boca, reproducir sonido y guardar. El instrumento no se duplica en la cintura y la mano. La animación espera la duración real del audio; el sonido comienza cuando la caracola llega a la boca.

**Personajes secundarios.** Ropa y siluetas distintas para campesino, caminante y encargado. Si alguien entra en una vivienda, debe caminar por su abertura, apartar la estera, cruzar el umbral y soltarla. No usar una hoja rígida que gire como puerta moderna.

**Ropa y cabello.** En reposo, la lliclla cae hacia la espalda por gravedad. Al correr o recibir viento, responde con retraso y se abre moderadamente hacia los costados. No alargar el tejido para simular viento. Comprobar contacto con cuello, hombros, chuspa, uncu y brazos. El cabello se mueve con amplitud pequeña, conservando su volumen y sin atravesar la cara.

#### Cámara, controles y pausa

WASD o flechas para moverse; ratón para mirar; Espacio para saltar; C para agacharse; E para interacción contextual. Control no activa agacharse. Mantener la misma carrera automática del nivel 2; si se añade una tecla de carrera, explicarla y aplicarla de forma coherente a ambos niveles.

La cámara sigue al personaje, reduce la distancia ante obstáculos y se recupera al despejarse. No atravesar casas, troncos ni laderas. Evitar que la copa de un árbol oculte permanentemente al jugador. Ofrecer sensibilidad ajustable y desactivar cualquier sacudida opcional.

Esc abre una manta de pausa con Reanudar, Reiniciar desde el control y Menú principal. Detiene movimiento, cronómetros de ráfaga, consumibles y cinemáticas. Reanudar conserva estados, sin lanzar un salto ni una interacción por una tecla mantenida. Al volver al menú se restaura la escala de tiempo.

#### Construcción del mapa y colisiones

El sendero tiene tierra compactada y tramos de piedra con bordes irregulares, y se reconoce también en el minimapa. Su superficie visual y su colisión coinciden. Ningún acceso al arroyo, apoyo o umbral deja hundirse los pies. Las uniones importantes tienen transiciones suaves y se prueban en ambos sentidos.

Las barreras invisibles siguen las curvas a unos 30 metros de los costados del camino, con altura suficiente para no atravesarlas saltando. Los desvíos, refugios y coleccionables quedan dentro de este espacio. Las montañas de fondo no exigen poblar todo el terreno de objetos interactivos.

Los letreros se ubican cerca del borde del sendero, con el cartel entero fuera del paso. Dejar despejada la vista de aproximación; ningún árbol o roca debe ocultarlos. Usar mensajes cortos tallados, como «PASO DEL VIENTO», «ABRIGO» y «POSTA DEL VALLE». Las conversaciones aparecen como subtítulos, no como letreros que hablan.

Las viviendas usan paredes de piedra con juntas y techos de haces de ichu. Quedan sobre explanadas propias, fuera de los andenes. Las esteras de entrada son flexibles y usan sonido de fibras, sin golpes de tablones.

Asentar las rocas usando su geometría real y la altura del terreno en varios puntos. Los apoyos transitables tienen colisión continua, sin huecos ni bordes invisibles elevados. Los árboles bloquean con el tronco; las hojas no forman jaulas de colisión que atrapen al jugador. Despejar los cultivos y el espacio donde permanecen los personajes secundarios.

#### Iluminación y sonido

Mañana algo más fresca que en el nivel 2. La niebla lejana aporta profundidad, pero permite ver el siguiente apoyo. Las copas proyectan sombras de hojas; su alcance y calidad se ajustan al rendimiento disponible.

La mezcla tiene música, ambiente, efectos e interfaz separados. El viento aumenta durante la ráfaga y baja tras una roca; no saturar los altavoces. El arroyo se oye suavemente cerca del cauce y disminuye al alejarse. Los pasos alternan grabaciones según pasto, tierra, piedra o cubierta de fibras; su cadencia sigue la distancia recorrida y se detiene en el aire.

El salto usa impulso de pie y roce de ropa. Al aterrizar se oye el contacto correspondiente a la superficie. Agacharse utiliza un roce breve, no un sonido que se repite cada fotograma.

Al tocar el pututu, bajar suavemente la música aproximadamente al 40 % de su volumen previo y el ambiente al 55 %. Recuperarlos después de guardar la caracola. Si la entrega termina durante esta acción, la mezcla final tiene prioridad y no debe volver a subir por una rutina anterior.

Al aparecer la manta de misión completada, música y ambiente bajan al 50 % de sus valores de exploración en aproximadamente 1,2 segundos. Conservar el volumen general elegido por el jugador.

#### Minimapa e interfaz

Mostrar el recorrido completo con norte fijo, ubicación y rumbo de Wayra, arroyo, cruces y posta. La posición se calcula desde la cámara real del minimapa para evitar inversión de ejes. No dibujar una línea de ruta sobre un mapa que representa otro terreno.

Mantener objetivo breve, distancia al destino, quipu de misión y registro opcional. La barra de resistencia aparece al gastar esfuerzo y se atenúa al recuperarse. Mostrar el potenciador solo mientras esté activo. No cubrir el centro del salto con tutoriales o mensajes.

Los textos conservan el estilo de tejido y tonos tierra, con suficiente contraste. El tamaño debe ser legible a 1280 × 720. La historia completa sigue accesible desde el menú principal, sin mezclarla con avisos de control.

#### Guardado y finalización

Guardar al comenzar, en cada punto de control y al completar. Registrar escena, punto seguro, encargo vigente, coleccionable y consumibles recogidos. No reaparecer con el personaje dentro de una roca, en el cauce o bajo una viga.

Al caer, conservar el encargo y el coleccionable; reponer la resistencia básica. No duplicar consumibles ya recogidos ni descontar una recompensa dos veces. Al reiniciar el nivel desde cero, explicar qué progreso local se reinicia, manteniendo los niveles desbloqueados.

La llegada requiere haber recorrido los controles obligatorios, anunciarse, guardar el pututu y detenerse junto al encargado. Bloquear la repetición del diálogo final durante su ejecución.

**Manta final:**

> **AVISO ENTREGADO**
>
> El relevista no llegó al valle. Su rastro continúa hacia la quebrada.

Botones ordenados: Repetir nivel, Menú principal y Siguiente nivel. El último carga `Nivel04_PuenteAbismo` solo cuando exista y esté incluido en la campaña; mientras tanto, deshabilitarlo y mostrar «Nivel 4 en preparación». Guardar la finalización antes de habilitar navegación.

#### Reutilización y organización en Unity

- `Assets/Scenes/Campana/Nivel03_ValleVientos.unity`: escena del nivel.
- `Assets/Niveles/ValleVientos/`: terreno, cauce, mallas de apoyos y composición propia.
- `Assets/Audio/Nivel03/`: sonidos nuevos con sus fuentes y licencias; reutilizar las bibliotecas anteriores cuando correspondan.
- `Assets/Scripts/Mundo/`: misión, zonas de viento y controles de progreso. Separar estos comportamientos del dibujo de interfaz.
- Prefabs compartidos para vivienda, letrero, rocas y personajes; variantes para secundarios y cambios de ropa. No modificar el prefab del jugador para vestir a un campesino.

Reutilizar el acabado de piedra, ichu y tejidos; los árboles con sombras, los pasos y el pututu. Crear una distribución nueva, sin copiar casas o carteles a posiciones que entren en conflicto con el relieve. El Valle anterior continúa como borrador y no sustituye esta escena.

#### Rendimiento y pruebas de aceptación

El objetivo es una versión estable en el equipo actual. No prometer ausencia absoluta de errores ni fluidez sin medir. Probar Editor y compilación por separado; no generar un EXE hasta que se solicite.

1. Medir una primera partida y ajustar la ruta al objetivo de 7–9 minutos sin esperas artificiales.
2. Completar sin consumibles, sin coleccionables y usando únicamente los controles básicos.
3. Recorrer el camino en ambos sentidos, bajo cada fase de viento, y comprobar que se puede salir de refugios, pasos bajos y alrededores de árboles.
4. Probar cada salto caminando y corriendo, incluyendo aterrizaje en el borde y caída al arroyo. No permitir pies hundidos ni saltos obligatorios sin margen.
5. Revisar piedras, casas, cultivos y letreros desde la cámara del jugador. Ninguna roca flota, ningún personaje ocupa una piedra y ningún árbol invade el cultivo o tapa el mensaje.
6. Comprobar las barreras a ambos lados de cada curva y que todo desvío opcional sea accesible.
7. Revisar cada entrega, giro, manipulación de la estera y uso del pututu a velocidad normal y lenta. Confirmar un solo instrumento y un solo quipu durante sus transferencias.
8. Pausar durante ráfaga, salto, consumo, conversación y cinemática; reanudar sin saltos de estado ni sonidos duplicados.
9. Caer y cargar partida desde cada control, cerrar y volver a abrir, y completar dos veces. Confirmar guardado correcto, sin recompensas duplicadas.
10. Verificar minimapa, subtítulos y botones a 1280 × 720 y 1920 × 1080, y comprobar el volumen durante pututu y manta final.
11. Medir CPU, GPU y memoria en las zonas de árboles, viento y agua. Ajustar sombras, distancia de dibujo y frecuencia del minimapa según los resultados.
12. Mantener geometría de paja agrupada y texturas filtradas; comprobar varios minutos que no reaparezcan rayitas, parpadeos, errores de consola o acumulación de objetos temporales.
13. Probar la cadena completa menú → nivel 1 → nivel 2 → nivel 3, y la vuelta al menú desde la pausa y la manta final.

### NIVEL 4 — El puente del abismo

**Estado:** primera versión jugable construida en Unity el 18 de noviembre de 2026. Escena `Assets/Scenes/Campana/Nivel04_PuenteAbismo.unity`, conectada al botón Siguiente del nivel 3 y a Continuar en el menú. Incluye el mirador compartido, descenso, puente de ichu de 36 metros, marcha cuidadosa, viento sobre cuerdas y personaje, río al fondo, controles, inventario persistente, alimentos, pausa, caídas mortales, reintento y examen animado de pertenencias con subtítulos y manta final.

**Verificación realizada en una etapa anterior:** 145/145 muestras del piso del puente con apoyo, recorrido automatizado mediante el mismo controlador del personaje hasta la otra orilla y los controles, muerte por caída de más de seis metros y por caer al abismo, reaparición en el último control, cursor libre en pausa, consumo de cancha y final tras examinar los objetos. La referencia antigua a un nivel 5 inexistente ya no aplica: comprobar ahora que Siguiente carga su escena de trabajo. La duración de 5–7 minutos y el rendimiento sostenido requieren medir partidas humanas; no se han validado como resultados.

**Acabado y límites actuales:** locomoción y gestos utilizan el rig existente. Se conserva el piso curvo estable y se limita el movimiento a cuerdas superiores, compensación corporal y ropa para no separar los pies del apoyo. No se simula estructuralmente todo el puente con cuerpos rígidos. Los diálogos son escritos; no hay voces grabadas.

**Escena creada:** `Assets/Scenes/Campana/Nivel04_PuenteAbismo.unity`. Para probarla directamente: **Chasqui → Abrir nivel 4 · El puente del abismo**, después Play.

**Ajustes de continuidad y chuspa:** al pasar desde el nivel 3 se conservan la posición relativa del jugador, su orientación y el encuadre de la cámara. El mirador comparte relieve, vegetación y camino inicial de 5,2 m de ancho. E recoge provisiones próximas; mantener E abre la chuspa incluso junto a ellas. Capacidad: cuatro raciones de cancha y dos de cada otro recurso. Se prepara al menos una coca y un ch’arki al entrar; el resto del inventario se conserva. El gesto de consumo alcanza el bolso real antes de mostrar el alimento y llevarlo a la boca. Verificados recogida con E, prevención de duplicados y consumo de ch’arki y coca.

**Salida del nivel:** después de las pertenencias, el sendero continúa hasta unos 423 m y gira hacia la montaña. El final narrativo ocurre al examinar el hallazgo; el camino visible sigue más allá y se pierde tras el recodo.

**Río, consumo y reintento (18/11/2026):** agua elevada de −21,15 m a −18,5 m; superficie recortada según la intersección con las orillas del terreno. Se retiraron las filas de grandes rocas y se sustituyeron por doce piedras dispersas, principalmente sumergidas. Hay un control adicional a los 68 m, antes de la ladera expuesta: al reintentar se regresa al apoyo seguro sin reproducir la presentación. El gesto de comer elige el hombro más cercano a la chuspa, mantiene el codo hacia fuera y lleva la mano por delante del torso. Oculta el puntero durante el gesto, conserva el modo de cámara anterior y respeta el cursor de pausa.
**Modalidad:** 3D en tercera persona, cámara con ratón y protección contra obstáculos.
**Duración objetivo:** 5–7 minutos en una primera partida. Es una estimación de diseño que deberá medirse jugando; no alargar artificialmente la travesía con esperas.
**Longitud orientativa:** 350–450 metros de recorrido, incluido un puente de unos 30–40 metros. Ajustar las medidas al movimiento real del personaje.
**Objetivo:** atravesar la quebrada, buscar al relevista desaparecido y seguir su rastro hacia la montaña.
**Tema jugable:** avanzar con cuidado sobre un puente de fibras, interpretar el viento y observar el entorno.
**Diferencia respecto al nivel 3:** recorrido más estrecho y vertical, gran profundidad visible, puente como elemento central y final de investigación. No repetir el paseo por el valle ni otra entrega de quipu.

#### Continuidad exacta con el nivel 3

El nivel comienza en el mismo mirador de la quebrada donde terminó el nivel 3: conservar el abrigo abierto de ichu, los pilares, banco, pretil, rocas y encargado en sus posiciones relativas. Wayra aparece donde se detuvo para hablar. No volver a la posta del nivel 2 ni cambiar inexplicablemente de lugar.

El inicio muestra la salida que antes quedaba más allá del mirador. El camino desciende pegado a la pared de roca y revela el puente al doblar un recodo. Compartir esta pequeña zona de enlace mediante un prefab o subescena para que futuros cambios se reflejen en ambos niveles.

Wayra conserva el registro y el recado recibidos al finalizar el nivel 3. No recibe otro quipu al empezar ni devuelve su encargo a una copia del mismo personaje.

**Presentación inicial, 5–8 segundos y omisible:**

- Plano breve desde el mirador hacia el recodo; todavía no enseñar todo el puente.
- Encargado: «El paso sigue abierto. Si buscas al corredor, pregunta en el camino de la montaña».
- Wayra asiente, ajusta la chuspa y se orienta hacia la salida. No realizar otra animación de entrega.
- La cámara vuelve suavemente detrás de Wayra y devuelve el control. E permite omitir; Esc pausa también esta presentación.

La aventura mantiene la época y la ficción narrativa ya definidas. No introducir españoles, armas de fuego ni noticias sobre Atahualpa en este nivel.

#### Aspecto del escenario

La quebrada debe sentirse distinta del valle: paredes rocosas altas, repisas, un sendero tallado en la ladera, vegetación dispersa y agua al fondo. La profundidad se comunica con perspectiva, bruma suave y sonido lejano, sin ocultar los apoyos del jugador.

El río recorre el fondo del barranco, entre riberas que tocan el agua. Su malla, posición del objeto y altura del terreno se verifican juntas: no volver a producir una cinta suspendida ni rocas flotantes. La mayoría de las piedras del cauce estarán parcialmente sumergidas; unas pocas quedarán enterradas en las orillas.

No llenar las paredes verticales de piedras pequeñas como si estuvieran pegadas en el aire. Los salientes deben pertenecer a la forma de la pared o estar apoyados sobre una repisa real. Usar conjuntos grandes de roca antes que cientos de objetos sueltos.

Luz de tarde algo más fría que en el valle, con reflejos suaves en el agua. Mantener legibilidad bajo el abrigo y en el interior de los recodos. La niebla no debe convertir la otra orilla en una pared opaca.

#### Recorrido completo

**Tramo 1 — Salida del mirador, aproximadamente 0:00–0:45.** Wayra deja atrás al encargado y avanza por un sendero de piedra junto al pretil. Un cartel junto al camino indica «PASO DE LA QUEBRADA». La composición muestra una salida clara; no colocar otro arco para agacharse ni repetir las hileras de obstáculos del nivel anterior.

No colocar comida junto al banco inicial. La primera provisión del nivel 4 aparece a los 64 m; las siguientes sostienen el recorrido. No obligar a comer con la resistencia completa.

**Tramo 2 — Descenso por la ladera, aproximadamente 0:45–1:45.** El sendero baja mediante peldaños anchos e irregulares. Hay dos pequeñas interrupciones que se superan con saltos cortos y una repisa de descanso. Cada lugar de recepción debe verse antes de saltar. No poner paredes invisibles sobre un apoyo que parece accesible.

En el recodo se revela por primera vez el puente completo y el río muy abajo. Una breve orientación de cámara puede acompañar el descubrimiento, sin quitar el control ni girar bruscamente la vista. Aquí se registra el primer punto de control.

**Tramo 3 — Preparación en el estribo, aproximadamente 1:45–2:20.** Una zona de piedra firme permite observar las cuerdas y la otra orilla. El puente se mueve ligeramente, las fibras crujen y el viento se escucha con más claridad. No lanzar al jugador al puente durante una ráfaga máxima.

Ayuda: «El puente se mueve con el viento. Avanza con calma y mantén C para bajar el cuerpo». El texto aparece una vez y vuelve a consultarse al acercarse al estribo. No interrumpir la observación con un panel grande.

**Tramo 4 — Cruce del puente, aproximadamente 2:20–3:30.** El primer tercio permite aprender el balanceo con viento suave. En el centro llega una ráfaga anunciada; la postura baja reduce el desplazamiento y la agitación de la ropa. El último tercio tiene algunas fibras superficiales desgastadas que crujen, pero conserva una ruta de apoyo continua.

El puente no es una secuencia de tablones de madera flotantes. La dificultad consiste en avanzar y mantener una dirección estable; no exigir saltar sobre agujeros invisibles ni depender de un botón pulsado en un único fotograma. El cruce no tiene que durar más por obligación si el jugador comprende el comportamiento rápidamente.

**Tramo 5 — La otra orilla, aproximadamente 3:30–4:30.** El segundo estribo conduce a una explanada de roca, visualmente distinta de la salida. Se registra otro control al tocar suelo firme. Wayra puede recuperar el aliento o revisar su chuspa, mientras el sonido del puente se aleja.

Un desvío breve permite observar los anclajes del puente y consultar un registro educativo opcional. No colocar el coleccionable al borde de una caída sin apoyo ni exigir volver a cruzar para encontrarlo.

**Tramo 6 — Las pertenencias abandonadas, aproximadamente 4:30–6:00.** A unos metros del sendero, en una repisa segura protegida por una roca, se ve una chuspa gastada, una sandalia suelta y fibras de una faja. La disposición debe parecer una escena encontrada, no una fila de premios brillantes.

Wayra se acerca y aparece «E · Examinar las pertenencias». Mantener el texto de interacción separado de los subtítulos. Al pulsar E, se agacha, observa la chuspa y levanta brevemente una pieza de tejido; sus manos deben llegar al objeto y devolverlo al mismo lugar.

Subtítulos propuestos:

- Wayra: «Una chuspa de corredor… ¿por qué la habrá dejado aquí?».
- Wayra: «El sendero continúa hacia la montaña. Tengo que seguir».

El hallazgo no demuestra por sí solo una muerte ni un ataque. No mostrar al relevista muerto ni explicar todavía qué ocurrió. El nivel 5 desarrolla la siguiente pista.

#### Puente de fibras: forma y funcionamiento

La referencia visual es la tecnología de puentes de fibras vegetales representada por Q’eswachaka, ya recogida en la fuente H10. El lugar del juego es ficticio: no anunciar que se reproduce exactamente el puente real ni atribuirle dimensiones inventadas.

- Cables principales gruesos y trenzados, piso tejido, amarres visibles y pasamanos de fibras a ambos lados.
- Estribos de piedra conectados al sendero; ninguna entrada elevada sobre el terreno ni pies hundidos al pasar del suelo al tejido.
- Anchura suficiente para leer los límites y caminar con la cámara detrás del personaje. Propuesta inicial: 1,6–1,9 metros útiles.
- Curva de suspensión suave: la superficie visual y la colisión recorren la misma altura, sin utilizar un collider plano debajo de un piso curvo.
- Balanceo contenido, con inicio y retorno progresivos. No estirar el tejido como goma ni separar las cuerdas del estribo.
- Barreras laterales ajustadas a los pasamanos; no una caja invisible alta que impida saltar lejos del puente.
- No permitir que el personaje atraviese las cuerdas o se quede atrapado entre varios colliders pequeños.

**Propuesta técnica inicial:** segmentar la superficie de apoyo y mantener colisiones simples y continuas. El movimiento visual del piso debe coincidir con el apoyo del personaje. Si aún no se logra una plataforma móvil estable, reducir el balanceo antes de entregar una versión en la que los pies floten o atraviesen el tejido. No resolverlo aumentando la cámara temblorosa.

En el puente, el desplazamiento pasa suavemente a una marcha cuidadosa; no correr automáticamente sobre el vacío. Al salir, recuperar el control normal sin cambiar la dirección elegida. Antes de entrar debe quedar clara esta diferencia de movimiento.

#### Viento, resistencia y recursos

El viento conserva señales previas: sonido, movimiento de cuerdas, ropa y vegetación. La ráfaga fuerte se anuncia al menos 1,5 segundos antes. No aplicar una fuerza lateral oculta que empuje al personaje fuera del puente sin tiempo para reaccionar.

C agacha a Wayra y reduce la exposición. No modificar su altura de forma que atraviese el piso o deje de caber entre los pasamanos. La cámara acompaña la postura sin esconder el camino.

Mantener el balance del nivel 3: 100 puntos, correr gasta 1,5 por segundo y saltar 3. No hay recuperación automática ni energía gratuita al reintentar. Caminar y la marcha cuidadosa del puente no gastan resistencia. Agotarse no bloquea el paso ni provoca una caída automática.

Conservar los efectos diferenciados y sus animaciones:

- Cancha: recupera hasta 20 puntos en 2,8 segundos.
- Ch’arki: recupera hasta 45 puntos en 3,6 segundos.
- Agua: recupera hasta 30 puntos en 3 segundos, con vaso de cerámica.
- Coca: recupera hasta 10 puntos y reduce un 20 % el gasto al correr durante 20 segundos, tras el gesto de 2,2 segundos.

Provisiones del nivel 4: cancha a los 64 m, agua a los 139 m, ch’arki a los 219 m, agua a los 280 m y ch’arki a los 330 m. La coca se conserva en la chuspa; no es requisito para cruzar. Los objetos tienen nombres legibles y se guardan antes de consumirlos.

**Continuidad de inventario implementada:** transferir las cantidades y el estado de los recursos desde el nivel 3. No reiniciar la chuspa al cambiar de escena, no duplicar las provisiones al cargar y no introducir valores negativos. Las raciones recogidas persisten al volver al control; una ración cancelada no se descuenta.

Comer y beber solo se permiten en suelo firme, fuera del puente y de sus entradas estrechas. La cámara de consumo debe evitar paredes y volver al seguimiento; Esc congela el gesto y libera el puntero. El nivel puede completarse caminando y sin usar coca.

#### Animaciones necesarias

**Salida:** asentimiento y ajuste breve de la chuspa, sin otra entrega del mensaje.

**Descenso y saltos:** apoyo sobre peldaños, anticipación, impulso, vuelo y recepción según el contacto real. No repetir un ciclo de carrera hacia atrás ni hacer aterrizajes antes de tocar el suelo.

**Cruce:** pasos cortos, torso que compensa ligeramente el balanceo y brazos que se abren con moderación. Si una mano toca un pasamanos, debe seguir su posición; no atravesarlo ni agarrar aire. La pose de equilibrio no sustituye la animación de los pies.

**Ropa y cabello:** la capa responde al viento y cae al detenerse, con colisiones contra cuerpo y chuspa. El cabello acompaña el movimiento con amplitud contenida; no debe comportarse como un casco rígido ni atravesar los hombros.

**Hallazgo final:** orientar el cuerpo hacia la chuspa, bajar, extender la mano, observar el tejido y devolverlo antes de levantarse. Interpolar cada fase y permitir omitirla con E, dejando los objetos y al personaje en un estado válido.

No llamar terminada una animación solo porque el texto aparece: comprobar también manos, contacto con el piso, objetos y devolución del control.

#### Cámara, interfaz y sonido

La cámara mantiene a Wayra cerca del centro. En los recodos evita la pared sin atravesarla ni acercarse tanto que oculte los pies. En el puente no oscila con toda la amplitud del tejido ni obliga a mirar al fondo del barranco.

Minimapa completo en la esquina superior derecha, con dirección consistente, ubicación del jugador, puente y salida. Marcar el destino del tramo; no revelar la chuspa abandonada desde el inicio. Actualizar con frecuencia limitada para evitar otra cámara de alto coste en cada cuadro.

Indicaciones, letreros y subtítulos mantienen el estilo legible del juego. El texto debe ajustarse al soporte con margen, incluidos los carteles pequeños. Las ayudas son una convención de interfaz del videojuego.

Doble clic activa la cámara durante el juego. Con Esc abierto, el puntero está visible y libre; ningún clic de los botones puede volver a capturarlo. Reanudar, volver al control y menú funcionan con un clic normal. Las mismas reglas se aplican a la manta final.

Sonido previsto: agua lejana con posición espacial, viento por exposición, crujidos de fibra por paso y tensión, sandalias sobre piedra o tejido, ropa y acciones. No utilizar golpes de madera para un piso de fibras. Variar los pasos sin repetir siempre la misma muestra.

La música deja oír el río y las cuerdas. Si se permite tocar el pututu desde el estribo, la música baja mientras suena y se recupera después; tocarlo no genera una respuesta que contradiga el misterio. Durante los subtítulos importantes y al terminar, reducir el fondo aproximadamente a la mitad, con una transición suave.

#### Controles, caídas y guardado

Tres controles seguros: salida del mirador, estribo antes del puente y explanada después del cruce. Guardar al estar apoyado; no guardar en mitad de un salto, sobre el puente o durante una caída.

**Caída mortal al barranco.** Si Wayra pierde el apoyo de la ladera rocosa o del puente y cae al abismo, muere. Las zonas profundas del barranco y el río del fondo son mortales; no permiten aterrizar y seguir caminando debajo del nivel. La profundidad y los bordes deben comunicar el peligro antes de saltar. No colocar una pared invisible que impida toda caída.

**Caídas a superficies seguras.** Un salto normal o una caída pequeña sobre una repisa transitable no mata al personaje: reproduce recepción y recuperación del equilibrio. Como valor inicial de balance, una caída libre de 6 metros o más hasta una superficie firme es mortal; medir el descenso vertical real desde que pierde apoyo, no la distancia horizontal ni cada peldaño de una bajada. Ajustar el umbral después de probar los saltos previstos. Entrar en una zona de muerte del abismo es mortal independientemente de ese umbral.

**Secuencia de muerte.** Bloquear el movimiento y las interacciones una sola vez, cancelar el consumo sin gastar una ración incompleta y dejar de reproducir pasos. Mostrar una caída breve, sin detalle gráfico, seguida de un fundido y el mensaje «Has caído al abismo». No mantener al jugador esperando hasta tocar el fondo de un barranco muy profundo. Dar la opción «Reintentar» y permitir confirmarla con E o con un clic; Esc conserva acceso al menú de pausa.

Al reintentar, reaparecer en el último control seguro con un fundido corto y sin reconstruir duplicados del personaje. Reiniciar velocidad vertical y horizontal, postura, animación de caída y estado de la cámara. Conservar misión, coleccionables y cantidades válidas del inventario; no duplicar alimentos ni devolver los ya consumidos. Restaurar la resistencia al valor registrado al activar el control, con un mínimo de 15 puntos para evitar un bloqueo; guardar el nuevo inventario al consumir, sin convertir la muerte en una forma de reabastecerse. No reproducir múltiples impactos o pasos por el teletransporte.

**Detección implementada en la primera versión de Unity:** volúmenes de muerte limitados al abismo y seguimiento de la altura de caída hasta el contacto real con suelo. Excluir al propio personaje de las comprobaciones de apoyo y respetar el movimiento del puente para no acumular caídas falsas con su balanceo. Una bandera de muerte impide disparar varias veces la secuencia. Probar caída desde ladera, desde puente y desde un salto, además de peldaños, repisas y reaparición.

Evitar paredes invisibles sobre el camino o límites atravesando el puente. En el resto del mapa, colocar los límites donde el paisaje comunica que termina la zona accesible. No usar una barrera para ocultar una entrada mal alineada.

Pausar y volver al menú no debe perder el control alcanzado. Repetir nivel reinicia sus objetivos de forma explícita y no borra los niveles anteriores.

#### Final y enlace con el nivel 5

El nivel termina al examinar las pertenencias y completar u omitir válidamente la animación. No colocar otro encargado esperando un quipu ni repetir el círculo de entrega del nivel 3.

La cámara encuadra el sendero que sube hacia la montaña. Wayra guarda su propio encargo, se levanta y mira la salida. Música baja y aparece la manta bordada:

**«AL OTRO LADO DEL ABISMO»**

«El puente quedó atrás. Las pertenencias del corredor están abandonadas, pero su rastro continúa hacia la montaña».

Botones ordenados: repetir, menú principal y siguiente nivel. El botón siguiente carga `Nivel05_MontanaSagrada` únicamente cuando exista y esté incluido en la campaña; mientras tanto, mostrar «Nivel 5 en preparación» sin permitir una carga fallida.

El nivel 5 empieza exactamente en esta explanada: mismas pertenencias, roca de abrigo y acceso al sendero de montaña. No repetir la búsqueda ni desplazar a Wayra a otro pueblo.

#### Recursos reutilizables y trabajo nuevo

Reutilizar personaje, locomoción, ropa, cámara, chuspa, comida, audio compatible, interfaz tejida, roca y materiales de ichu. Reutilizar el mirador final del nivel 3 como zona de enlace compartida.

Crear el relieve de la quebrada, sendero de descenso, estribos, puente largo, comportamiento de marcha cuidadosa, apoyos sincronizados, animación de equilibrio, conjunto de pertenencias y examen final. El puente del Valle sirve de referencia visual, no se estira sin revisar malla, colisiones y trenzado.

Agrupar fibras y rocas lejanas, reutilizar materiales y limitar sombras pequeñas. No generar cada hebra como objeto con collider ni simular todo el puente como miles de rigidbodies. Priorizar fluidez y apoyo estable antes de añadir detalle.

#### Comprobaciones antes de dar el nivel por terminado

1. La transición 3 → 4 conserva la posta y el encargo; no se repite la entrega.
2. Todo el recorrido es completable con teclado, cámara y salto habituales, también con resistencia baja.
3. Estribos, piso y personaje coinciden: no hay escalones invisibles, hundimientos ni pies en el aire.
4. Viento y balanceo tienen aviso, amplitud razonable y colisiones coherentes.
5. Agua dentro del cauce, transformación del objeto correcta y rocas apoyadas o parcialmente sumergidas.
6. La ropa y las manos no atraviesan cuerpo, cuerdas ni objetos examinados.
7. Esc pausa presentación, movimiento, consumo y examen; los botones aceptan clic sin capturar la cámara.
8. Inventario y controles sobreviven a reintentos y cambios de escena sin duplicaciones.
9. El registro es opcional y el hallazgo final solo se completa una vez.
10. La manta final y el botón siguiente cargan el nivel 5 existente después de guardar la finalización.
11. Medir una primera partida para ajustar la duración; probar varios minutos en la computadora del proyecto y revisar consola, memoria y rendimiento.

### NIVEL 5 — La montaña sagrada

**Estado:** existe una escena de trabajo en Unity. Este apartado describe el diseño objetivo y sus comprobaciones, no certifica que todas las animaciones y encuentros estén terminados.

**Escena:** `Assets/Scenes/Campana/Nivel05_MontanaSagrada.unity`.
**Modalidad:** 3D en tercera persona, con seguimiento y giro de cámara mediante ratón.
**Duración objetivo:** 5–7 minutos en una primera partida, incluidos observación y encuentro final. Medir jugando; no conseguir esa duración con esperas obligatorias.
**Recorrido orientativo:** unos 450 metros de sendero ascendente con curvas. Las distancias de los tramos se miden sobre el camino, no desde la cámara ni en línea recta hasta el destino.
**Objetivo principal:** seguir el rastro del corredor y alcanzar el tambo de la ladera alta.
**Objetivo final:** hablar con un viajero herido que aporta una pista sobre las postas.
**Diferencia respecto al nivel 4:** ascenso entre roca, ichu y niebla, un paso afectado por un desprendimiento y un encuentro humano. No repetir otro gran puente ni otra entrega de quipu.

#### Enlace exacto con el final del nivel 4

Wayra comienza en la misma explanada de las pertenencias abandonadas: chuspa, sandalia, tejido, roca de abrigo y sendero que gira hacia la montaña. Mantener su posición relativa, orientación, cámara, resistencia, provisiones y efecto de coca restante. El puente queda detrás, a la distancia que corresponde.

Compartir la zona de enlace mediante un prefab o subescena. No reconstruir una versión parecida con objetos desplazados. Las pertenencias ya examinadas permanecen allí y no vuelven a otorgar progreso ni recursos.

El nivel comienza con control del jugador. No repetir la animación de examen ni una presentación desde el inicio del puente. Una frase breve acompaña los primeros pasos: «El rastro sigue hacia arriba. Tal vez alguien lo haya visto».

No colocar comida junto al punto de aparición: el primer suministro está a unos 85 m. Si llega con resistencia baja, puede caminar hasta él; ninguna subida inicial exige correr o encadenar saltos.

#### Relato y límites de la información

Las pertenencias del nivel anterior son una pista, no una prueba de que su dueño haya muerto. Wayra observa huellas en tierra húmeda y fibras enganchadas en una roca, pero no identifica mágicamente al corredor ni lee un mensaje escrito en el quipu.

Al ascender encuentra un sendero parcialmente cubierto por piedras y una pequeña posta de abastecimiento sin encargado. Más arriba ve humo de un fogón de un tambo habitado y se aproxima. Allí un viajero herido le cuenta que oyó a hombres preguntar por los mensajeros y que algunas postas han sido atacadas.

El viajero no es una copia del encargado del nivel 3 ni del personaje que entregó el mensaje en el nivel 2. Usa ropa de viaje sencilla, sin la capa y los distintivos del protagonista; está sentado con una venda de tela en la pierna. Su lesión no se representa con una animación de muerte ni con sangre exagerada.

Este nivel no revela al responsable del desvío de mensajes, no confirma el destino del relevista y no adelanta el registro alterado del nivel 9. El nombre «La montaña sagrada» expresa el tono del lugar ficticio; no inventar el nombre de un santuario real ni presentar la trama como un episodio documentado.

#### Recorrido por tramos

**Tramo 1 — Las últimas pertenencias, 0–85 m; aproximadamente 0:00–0:50.** La explanada del nivel 4 enlaza con una subida suave. El sendero se vuelve de piedra y tierra, con bordes irregulares, roca expuesta y pequeños grupos de ichu. El jugador puede mirar atrás y reconocer la quebrada.

Un rastro discreto cruza el suelo húmedo cerca de los 45 m. «E · Observar el rastro» reproduce una mirada breve hacia el suelo y el comentario «Alguien pasó por aquí». Es opcional y no bloquea el recorrido. No usar flechas de colores flotando ni añadir un panel que tape el camino.

La primera cancha aparece hacia los 85 m, en un recipiente sobre un apoyo bajo junto al sendero. Debe verse al aproximarse y poder recogerse desde suelo firme. Registrar un control en una pequeña explanada antes del tramo expuesto.

**Tramo 2 — La ladera fría, 85–170 m; aproximadamente 0:50–1:50.** El sendero asciende en dos curvas amplias. Quedan vistas de la quebrada entre la niebla, con rocas grandes integradas al terreno. Algunos peldaños bajos permiten subir caminando; dos obstáculos pequeños enseñan la diferencia entre escalón y salto.

Hay una ración de agua a los 145 m. La zona de recogida está del lado interior de la ladera, sin obligar a acercarse al vacío. Las ráfagas se anuncian con sonido y movimiento de ichu antes de afectar suavemente al personaje. C permite bajar el cuerpo en los tramos expuestos; no colocar un arco para justificar agacharse.

**Tramo 3 — El paso desprendido, 170–255 m; aproximadamente 1:50–3:00.** Un desprendimiento antiguo ocupa parte del sendero. Las piedras forman tres apoyos bajos y estables, con aterrizajes visibles; no un muro de rocas ni un salto imposible. El jugador alterna caminar y saltar sobre ellos, manteniendo suelo libre antes y después.

Registrar un control antes del primer salto. A unos 200 m hay ch’arki en una zona segura previa al obstáculo. El personaje puede alcanzarlo caminando si llega sin resistencia.

Una pequeña caída de piedras añade tensión al salir: sonido de grava y polvo tenue avisan durante al menos 2,5 segundos. Caen unas pocas piedras pequeñas en una franja señalada por el propio terreno, fuera del refugio seguro. No bloquear permanentemente la única salida ni lanzar bloques sin aviso. El evento ocurre una sola vez por partida y se restablece de forma coherente al repetir el nivel. Priorizar una secuencia controlada con colisiones sencillas frente a decenas de rigidbodies.

**Tramo 4 — El abrigo de piedra, 255–330 m; aproximadamente 3:00–4:10.** El camino se ensancha junto a un pequeño abrigo abierto, sin otra entrega de mensajes. Hay coca alrededor de los 250 m, antes de entrar en la parte de viento, y cancha a los 310 m. Los recipientes descansan sobre piedras bajas, no flotan sobre el terreno.

Un registro opcional explica que los caminos y sus lugares de apoyo permitían organizar los recorridos. La redacción educativa definitiva debe contrastarse con las fuentes históricas del proyecto. El abrigo protege de las ráfagas y permite abrir la chuspa, pero no recupera resistencia por sí solo.

Al salir se ve el tambo alto entre nubes bajas. El tejado de ichu y una columna tenue de humo del fogón permiten reconocer el destino sin un marcador gigante.

**Tramo 5 — La llegada al tambo, 330–425 m; aproximadamente 4:10–5:20.** La pendiente se suaviza. El sendero conserva un lado interior ancho y un borde exterior legible. Hay agua a los 365 m y ch’arki a los 410 m, para sostener los últimos metros y preparar el siguiente tramo de campaña.

La visibilidad disminuye por momentos, pero siempre se ven unos 25–35 m de camino útil. No ocultar un salto o un precipicio tras una pared de niebla. No añadir árboles altos en pleno tramo rocoso ni cultivos sobre paredes inclinadas.

En una repisa firme, a unos 20 m del tambo, aparece «E · Anunciar llegada con el pututu». La acción es opcional y usa la caracola real de la cintura: sacar, llevar a la boca, tocar y guardar en sincronía con el audio. La música baja durante el sonido. Desde el interior se oye una respuesta humana: «¡Aquí! Hay un herido».

**Tramo 6 — El viajero herido, 425–450 m; aproximadamente 5:20–6:30.** Un patio pequeño con muro bajo, fogón y dos personajes termina el recorrido. La vivienda tiene paredes de piedra, cubierta de haces de ichu y cortina tejida; evitar techos con apariencia de tablones y puertas que giren sobre bisagras metálicas.

Registrar el último control al entrar al patio. El viajero está sentado junto a la pared y otra persona lo atiende. Ambos tienen un espacio libre de piedras y vegetación; sus pies y asiento coinciden con el suelo.

«E · Hablar con el viajero» inicia el encuentro. Wayra se aproxima hasta una marca discreta y se detiene sin atravesar al NPC. Una animación breve lo muestra inclinándose para escuchar, con manos relajadas y mirada dirigida al rostro. El quipu de la misión permanece en su poder.

#### Encuentro final: texto y animación

Subtítulos propuestos, en este orden:

1. **Wayra:** «Encontré una chuspa de corredor abajo, junto al camino. ¿Viste pasar a un chasqui?».
2. **Viajero:** «Vi a uno subir antes que yo. Después llegaron hombres preguntando por los mensajeros».
3. **Wayra:** «¿Lo alcanzaron?».
4. **Viajero:** «No lo sé. Me aparté del camino cuando los oí. Hay postas que han sido atacadas».
5. **Persona del tambo:** «El sendero del bosque sigue abierto. Ve con cuidado; al caer la tarde cuesta ver entre las rocas».
6. **Wayra:** «Buscaré noticias en la siguiente posta. El mensaje tiene que llegar».

Cada intervención acompaña un gesto corto: respirar, levantar la mirada, señalar el camino o asentir. No mantener a los tres personajes gesticulando al mismo tiempo ni repetir un movimiento de brazo en bucle. El viajero permanece sentado y no se levanta repentinamente pese a su lesión.

E avanza el texto cuando se haya mostrado completo. No necesitar una voz grabada para continuar. Si después se añaden voces, sincronizar la duración sin bloquear Esc. No añadir una animación de entrega de quipu: en este encuentro se obtiene información, no otro encargo idéntico.

Tras el último diálogo, Wayra se incorpora y observa la salida del patio durante 2–3 segundos. Aparece la manta final con el título «EL RASTRO CONTINÚA» y el texto: «Un viajero vio al corredor subir hacia el bosque. Las noticias de ataques a las postas hacen más urgente el viaje».

Botones ordenados con iconos legibles: **Repetir**, **Menú principal** y **Siguiente nivel**. Siguiente solo estará habilitado cuando exista `Nivel06_OjosPuma` y esté incluido en la campaña. No colocar un botón que parezca activo y no haga nada.

El camino sale del patio y continúa hacia un recodo con árboles de montaña. No terminarlo de golpe detrás del viajero. El nivel 6 comenzará en ese mismo patio o su salida inmediata, conservando personajes, arquitectura, orientación e inventario.

#### Resistencia y provisiones obligatorias en la ruta

Conservar las reglas desde el nivel 3: máximo 100, carrera 1,5/s, salto 3; caminar no gasta. Sin recuperación gratuita al esperar, usar el refugio o volver a un control. Con resistencia agotada Wayra aún puede caminar y realizar el salto básico; evitar un bloqueo que obligue a reiniciar.

- Cancha: hasta **+20** al completar 2,8 s de consumo.
- Agua: hasta **+30** tras beber durante 3 s.
- Ch’arki: hasta **+45** al completar 3,6 s.
- Coca: hasta **+10** y gasto al correr reducido un 20 % durante 20 s, tras el gesto de 2,2 s. No acumular activaciones.

Distribución prevista: cancha a los 85 m, agua a los 145 m, ch’arki a los 200 m, coca a los 250 m, cancha a los 310 m, agua a los 365 m y ch’arki a los 410 m. Ningún recurso está en el punto de aparición. Las siete raciones aportan hasta 200 de recuperación además de lo que ya lleve Wayra; el exceso sobre 100 se pierde, por lo que no conviene comer con la barra casi llena.

Esta distribución es una propuesta de balance, no una partida validada: medir desniveles, desvíos y número real de saltos. Desde cada suministro se debe poder llegar al siguiente caminando. La dificultad está en administrar la carrera y escoger cuándo comer, no en buscar una ración invisible fuera del camino.

E recoge y guarda; mantener E abre la chuspa incluso junto a un recipiente. Capacidad: cuatro canchas y dos de cada otro tipo. Mostrar el nombre del recurso y, si está lleno, explicar que puede consumir una ración. No descontar ni aplicar recuperación hasta completar el gesto; cancelar al moverse no consume el objeto.

Después de comer, actualizar barra, cantidad y guardado en el mismo evento, mostrando la recuperación efectiva. Mantener el codo por fuera del torso y la mano recorriendo bolso → exterior del cuerpo → boca → bolso. Durante el gesto no aparece el puntero; al acabar se conserva el modo de cámara. Esc pausa y libera el cursor para los botones.

#### Frío, viento y visibilidad

En esta primera versión, el frío se representa mediante ambiente, respiración discreta, sonido y gestos. **No añadir una segunda barra de temperatura ni daño constante por frío**: todavía no existe un sistema de abrigo que permita contrarrestarlo de forma clara.

Usar el viento de los niveles anteriores con fuerzas moderadas y predecibles. La capa cae cuando Wayra está quieto y responde al movimiento; no queda extendida como una tabla ni atraviesa el torso. El pelo tiene movimiento limitado. Al pasar detrás de una roca grande disminuye la exposición.

La niebla deja ver el apoyo siguiente. Evitar nieve intensa, partículas sobre toda la pantalla o temblores de cámara permanentes. Agacharse reduce la exposición sin inmovilizar al jugador.

#### Caídas, controles y reintentos

Controles propuestos en los metros 80, 170, 260 y 425. Cada control está en una superficie ancha, antes de un peligro o al terminarlo; nunca sobre una roca pequeña ni dentro de un objeto.

Caer al vacío o sufrir una caída vertical mortal muestra el panel de muerte y permite volver al último apoyo seguro. Mantener el criterio de unos seis metros de caída real a suelo firme del nivel 4; los peldaños y saltos previstos no deben activarlo.

Al reintentar, no cargar el inicio de la campaña ni repetir el examen de pertenencias. Conservar resistencia actual, raciones consumidas y recursos recogidos; no generar energía gratis ni duplicar comida. Restablecer los obstáculos temporales y la cámara de forma segura. Si faltan provisiones, puede regresar caminando a una ración pendiente.

Un impacto de piedra pequeño puede provocar un gesto de protección y detener brevemente la carrera, sin lanzar a Wayra al vacío mediante una fuerza exagerada. No introducir una barra de salud independiente sin diseñar antes su recuperación y comunicación.

#### Escenario, cámara e interfaz

Combinar roca oscura, tierra húmeda, ichu en grupos irregulares y vegetación baja. Asentar cada roca según su volumen real, con una parte enterrada; no formar filas idénticas alrededor del sendero. No añadir otro río suspendido para decorar el fondo. Si se ve agua a distancia, debe pertenecer a un cauce integrado en el relieve.

El sendero mide aproximadamente 2,5–3,5 m de ancho en zonas normales y se estrecha solo donde los apoyos se leen con claridad. Colocar barreras invisibles únicamente en límites exteriores coherentes, fuera de superficies que parezcan accesibles; las caídas visibles conservan su peligro.

La cámara sigue a Wayra, evita paredes y mantiene visibles los aterrizajes en subida. No girarla bruscamente en las curvas ni hacer que la niebla la coloque dentro de una roca. El minimapa representa el recorrido completo y conserva la correspondencia entre movimiento real y marcador; no invertir izquierda y derecha.

Carteles junto al camino, sin árboles delante y con texto ajustado al tablero. Mantener el aspecto de madera tallada y las fuentes tradicionales legibles del proyecto. Los subtítulos usan un panel discreto separado de las ayudas de interacción. Mostrar objetivo, resistencia, chuspa y minimapa sin cubrir el centro de los saltos.

#### Audio y animaciones necesarias

Pasos diferenciados para tierra, piedra y vegetación baja; sonido de aterrizaje proporcional a la caída, roce de tela suave, viento por exposición y grava para el desprendimiento. Sin golpes de piedra en todos los pasos ni sonidos de salto exagerados.

La música acompaña el ascenso con volumen bajo. Durante el pututu se atenúa y vuelve suavemente; en el diálogo final baja para permitir leer o escuchar, y con la manta queda aproximadamente a la mitad del nivel de fondo que tenía al jugar.

Reutilizar correr, caminar, salto, agacharse, consumo y pututu. Añadir mirada al rastro, reacción breve a grava, gesto de protección, conversación con personaje sentado y cierre mirando hacia el bosque. No anunciar como terminadas voces o animaciones que todavía no se hayan creado.

#### Organización prevista en Unity

Guardar la escena de campaña en `Assets/Scenes/Campana/`. Separar sus recursos en `Assets/Niveles/MontanaSagrada/`, con terreno, mallas, materiales y prefabs propios. Reutilizar los recursos compartidos del personaje, interfaz, alimentos, casas y sonido sin duplicarlos para cada nivel.

Agrupar el contenido de la escena en: enlace con nivel 4, terreno y sendero, vegetación y rocas, obstáculos, provisiones, controles, tambo final, personajes, audio y cámaras. Los elementos visibles, los colliders y los puntos de interacción deben conservar referencias explícitas.

Un controlador `NivelCincoChaski` gestionará avance, recursos, encuentro y cierre. El inventario y sus efectos deberían pasar a un componente común para evitar que un nivel recupere resistencia de otra forma. Separar el evento de desprendimiento del guardado de campaña.

El enlace 4 → 5 debe guardar la finalización antes de cambiar de escena. Repetir nivel restaura su estado inicial; reintentar tras morir restaura solo la posición segura. Nueva partida limpia los estados del nivel 5. Continuar reconoce el nivel más avanzado realmente disponible.

#### Rendimiento y comprobaciones de aceptación

Agrupar ichu y rocas lejanas, reutilizar materiales, limitar sombras pequeñas y aplicar niveles de detalle donde sea útil. Pocas partículas locales y un número limitado de piedras móviles. No generar fibras individuales con colliders ni añadir simulaciones costosas a cada adorno.

1. El inicio coincide con el final del nivel 4 y conserva cámara, posición relativa, raciones y resistencia.
2. No se repite el examen de las pertenencias ni otra entrega de quipu.
3. Las siete provisiones se ven y alcanzan desde el sendero; no hay comida junto al inicio.
4. Cada alimento recupera lo indicado una sola vez al terminar y actualiza barra, inventario y guardado.
5. Esperar, refugiarse y volver a un control no generan resistencia.
6. El recorrido es transitable con resistencia baja; ninguna sección exige una carrera imposible de recuperar.
7. Rocas y apoyos no flotan; los pies coinciden con las superficies al caminar y aterrizar.
8. El desprendimiento avisa, deja una zona segura y no bloquea la única salida.
9. Las caídas previstas regresan al control anterior sin reproducir la introducción.
10. Consumo y pututu no atraviesan cuerpo o ropa; el cursor solo aparece cuando corresponde a una interfaz.
11. Esc pausa también diálogos, partículas de evento y animaciones; los botones admiten clic.
12. El encuentro final tiene encuadre, gestos y subtítulos legibles; el viajero conserva su postura de herido.
13. La manta final muestra opciones coherentes y enlaza con la escena de trabajo del nivel 6 después de guardar.
14. El sendero continúa visualmente hacia el bosque y permite enlazar el siguiente mapa.
15. Medir duración, rendimiento y consola en la computadora del proyecto antes de declarar terminada la implementación.

### NIVEL 6 — Los ojos del puma

**Escena de trabajo:** `Assets/Scenes/Campana/Nivel06_OjosPuma.unity`. **Modalidad:** tercera persona 3D. **Duración objetivo:** 7–9 minutos en primera partida. **Objetivo:** atravesar el bosque, evitar o ahuyentar al puma y llegar al círculo de entrega ante el guardián del campamento. El nivel ya tiene una primera implementación; esta sección fija el diseño completo y distingue lo que aún debe probarse o ampliarse.

#### Inicio unido al nivel 5

Wayra arranca en la salida del tambo donde habló con el viajero herido. La arquitectura, el viajero, la orientación del sendero, el relieve y la luz no pueden saltar de sitio al cambiar de escena. Mantener posición relativa, resistencia, inventario y efecto restante de coca. Una frase del viajero continúa al caminar: «El bosque se cierra al caer la tarde. Si oyes al puma, no corras hacia él». No repetir la conversación anterior ni dar otra ración en el punto de aparición.

La cámara parte detrás de Wayra y muestra el camino que se interna entre árboles. A los pocos pasos aparece una señal de piedra baja hacia el campamento. El minimapa debe tener el recorrido completo y dos marcas discretas: Wayra y la llegada. La dirección del marcador coincide con la del personaje, y el norte se identifica sin invertir izquierda y derecha.

#### Recorrido por tramos

**Tramo 1 — Borde del bosque, 0–50 m; 0:00–1:00.** El sendero sale de la montaña entre ichu y árboles dispersos. Dos rocas pequeñas obligan a ajustar el paso, pero no a gastar salto. Se ve una senda lateral corta con una cancha. El jugador aprende que no todas las ramas son colliders: copas y hojas dejan pasar, troncos y piedras tienen volumen sólido. Un control seguro está en la entrada de la sombra del bosque.

**Tramo 2 — Huellas y silencio, 50–105 m; 1:00–2:20.** Aparecen huellas de animal en tierra húmeda y un grupo de aves levanta vuelo antes de que se vea al puma. Un registro opcional permite observar las huellas con E; Wayra comenta «Pasó hace poco». El viento baja, se escucha una rama y la música deja espacio al ambiente. Hay agua a la vista junto a una roca estable. Un cartel tallado advierte de un paso estrecho sin tapar el camino ni proyectar letras a través de árboles.

**Tramo 3 — Primera visión, 105–165 m; 2:20–3:40.** En un claro se distingue al puma a distancia. La cámara señala su posición una sola vez, sin arrebatar el control. El animal patrulla una zona delimitada, se detiene a escuchar y olfatea. Tres coberturas reales —matorral, roca grande y curva del terreno— permiten observar su patrón. Wayra puede agacharse, esperar y cruzar por el borde interior. Si el jugador corre cerca, el puma muestra primero alerta visual y rugido, después persecución. No debe pasar de reposo a ataque instantáneo.

**Tramo 4 — Encuentro o evasión, 165–220 m; 3:40–5:20.** Ruta principal ancha para rodear al puma y ruta corta más expuesta que permite usar la huaraca. F inicia un gesto completo: mano a la cintura, toma de la huaraca, giro con cuerda y lanzamiento de una piedra visible. La roca solo ahuyenta al puma cuando Wayra está a distancia útil, lo tiene delante y no hay una roca entre ambos. Un fallo reproduce caída de la piedra contra suelo o piedra, sin fingir impacto. El puma retrocede, huye por el bosque y deja libre el paso; no queda muerto. También se puede superar el encuentro sin lanzarle nada. Ambas soluciones cuentan como progreso y guardan el estado.

**Tramo 5 — Carrera hasta el abrigo, 220–285 m; 5:20–6:30.** El camino se estrecha ligeramente entre rocas y raíces bajas. Si el puma siguió a Wayra, el último abrigo permite romper su línea de visión; al salir del territorio del animal cesa la persecución. No colocar otra amenaza idéntica. Una ración de ch’arki y una de coca se ven desde el sendero. Un control se activa al dejar atrás el claro. El campamento se descubre con un pequeño techo de ichu y humo tenue, no con una estructura flotante o un marcador gigantesco.

**Tramo 6 — Campamento, 285–320 m; 6:30–8:30.** El camino llega a un tambo pequeño con paredes de piedra, entrada abierta y techo a dos aguas cubierto de ichu con flecos. El edificio se asienta en suelo firme; los pies del guardián apoyan en el suelo delante de la entrada. Un círculo dorado completo yace sobre el sendero, despejado de plataforma, hierba alta y piedras. Wayra se detiene dentro del círculo, frente al guardián, antes de iniciar el diálogo. No basta pasar a toda velocidad por la marca.

#### Puma: comportamiento, peligro y fracaso

Estados previstos: patrulla → sospecha → alerta → persecución → salto o retirada. Cada transición tiene una señal perceptible. El puma mantiene patas sobre el terreno, evita rocas, no atraviesa árboles y no llega al campamento. El salto de ataque solo se permite a distancia y con línea libre; un fallo se recupera sin teletransportes visibles. No convertir la huaraca en un arma automática de proyectiles infinitos: hay un breve tiempo de preparación y otro de recuperación, con piedras del suelo disponibles sin microgestión de munición en este nivel.

Si alcanza a Wayra, la cámara muestra una caída breve sin gore y abre la manta de reintento. Volver al último control seguro, restablecer velocidad, cámara y postura; conservar resistencia e inventario guardados sin duplicar provisiones. El encuentro se reinicia con el puma a distancia inicial, nunca encima del jugador. Si Wayra lo evitó, no reaparece al llegar al final.

#### Resistencia, recursos y controles

Conservar la misma barra, consumo y chuspa de los niveles 3–5: caminar no gasta; correr y saltar sí. Cancha +20, ch’arki +45, agua +30; coca +10 y reduce temporalmente el gasto al correr. Repartir seis provisiones visibles desde el camino: cancha cerca del primer desvío, agua antes del claro, coca después del primer control, ch’arki tras el encuentro, agua en un abrigo y una cancha antes del campamento. Ningún recurso está dentro de un árbol, sobre una roca inalcanzable o bajo el suelo. E recoge; mantener E abre la chuspa. Consumir usa bolso → mano → boca → bolso sin atravesar pecho ni mostrar cursor en juego.

Tres controles: entrada del bosque, antes del territorio del puma y claro seguro posterior. Cada uno se activa sobre suelo ancho. No recuperar resistencia gratuitamente al entrar al control, esperar o esconderse. Si Wayra llega con la barra vacía puede caminar y completar la ruta de evasión. Guardar por separado encuentro resuelto, provisiones recogidas y escena terminada.

#### Encuentro final y enlace con el nivel 7

Subtítulos propuestos para el guardián, con gestos de cabeza y mano, sin balanceo repetitivo de brazos:

1. **Guardián:** «Escuché al puma. Pensé que el paso seguiría cerrado».
2. **Wayra:** «Busco al corredor que desapareció en la montaña. Llevo un aviso que debe seguir».
3. **Guardián:** «Vi hombres preguntar por los mensajeros. Pasaron hacia el camino de la niebla».
4. **Wayra:** «¿Hay otra posta después del bosque?».
5. **Guardián:** «Sí. Sigue los mojones de piedra; si no responde al pututu, ten cuidado».

Wayra mira el sendero de salida. La manta bordada «HUELLAS EN EL BOSQUE» resume la pista y ofrece Repetir, Menú y Siguiente con iconos y clic funcional. El botón Siguiente se habilita cuando exista el nivel 7. La escena siguiente comienza en el mismo círculo y con el guardián en la misma posición; al cargar no repetir la conversación. Mantener inventario, resistencia y orientación. El camino continúa más allá del edificio y deja ver la primera niebla.

#### Arte, sonido, cámara y rendimiento

Bosque de densidad variable, troncos sólidos, hojas que proyectan sombras moderadas, sotobosque y piedras parcialmente enterradas. El camino debe ser legible incluso con árboles cercanos; colocar letreros al borde, fuera de copas. Las ramas se mueven con ráfagas suaves y no generan colliders individuales. La capa y el cabello responden al movimiento sin atravesar el cuerpo ni quedar rígidos en reposo.

Audio por capas: aves y viento al inicio, ramas y rugido espacial cerca del puma, pasos en tierra/piedra, golpe de piedra de la huaraca y pututu lejano en la salida. Durante la amenaza la música se reduce para oír la dirección del puma; en el diálogo y la manta queda baja. Cámara de seguimiento estable, anticolisión con troncos y rocas, sin temblor del escenario ni giros bruscos. Agrupar vegetación lejana y limitar sombras de hojas pequeñas para sostener rendimiento.

#### Comprobaciones antes de aprobar el nivel

1. El inicio coincide con el final del 5 y conserva inventario, resistencia, orientación y camino.
2. El puma tiene aviso antes del ataque, no atraviesa geometría y admite evasión o huaraca.
3. Lanzamiento con mano, cuerda y piedra visibles; un fallo y un acierto producen resultados distintos.
4. Los seis alimentos son alcanzables y se guardan sin duplicarse al morir.
5. Controles y reaparición colocan a Wayra en suelo firme y lejos del puma.
6. Rocas, troncos y tambo tienen colisiones; copas y hojas no atrapan al jugador.
7. El techo parece ichu, el guardián apoya los pies y el círculo está entero en el camino.
8. El minimapa muestra posición y destino correctos, sin inversión de dirección.
9. Diálogo, manta, pausa y ratón funcionan con clic; no hay texto detrás de rocas.
10. El enlace 6 → 7 conserva la escena compartida y no repite acciones.
11. Probar varios minutos de juego real, FPS, consola y una partida desde el final del 5 antes de llamarlo terminado.

#### Organización de escena y eventos pendientes

Separar en la jerarquía «Enlace con montaña», «Terreno y sendero», «Bosque», «Rocas y colliders», «Puma», «Provisiones», «Controles» y «Campamento final». El puma debe tener una única zona de patrulla y una única referencia al jugador. Evitar que un control antiguo del nivel 5 vuelva a activarse al cargar la escena copiada. Los materiales de roca, ichu, madera y piedra se comparten donde corresponde; las mallas de hojas lejanas pueden agruparse para evitar miles de objetos individuales.

Orden de eventos para implementar y depurar: 1) enlazar el final del 5; 2) mover y orientar al jugador; 3) activar pistas ambientales; 4) iniciar patrulla del puma; 5) registrar evasión o ahuyentamiento; 6) desbloquear campamento; 7) exigir quietud en círculo; 8) mostrar diálogo; 9) guardar finalización y abrir manta. Cada evento debe comprobar su propio estado para no repetirse al morir, pausar o volver de otro nivel. Si el puma se desactiva después de la huida, también se apagan sus sonidos y marcas de alerta.

En el encuentro, la cámara de Wayra puede limitar momentáneamente el giro vertical para no perder al animal al apuntar, pero el ratón conserva control horizontal. Una indicación breve enseña F solo después de que Wayra vea la huaraca en la cintura; no llenar toda la pantalla de tutoriales desde el inicio. El disparo no puede salir mientras se consume comida o suena el pututu. Al cancelar cualquiera de esas animaciones, manos y objetos regresan a su posición real.

El guardián tiene rutina de espera simple: mira el sendero, camina un par de pasos cerca de la entrada y se detiene al acercarse Wayra. No debe quedarse inmóvil dentro de una roca ni caminar fuera del campamento. El círculo está en la parte del camino más próxima a él, pero sin superponerse a cimientos. La finalización requiere que Wayra esté en tierra firme, dentro del anillo, haya superado al puma y permanezca quieto un instante; luego empieza un plano de conversación. La salida hacia el nivel 7 sigue visible detrás del guardián.

### NIVEL 7 — La senda de la neblina

**Lugar y duración:** salida exacta del campamento del nivel 6, bosque nuboso y ladera húmeda; 7–9 minutos la primera vez. **Objetivo:** llevar el aviso a una posta en el borde del bosque y averiguar por qué dejaron de contestar los pututus. La niebla es una amenaza de orientación, no una pantalla opaca aleatoria.

#### Continuidad y recorrido

Wayra aparece en el mismo círculo del final del nivel 6. El guardián conserva su posición frente al tambo y termina su conversación: «Sigue las marcas de piedra. Si el viento trae niebla, escucha el agua». No se repite el puma ni se reinician resistencia, comida o quipu. El camino visible detrás del campamento continúa sin un corte geométrico; el bosque, la pendiente y la luz coinciden a ambos lados de la transición.

1. **0:00–1:30, últimas luces.** Caminar y mirar una bifurcación: el sendero real conserva mojones bajos de piedra, huellas y un pequeño cauce. El ramal falso termina en una zona segura con un registro opcional, no en una muerte injusta. Un árbol caído exige agacharse o rodearlo por un paso estrecho; no repetir un arco artificial.
2. **1:30–3:30, niebla en oleadas.** Tres bancos móviles disminuyen la vista gradualmente. El jugador elige entre avanzar despacio siguiendo mojones, subir una roca para orientarse cuando aclara o esperar en un abrigo. Un sonido de agua y la dirección del viento ayudan; el minimapa muestra el terreno conocido y la posición, sin dibujar automáticamente el camino correcto dentro de la niebla. Cruzar un lodazal reduce la velocidad brevemente y deja pisadas visibles.
3. **3:30–5:30, amenaza humana.** Dos hombres armados patrullan una senda secundaria en busca de mensajeros. Wayra observa sus trayectorias desde cobertura, puede cruzar cuando miran a otro lado o lanzar una piedra con la huaraca contra una pared para distraerlos. La piedra no los elimina. Si lo ven, hay una persecución corta hasta una zona de maleza: esconderse o alcanzar un control seguro rompe la búsqueda. Un aviso visual y sonoro precede a la detección.
4. **5:30–7:00, la posta muda.** Un poste de señal caído y rastros de un fogón apagado llevan a la posta. Encontrar la cuerda cortada del pututu y un recipiente de agua confirma una interrupción reciente. Wayra debe enderezar el poste con una interacción breve, tocar su pututu y esperar respuesta. Llega una señal débil desde el paso de roca del nivel 8.

**Recursos y controles.** Dos canchas, agua y coca repartidas después de las primeras amenazas; nada junto al inicio. Controles tras la bifurcación, antes de las patrullas y en la posta. Caminar siempre permite continuar con resistencia mínima. La niebla no causa daño; las caídas laterales regresan al último control. Al reintentar, los patrulleros vuelven a su recorrido inicial y los objetos consumidos siguen consumidos.

**Presentación.** Hojas y ramas responden a ráfagas; gotas discretas se acumulan en roca y tela. La cámara se acerca levemente al entrar en niebla pero no tiembla ni atraviesa árboles. Sonido de agua, viento filtrado y pututus lejanos sustituye parte de la música. Subtítulos con fondo suficiente para leerse. La señal de respuesta hace que Wayra mire la cresta y el camino siga físicamente hacia allí.

**Cierre y enlace.** La manta final dice «UNA RESPUESTA ENTRE LA NIEBLA». Al pulsar Siguiente se entra al nivel 8 en la misma posta, con Wayra mirando la salida rocosa y el sonido del pututu aún apagándose. Verificar orientación, refugio y patrullas en partida real; ningún enemigo debe aparecer dentro de una roca o detrás del jugador al cargar.

#### Escena, señales y enemigos

El bosque se vuelve más húmedo que el del nivel 6: musgo en piedras, helechos bajos, raíces, troncos de distintos tamaños y siluetas que desaparecen con la niebla. La niebla se mueve por zonas y deja siempre visible el siguiente mojón a distancia de caminar; no se limita a aumentar una densidad global hasta ocultarlo todo. Un pájaro que calla y dos pasos sobre grava anuncian a los patrulleros antes de mostrarlos. La iluminación pasa de tarde clara a luz difusa, sin cambiar de hora bruscamente en medio del mismo sendero.

Cada patrullero tiene una ruta corta con posiciones de espera, campo de visión visible mediante postura y voz, y tiempo para investigar un sonido. No saben siempre dónde está Wayra. Si lo pierden, revisan el último lugar visto y regresan gradualmente a patrulla. Un arbusto solo sirve de cobertura cuando oculta de verdad el cuerpo; no permitir esconderse en un tronco delgado mientras el enemigo mira de frente. El ruido de correr sobre piedra alerta más que caminar o agacharse. Los enemigos no persiguen fuera de su sector hasta el campamento del nivel 6.

La huaraca puede arrojar una piedra a una superficie para crear sonido; el jugador ve la trayectoria y oye el golpe desde el lugar correcto. Si la lanza contra un patrullero, este se cubre y busca origen; no cae como si la piedra fuera un proyectil mortal. En la primera zona de sigilo aparece un texto breve en manta pequeña: «Camina detrás de las rocas. La niebla oculta la vista, no el sonido». Desaparece tras la práctica y no reaparece cada vez.

#### Interacciones y narrativa en pantalla

La bifurcación ofrece una decisión sencilla: seguir los mojones o investigar el ramal sin marcas. En este último hay una chuspa vacía de otro mensajero y un comentario de Wayra, no una pista esencial escondida. La posta muda tiene tres elementos legibles: fogón frío, poste de señal caído y soporte vacío del pututu. Al enderezar el poste se reproduce una animación con ambas manos y apoyo de piernas; la cuerda se tensa, no atraviesa los dedos. Wayra extrae su pututu de la cintura, toca y vuelve a guardarlo al terminar el sonido. La respuesta lejana identifica la dirección del siguiente nivel mediante audio y encuadre, sin una flecha azul gigante.

La frase final de Wayra puede ser: «Alguien sigue en el paso. Debo llegar antes de que oscurezca». El texto de la manta comunica que respondió una posta, pero no confirma que sea segura. El jugador mantiene el quipu y el recado; no hay otra entrega obligatoria.

#### UI, rendimiento y pruebas específicas

El minimapa conserva la ruta dibujada y la posición de Wayra, pero la niebla oculta solo los ramales aún no vistos. El aviso de sospecha enemiga se muestra cerca de la silueta, no encima de los subtítulos. Esc pausa movimiento de enemigos, niebla, audio relevante e interacción; al volver no reanudar con un patrullero instantáneamente encima. Priorizar niebla por sectores, vegetación con instancias y sombras principales; las hojas lejanas no necesitan collider ni sombra individual.

Comprobar en la escena: 1) la salida coincide con el final del 6; 2) los mojones siguen siendo visibles con niebla máxima; 3) las dos rutas se pueden recorrer; 4) los guardias reaccionan a vista y sonido con tiempos comprensibles; 5) se puede completar sin herir a nadie; 6) el poste permanece reparado tras reintentar; 7) la señal y su respuesta no se solapan con música fuerte; 8) no hay agua, raíces, rocas ni personajes flotando; 9) la manta y el enlace al 8 guardan inventario y progreso.

#### Guion jugable y rutas de orientación

La primera bifurcación se presenta desde un alto natural: a la derecha se distinguen tres mojones, a la izquierda una marca de tela antigua que termina cerca de un tronco caído. Wayra puede inspeccionar la tela y comentar que no corresponde al turno actual. Si va por el ramal equivocado, llega a un pequeño mirador que muestra de nuevo el sendero correcto; no se fuerza un retorno largo a ciegas. Las señales importantes deben poder reconocerse sin leer un texto diminuto. El jugador aprende a usar terreno, luz y sonido para orientarse antes de que llegue el banco de niebla más espeso.

En la segunda zona, el sonido del agua se escucha ligeramente a un lado. Seguirlo conduce a un arroyo estrecho junto al camino. La orilla tiene suelo húmedo y piedra; el agua corre dentro del cauce, desaparece en una curva y nunca queda suspendida. Al cruzar, un mojón del otro lado confirma la ruta. Quien prefiera no seguir el sonido puede esperar a que la niebla se retire y ver el mismo mojón desde la roca alta. Ambos métodos llevan al mismo control.

La patrulla ocupa una explanada con dos rocas grandes y arbustos de cobertura. Se ve a un hombre caminar, detenerse y llamar al segundo antes de que Wayra llegue a su campo de visión. La distracción con huaraca tiene efecto limitado a esa zona; si una piedra golpea lejos, solo el guardia cercano investiga. Al detectar a Wayra, aparece una señal de alerta sobre el guardia durante un segundo y una frase audible. La persecución termina si alcanza el matorral seguro o el siguiente control; no continúan siguiéndolo hasta el nivel 8.

#### Ritmo, guardado y entrega

El nivel alterna calma, duda, tensión y una última pausa al reparar la señal. No poner las dos raciones principales junto al enemigo: una está antes de la zona de sigilo y otra después. El punto de control previo a los patrulleros permite ensayar otra ruta sin repetir toda la niebla. Al reaparecer, la niebla vuelve a una fase legible y los guardias parten de posiciones iniciales. Si el poste ya se levantó, permanece vertical y el pututu no necesita tocarse de nuevo. Si la señal aún no se tocó, el mensaje «La cuerda está lista» lo recuerda.

La reparación final usa un espacio de trabajo despejado. Wayra deja la chuspa a un lado, apoya el poste con hombro y manos, fija la cuerda y recoge la bolsa. Un plano corto enseña la tensión sin bloquear el control durante demasiado tiempo. El guardado de misión ocurre al terminar la cuerda; la manta aparece solo tras la respuesta al pututu. Si el sonido no se oye por configuración de volumen, el subtítulo «Una posta responde desde el paso de roca» comunica igualmente el resultado.

El mapa de este nivel puede tomar la misma forma alargada del sendero del 6, pero debe dibujar su propia bifurcación y niebla. Su terreno no reutiliza literalmente el mismo bosque colocado con otra textura. Los letreros se revisan desde la cámara normal del jugador; cualquier texto tallado debe caber dentro de la tabla y quedar oculto por objetos sólidos. La meta visual al fondo es una cresta rocosa, que anticipa el nivel siguiente.

**Organización prevista en Unity:** escena `Assets/Scenes/Campana/Nivel07_SendaNeblina.unity` y recursos propios en `Assets/Niveles/SendaNeblina/`. Agrupar enlace compartido con el 6, senderos y bifurcación, niebla por sectores, patrullas, poste, provisiones, controles, audio e interfaz. Guardar estados de poste reparado, señal tocada y patrullas superadas en claves distintas. No añadir un nuevo controlador de movimiento si el existente puede conservar cámara, salto y agacharse.

### NIVEL 8 — El filo de los riscos

**Lugar y duración:** salida de la posta muda, riscos de la vertiente andina y tambo dañado en una terraza; 8–10 minutos. **Objetivo:** atravesar el paso, auxiliar a los supervivientes y recuperar el registro de entregas que señala un desvío hacia la puna.

#### Continuidad y pruebas de habilidad

La posta, el poste levantado y el primer tramo de niebla se comparten con el final del nivel 7. No hay teletransporte visible. La cámara abre el plano al llegar al primer mirador para enseñar la cornisa, dos refugios y el tambo al otro lado. El peligro está en el borde real, no en barreras transparentes dentro del camino.

1. **Cornisa exterior.** Un sendero de piedra de ancho variable alterna tramos tranquilos y tres apoyos que requieren salto medido. Antes de cada salto se ve el lugar de aterrizaje. Una ruta interior más lenta permite rodear el segundo apoyo y recoger agua; la ruta exterior ofrece un registro opcional. No exigir precisión de un píxel ni carrera obligatoria.
2. **Desprendimiento anunciado.** Un golpe seco, grava que rueda y polvo local avisan de un desprendimiento durante al menos tres segundos. El jugador decide retroceder al abrigo, agacharse detrás de un muro bajo o correr hasta la curva. Las rocas caen una vez, con colisión y trayectoria controlada. El paso queda transitable después del evento. Una caída devuelve al control previo, sin repetir toda la montaña.
3. **Puerta de piedra del paso.** Un bloque desplazado impide el camino habitual. Wayra usa una palanca de madera encontrada cerca para mover un bloque pequeño mediante interacción de varias fases: apoyar, empujar con el cuerpo y soltar. No levantar un peso absurdo ni usar maquinaria moderna. La alternativa es un paso estrecho que exige agacharse y deja la chuspa a salvo.
4. **Tambo dañado.** El edificio tiene muros parciales de piedra y techo de ichu roto, asentado en terreno plano. Hay dos supervivientes: uno pide agua y el otro señala un registro de relevos bajo unas piedras. Entregar agua es una decisión de recursos con solución alternativa: una vasija cercana puede llenarse en una acequia segura. El registro revela que mensajes destinados al oeste fueron desviados hacia un tambo alto. Wayra conserva el quipu auténtico.

**Amenaza y recursos.** Dos vigías buscan el registro al otro lado de la terraza. Se puede evitar su línea de visión, distraerlos o escapar por un sendero secundario. No convertirlos en enemigos a matar. Colocar cancha antes de la cornisa, agua antes del tambo, ch’arki tras el desprendimiento y coca en el refugio. Controles en el mirador, antes del derrumbe y junto a los supervivientes. Cada interacción de palanca y rescate guarda su estado; al reintentar no reaparecen provisiones gastadas.

**Final.** Un superviviente explica: «El registro iba hacia el tambo de arriba. Alguien cambió las señales». Wayra mira un camino que asciende a una meseta abierta. La manta «EL REGISTRO DESVIADO» da paso al nivel 9 desde esa misma terraza, con la puerta de piedra ya abierta y los personajes en la misma posición.

#### Diseño del riesgo y rutas

El risco principal se ve desde el mirador: el jugador entiende por dónde avanzará y dónde están los refugios. Usar bordes de roca irregulares y una pared interior continua para orientar. La ruta principal tiene tres saltos de dificultad creciente: bajo, medio y un último salto con apoyo ancho. El mayor no debe superar el alcance ya establecido para Wayra. La ruta lenta interior evita uno de los saltos y permite observar un nicho de abastecimiento. Si el jugador cae, reaparece antes de la secuencia y puede elegir otra ruta. No colocar piedras flotantes que parezcan plataformas si no lo son.

El desprendimiento separa visualmente piedra firme, piedra suelta y refugio mediante forma y sonido. Al activarse, la cámara muestra por un instante el origen del ruido sin quitar el control. La física real se limita a unos pocos fragmentos; el resto puede ser animación de malla y polvo local. Las piezas que quedan en el sendero se convierten en obstáculos con collider coherente. La palanca posterior requiere tener ambas manos libres: Wayra se inclina, inserta la madera bajo una roca pequeña, empuja dos veces y la suelta. Una barra de progreso no reemplaza los gestos; se cancela con seguridad si se interrumpe.

En el tambo, las zonas quemadas se representan con hollín antiguo, ichu roto y vigas caídas, sin incendio activo que contradiga la presencia de supervivientes. El registro está bajo piedras ligeras al lado del patio, jamás dentro de una pared. El primer superviviente no se levanta si estaba herido. El segundo usa ropa distinta al protagonista. Una pequeña zona de conversación evita que Wayra quede encima de ellos. El jugador puede entregar agua, preguntar por los hechos y recoger el registro en cualquier orden razonable.

#### Diálogo, recompensas y equilibrio

Propuesta de diálogo: **Superviviente:** «Oímos el pututu, pero nadie llegó por el camino». **Wayra:** «Respondí desde el bosque. ¿Quién cambió la señal?». **Superviviente:** «No vi rostros. El registro de entregas está bajo esa piedra; iban hacia el tambo alto». La información identifica una ruta, no declara culpable a una facción. Ayudar con agua desbloquea una explicación adicional sobre cuándo se dañó el puesto, pero el registro principal siempre se puede encontrar.

Los vigías aparecen al fondo después de la inspección, con llegada anticipada por voces. Si Wayra sigue explorando puede ocultarse tras muros; si sale de inmediato puede evitar el contacto. La huaraca sirve para distraer y escapar. La comida disponible permite reponer parte de la resistencia usada en saltos, pero el recorrido es posible caminando y con salto básico. Registrar el estado de la palanca, las provisiones, el agua entregada y el registro recogido por separado.

#### Cámara, sonido y pruebas específicas

La cámara muestra el apoyo siguiente antes del salto y se acerca solo en el corredor estrecho. No situar la cámara al otro lado de la pared ni dejar que la cornisa corte el cuerpo de Wayra. Viento más fuerte que en el bosque, pasos de piedra seca, grava del desprendimiento y ambiente más silencioso dentro del tambo. El minimapa dibuja los dos caminos y la posición en el risco, sin mostrar rutas que no conectan. Evitar sombras de miles de piedras pequeñas y colisiones de cada fibra de ichu.

Comprobar: 1) enlace físico con la posta del 7; 2) rutas principal e interior completables con resistencia baja; 3) aviso y refugio antes del derrumbe; 4) fragmentos asentados y paso final abierto; 5) palanca y manos sin atravesar roca; 6) supervivientes y tambo apoyados en el suelo; 7) agua entregada y registro persistentes; 8) vigías con salida evitable; 9) controles fuera de precipicios; 10) entrada al 9 en la misma terraza.

#### Plan del recorrido y actuación

En el mirador inicial, una vista lateral muestra el camino estrecho, la ruta interior y el tambo dañado en una terraza elevada. El jugador puede explorar unos pasos antes del primer riesgo. Una cuerda vieja sobre un mojón marca el camino usado por los chasquis; no cuelga como un puente improvisado sobre un vacío que nadie puede cruzar. La senda interior está protegida por roca y vegetación baja. En la principal, el apoyo de cada salto tiene un borde claro, superficie plana y espacio para frenar. Los saltos se ensayan de menor a mayor longitud y el tercero no exige una carrera perfecta.

El desprendimiento empieza cuando Wayra se acerca a la zona central desde cualquiera de las rutas. Las piedras caen en una franja que se ve desde los refugios; las rocas grandes del fondo no saltan de sitio ni atraviesan el sendero. El estado «antes», «durante» y «después» queda guardado de modo que un reintento no duplique fragmentos. Si Wayra vuelve por el camino anterior, los obstáculos que quedaron mantienen collider. La huaraca no puede detener el derrumbe; se usa después para distraer a un vigía, manteniendo funciones coherentes.

La palanca constituye una pausa de habilidad física, no un minijuego de pulsar E muchas veces. Una marca en la roca indica dónde insertarla; Wayra levanta el bloque pequeño en dos fases y lo deja apoyado a un lado. La cámara permite cancelar y reubicar al personaje si un enemigo se acerca. Al abrir, se ve el tambo y se oye una voz. Este punto activa control y evita repetir todos los saltos al fallar en el patio.

Los supervivientes tienen una pequeña escena: uno limpia hollín de un recipiente y otro permanece sentado, sujetando el brazo lastimado. Wayra pregunta por el relevista desaparecido. Responden que vieron pasar a alguien con una chuspa similar, pero no pueden identificarlo. Esa incertidumbre conserva el misterio y evita declarar una muerte sin pruebas. El registro de entregas se guarda junto al quipu de misión, en una sección diferente de inventario; si el jugador lo inspecciona se ve un sello de turno, pero necesita la comparación del nivel 9 para interpretarlo.

La transición final muestra al superviviente señalando la subida a la puna. La cámara vuelve detrás de Wayra y el camino sigue unos metros más allá de la terraza. Al cargar el nivel 9, el tambo dañado permanece atrás con el mismo grado de daño y los personajes en posiciones equivalentes. No reemplazarlo por un edificio intacto ni hacer reaparecer el derrumbe.

**Organización prevista en Unity:** escena `Assets/Scenes/Campana/Nivel08_FiloRiscos.unity` y recursos en `Assets/Niveles/FiloRiscos/`. Separar malla de suelo transitable, colisiones de roca, controlador de desprendimiento, palanca, supervivientes, vigías y registro. El derrumbe necesita una versión de escenario anterior y posterior, sin regenerar mallas y colliders cada fotograma. Compartir la terraza final con el inicio del 9 para que no se desplace al cambiar de nivel.

### NIVEL 9 — El tambo de la puna

**Lugar y duración:** meseta alta de puna, pastizales de ichu, cielo amplio y tambo de piedra; 9–11 minutos. **Objetivo:** sobrevivir al trayecto de altura, comparar dos registros con una especialista en quipus y decidir cuál llevar a la costa. La puna tiene frío y viento; no habrá enemigos de aparición repentina en cada curva.

#### Continuidad, clima y decisiones

El inicio reproduce la terraza final del nivel 8 y el sendero sube hacia una meseta. Una transición de pasos y amanecer representa horas de viaje sin mover a Wayra mágicamente a otro edificio. Se ve cómo cambia la vegetación: menos árboles, ichu bajo, roca, lagunas pequeñas y aire frío. No introducir nieve tropical de postal en toda la escena.

**Sistema de abrigo legible.** Por primera vez el frío tiene una barra corta de exposición separada de la resistencia. Sube solo en zonas marcadas por viento y baja al abrigarse detrás de rocas o dentro del tambo. Si se llena, Wayra camina más lento hasta entrar en abrigo; no muere automáticamente por esperar. La coca reduce el desgaste de resistencia, pero no sustituye el abrigo. Un poncho seco que entrega una pastora prolonga el tiempo seguro en la intemperie. Se muestra una explicación breve antes del primer tramo frío.

1. **0:00–2:00, primeras ráfagas.** La pastora advierte del tiempo y ofrece el poncho tras ayudar a reunir una cuerda suelta de su carga. La acción usa acercarse, recoger y devolver; recompensa clara y animación de tela visible. Si Wayra no ayuda, hay más abrigos en el camino y puede seguir.
2. **2:00–4:00, meseta expuesta.** Elegir entre una ruta corta con viento lateral y una ruta larga al resguardo de rocas. Las ráfagas mueven ichu, cabello y capa antes de afectar velocidad; no desplazan al jugador hacia un precipicio sin aviso. Una pequeña manada de camélidos cruza a distancia y ayuda a que la zona se sienta habitada, sin bloquear el sendero.
3. **4:00–6:30, señales contradictorias.** Dos postes indican órdenes distintas. Wayra recoge una tablilla de turno y escucha el recado oral de un chasqui cansado. El jugador compara procedencia y destino; la elección sirve para orientar la búsqueda, pero una respuesta equivocada conduce a una breve corrección en el tambo, no a un final falso.
4. **6:30–9:00, quipucamayoc.** Dentro del tambo, una especialista compara el quipu de Wayra, el registro rescatado y una copia reciente. La interacción es observar tres grupos de nudos, escuchar la explicación y seleccionar la discrepancia indicada. No afirmar que el jugador puede leer quipus históricos solo por contar colores: el significado exacto de estos registros es una convención ficticia explicada por la especialista. Ella concluye que se intentó redirigir el aviso hacia una posta costera controlada por otro encargado.

**Recursos y ritmo.** Agua y cancha antes del tramo expuesto, ch’arki en un abrigo intermedio, coca junto a la subida final. Controles al recibir el poncho, al salir de la meseta y dentro del tambo. Un fogón permite bajar exposición al frío, sin regalar resistencia. Pasos sobre tierra seca, piedra y ichu distintos; respiración y viento moderados, música contenida durante la comparación.

**Final.** La especialista marca una ruta de la vertiente occidental y devuelve a Wayra el quipu auténtico. «No confíes en el sello de la próxima posta; busca a la encargada del depósito del valle». La manta «DOS REGISTROS, UNA VERDAD» enlaza con el nivel 10 desde la puerta del mismo tambo. Un relevo narrado explica que el siguiente mapa representa otro tramo de descenso, mientras Wayra permanece a la vista durante el cambio.

#### Frío, abrigo y lectura del paisaje

La exposición comienza en cero al salir del abrigo inicial y solo aumenta cuando una zona de viento señalada alcanza a Wayra. La barra muestra «Frío» y un icono sencillo; el borde se aclara al acercarse a un refugio. Tras una roca o dentro del tambo disminuye de modo gradual. No recuperar resistencia por estar al abrigo: el sistema informa de protección térmica, no de energía gratuita. El poncho adicional se coloca sobre la ropa existente y responde al viento sin atravesar la capa del personaje; si técnicamente genera cruces, simplificarlo a una manta corta sobre hombros con animación segura.

Los dos caminos de la meseta se ven desde una roca de orientación. El atajo expuesto ahorra tiempo pero requiere detenerse en un abrigo intermedio; la ruta protegida permite avanzar lentamente sin agotamiento de frío. Pequeñas lagunas reflejan el cielo y están hundidas en terreno; no forman paredes azules. Las manadas se mueven al fondo y no pisan la senda. La luz de altura se vuelve más fría, pero la visibilidad permite localizar piedras, alimentos y señalización.

La especialista explica por qué las marcas importan, sin enseñar al jugador un alfabeto inventado del quipu. En vez de «leer nudos» directamente, Wayra presenta los tres objetos y escucha la comparación: un registro afirma que la carga siguió al oeste, otro que volvió a la posta anterior y el quipu auténtico conserva el destino oral. El jugador identifica cuál declaración contradice las otras. Puede pedir una pista a la especialista tras un intento. La resolución siempre termina en una conclusión concreta y audible; no depende de acertar una adivinanza arbitraria.

#### Actuación, audio y guardado

La pastora tiene su propia silueta y ropa de trabajo; no reutilizar un chasqui con capa como «campesino». Al devolverle la cuerda, el gesto muestra entrega de mano a mano. En el tambo, Wayra coloca el quipu sobre una manta, la especialista separa los cordeles con ambas manos y señala la discrepancia. La cámara alterna plano general y primer plano sin ocultar subtítulos ni quipu. Música baja, viento detrás de paredes amortiguado, fogón discreto, respiración que solo se oye en la meseta.

Guardar exposición al frío solo al activar un control o salir de una zona; al reintentar aparece con un valor seguro, sin restaurar comida. El poncho obtenido persiste al pasar al 10, con opción de llevarlo visualmente hasta el descenso cálido. El quipu auténtico nunca se consume ni se reemplaza por la copia. La copia queda identificada como evidencia, no como nuevo mensaje principal.

Comprobar: 1) terraza 8 y subida 9 coinciden; 2) ambas rutas son transitables con poco alimento; 3) el frío se anticipa, admite refugio y no mata sin salida; 4) el poncho no atraviesa cuerpo ni capa; 5) comida y agua están accesibles; 6) la comparación tiene pista y cierre claros; 7) el quipu verdadero sigue en posesión de Wayra; 8) el tambo no flota y su techo parece ichu; 9) el enlace 9 → 10 conserva inventario, postura y hora narrativa.

#### Progresión detallada de la altura

La subida inicial parte de la terraza ya conocida, con huellas y un hilo de agua que sale de una grieta; después el terreno se abre en pastizales. Dos curvas grandes permiten ver cómo el tambo anterior se aleja. Antes de entrar al frío aparece un abrigo de roca y la pastora con su carga. Wayra puede ayudarla mientras aprende a localizar refugios. El poncho no es un premio mágico: el diálogo explica que es una capa adicional de tejido para cortar el viento. Si el jugador se marcha sin él, la ruta larga protegida sigue disponible, pero los trayectos expuestos se vuelven menos convenientes.

La barra de frío se llena con un ritmo predecible y un icono de viento indica exposición. A un tercio, Wayra se frota los brazos al detenerse; a dos tercios, la respiración se oye más y disminuye ligeramente la aceleración. El indicador no tapa la barra de resistencia. Al llegar a refugio, se muestra «A cubierto» y baja la exposición. La cámara no coloca el borde de un risco detrás de un icono. En esta primera versión el frío no mata; si se decidiera añadir daño después, habría que diseñar curación y avisos específicos antes de implementarlo.

La mitad de la meseta contiene una zona de decisión visible: el atajo asciende entre piedras y sufre ráfagas, mientras la ruta larga bordea una laguna y pasa por dos refugios. El minimapa enseña ambas ramas desde el punto de observación. Coca y agua se colocan en lugares plausibles, no flotando en la orilla. La laguna se hunde en una depresión, tiene límite físico y no obliga a Wayra a entrar en agua helada. La manada al fondo cruza cuando el jugador se aproxima a una zona amplia, con animación sencilla y sin formar una barrera de animales.

El tambo de la puna se ve a distancia como un volumen bajo de piedra con cubierta gruesa de ichu; alrededor hay un pequeño muro de resguardo y un fogón. La especialista espera dentro con un ayudante, no sola en medio de una tormenta. La mesa de comparación es una manta sobre piedra baja, con sitio para Wayra, los tres registros y los personajes. El plano permite verlos sin superposición. Tras acertar o pedir pista, la especialista devuelve físicamente el quipu verdadero a las manos de Wayra y le señala la salida oeste.

#### Interfaz y persistencia de la investigación

El inventario distingue «Quipu de misión», «Registro de entregas» y «Copia sospechosa». La copia solo se conserva como evidencia si se recogió; el diálogo principal funciona aunque un indicio opcional falte. Los textos del puzle se muestran en una manta legible, sin simular traducción literal de nudos. El jugador puede cerrar y volver a abrir la inspección sin reiniciar el nivel. Esc libera el puntero y abre pausa en vez de activar el giro de cámara. Guardar la comparación resuelta antes de iniciar la manta final, para que Continuar no obligue a repetirla.

Al salir del tambo, un mensajero toma una ruta distinta en segundo plano. Su presencia recuerda que la red opera por relevos y que Wayra no recorre todo el imperio solo. Una frase subtitulada indica que pasarán días antes de llegar a los caminos de la costa. El nivel 10 reproduce esta puerta y primer descenso, y el paso de tiempo se comunica después, durante el recorrido, sin una pantalla que cambie por completo el paisaje de forma instantánea.

**Organización prevista en Unity:** escena `Assets/Scenes/Campana/Nivel09_TamboPuna.unity` y recursos en `Assets/Niveles/TamboPuna/`. Mantener frío, abrigo y comparación de registros como sistemas distintos. El estado térmico no debe entrar en el sistema de resistencia como una resta oculta. Compartir la puerta y primer tramo de descenso con el 10; reutilizar materiales de ichu y piedra, pero crear vegetación y luz propias de altura.

### NIVEL 10 — El descenso vigilado

**Lugar y duración:** salida del tambo alto, quebradas secas, escalones antiguos y camino de la vertiente occidental; 9–12 minutos. **Objetivo:** conservar el quipu y alcanzar el valle bajo. La amenaza pasa de observar a perseguir, con preparación y rutas alternativas.

#### Secuencia principal

El comienzo conserva la puerta, la especialista y la orientación del final del nivel 9. El clima se vuelve más seco conforme se desciende. Un plano amplio revela el serpenteo del camino y tres puntos de refugio. El minimapa muestra distancia recorrida y terreno conocido, sin revelar automáticamente patrullas ocultas.

1. **Reconocimiento.** Desde una atalaya Wayra observa un grupo armado controlando la salida inferior. Puede marcar mentalmente un paso entre terrazas, escuchar una conversación sobre la orden falsa y recoger una ración. Estos hombres no representan a un pueblo histórico concreto ni a todos los opositores del Inca: son personajes de la trama ficticia.
2. **Primer bloqueo.** Dos rutas: pasar agachado tras muros de piedra con pausas de sigilo o activar una campanilla de cuerda lejos del camino con la huaraca para atraer a los vigías. La huaraca también puede cortar una cuerda de señal a corta distancia. Fallar inicia persecución breve, no derrota instantánea.
3. **Fuga por la quebrada.** Cuando los perseguidores confirman que Wayra lleva el quipu, se activa una carrera de 90–120 segundos dividida en tres sectores con controles. Saltos claros, un descenso por escalones y una roca que se desplaza después de un aviso. No usar corredores infinitos, cámara que vibra sin parar ni enemigos que aparezcan delante. Con resistencia baja hay desvíos caminables y abrigos donde perderlos de vista.
4. **Decisión de provisiones.** Una chuspa caída contiene comida; recogerla cuesta tiempo y aumenta el riesgo de detección. Se puede dejar atrás. Wayra nunca pierde arbitrariamente el inventario completo. En la salida, una agricultora indica un cauce que conduce hacia las lomas costeras.

**Controles y fallo.** Controles antes del bloqueo, al llegar al primer abrigo y tras la fuga. La persecución se reinicia desde su sector, conservando lo gastado y recogido. Los enemigos tienen visión, oído, búsqueda y retirada claros. Si lo alcanzan, se reproduce una captura breve y se vuelve al control; no mostrar muerte gráfica. Las rocas y muros tienen colliders sólidos, el jugador no puede entrar en ellos y la cámara no se hunde en la pared.

**Cierre.** Tras ocultarse, Wayra ve el cambio de color del cielo y un sendero que baja hacia nubes bajas. La manta «EL MENSAJE SIGUE EN TUS MANOS» enlaza con el nivel 11 desde la salida del mismo abrigo. Se oye por primera vez una garúa suave.

#### Dirección de la persecución

La atalaya inicial permite planear antes de correr: se ven una pared con marcas, un puente bajo sobre un cauce seco, tres abrigos y el final de la quebrada. La persecución no comienza por cruzar un gatillo invisible, sino por una acción reconocible: un vigía identifica la chuspa de Wayra y grita al otro. Si Wayra pasó sigilosamente, la alarma puede empezar más adelante, pero se mantiene la misma ruta de salida. En cada sector hay un trayecto principal rápido y una variante de menor exigencia física. Una flecha de tela o mojones orientan en curvas cerradas sin llenar la pantalla de marcadores modernos.

**Sector A, muros de terraza.** Un muro caído exige saltar bajo y luego girar. El primer enemigo queda atrás y no aparece teletransportado delante. **Sector B, cauce seco.** Wayra cruza un puente de piedra bajo o baja al cauce y vuelve a subir por una rampa; el puente es rápido, el cauce ofrece cobertura. **Sector C, roca móvil.** Un aviso de grava indica que una roca pequeña cerrará la ruta recta; la salida por un lateral ya se ve antes de que caiga. La roca se detiene apoyada en el suelo y no bloquea ambos caminos. La última curva conduce al abrigo seguro.

La IA no necesita seguir exactamente todos los saltos del jugador: puede usar caminos predefinidos con señales de distancia, mantener presión y retirarse al perderlo. Evitar enemigos con velocidad infinita que compensen cualquier ventaja. El sonido de respiración crece con el esfuerzo; la música marca cada sector sin tapar indicaciones. La cámara amplía campo visual un poco al correr, sin vibración ni desenfoque que oculte apoyos. Si se acaba la resistencia, caminar por la variante segura y esconderse permite sobrevivir.

#### Consecuencia narrativa y preparación del descenso

Al recoger la chuspa caída, Wayra encuentra una marca usada también en los bultos desviados. Si no la recoge, la especialista del nivel 11 puede aportar la misma pista mediante conversación. De esta manera la elección altera el diálogo y la cantidad de provisiones, no bloquea la trama. En el abrigo, Wayra comprueba el quipu y dice: «Aún está conmigo». La agricultora señala la bajada hacia las lomas y explica que los relevos siguientes cubren un tramo mucho más largo que este mapa.

Conservar el poncho del nivel 9 solo como prenda visual hasta que el clima se caliente. La desaparición del efecto de frío se muestra mediante cambio de ambiente y una frase, no mediante un reseteo inexplicado. En la salida, el terreno rocoso empieza a mostrar plantas bajas de loma y humedad nocturna. La garúa anticipa el nivel 11 antes de pulsar Siguiente.

#### Producción y aceptación

Escena propuesta `Assets/Scenes/Campana/Nivel10_DescensoVigilado.unity`; recursos propios en `Assets/Niveles/DescensoVigilado/`. Reutilizar controlador de sigilo del 7, huaraca del 6, rocas y muros con colliders y sistema de controles. La persecución necesita un controlador de sectores con eventos registrados, rutas alternativas y un modo de reintento reproducible. Un enemigo no debe cambiar la posición del jugador por colisión, ni esconderse dentro de una roca. Limitar polvo a las zonas del evento y reutilizar audio sin instanciar fuentes en cada paso.

Comprobar en tres partidas: una sigilosa, una con alarma temprana y una con resistencia baja. Verificar que cada ruta llegue al abrigo, que las provisiones recogidas no reaparezcan, que el quipu nunca se pierda por un fallo y que el paso al nivel 11 empiece exactamente en la salida del abrigo. Medir duración sin alargarla mediante una carrera infinita.

#### Reglas de detección y reintento

Los perseguidores pueden ver a Wayra si la línea hacia su torso está despejada; la cobertura de roca y muro debe corresponder a la geometría. No detectar a través de una pared, debajo del terreno o a través de una loma. El sonido de pasos tiene radios distintos para caminar, correr y aterrizar. La huaraca contra una campanilla crea un foco sonoro temporal. Al perder de vista a Wayra, los enemigos investigan el último punto conocido unos segundos y luego vuelven al bloqueo o abandonan la búsqueda según el sector. Mostrar su estado con voz y postura, no con iconos enormes flotantes.

Al comenzar la persecución, cerrar solo el acceso por el que ya llegaron los hombres, dejando visible el camino de escape. Un texto breve «Busca el abrigo tras el cauce» aparece durante los primeros segundos y se apaga. Cada sector tiene un punto seguro donde la cámara vuelve a una distancia normal. Si el jugador es capturado, reproducir un gesto breve de inmovilización y fundido; no quitarle el quipu ni borrar el nivel anterior. Al reintentar, restablecer posiciones de vigías y roca móvil de ese sector, pero conservar el inventario y objetos recogidos según el guardado. Evitar que el enemigo aparezca en el mismo punto de reaparición.

La ruta lenta necesita tiempo suficiente para que un jugador sin resistencia encuentre cobertura. Las patrullas no deben avanzar a velocidad superior simplemente porque Wayra eligió caminar. Se probará con el valor mínimo de resistencia, sin coca y con el inventario vacío. Si no existe salida viable, se ajustan distancias y visión antes de subir la velocidad del personaje. En la ruta rápida, los saltos mantienen la animación normal y las manos no atraviesan el quipu o la capa al aterrizar.

#### Paisaje y continuidad hacia la costa

La quebrada empieza con piedra fría y termina con roca más seca, tierra y vegetación escasa. Hay un cauce seco con marcas de crecida antigua, pero no agua suspendida. El camino está construido sobre apoyos del terreno; muros cortos de piedra dan cobertura y borde. Las rocas del desprendimiento tienen tamaños desiguales y se asientan donde caen. La luz cambia lentamente hacia la tarde, y desde el abrigo se percibe bruma baja a lo lejos. Los edificios del nivel 9 permanecen atrás solo si la distancia visual lo permite; no duplicar casas al azar en laderas inclinadas.

El diálogo de la agricultora al final puede variar: si Wayra obtuvo la marca de la chuspa, reconoce el símbolo y pregunta por el depósito; si no, solo pide dirección hacia el valle. En ambos casos ella lo orienta. El cierre no revela todavía el mar; deja oír garúa y muestra lomas bajas. El nivel 11 empieza exactamente en ese abrigo y desarrollará la llegada al océano con tiempo para observarla.

### NIVEL 11 — Donde termina la montaña

**Lugar y duración:** lomas de neblina costera, valle irrigado y primer mirador del océano Pacífico; 8–10 minutos. **Objetivo:** localizar a la encargada fiable del depósito, reunir una prueba del desvío y abrir el acceso a la posta final. El mar es parte del paisaje y del sonido, no un fondo plano azul.

#### Transición de la sierra a la costa

El nivel empieza en el abrigo del final del 10, con garúa y suelo húmedo. La montaña queda detrás; el camino baja por curvas hasta lomas con vegetación estacional, luego a un valle de cultivos y finalmente a una terraza desde la que se ve el mar. Un paso del tiempo breve y subtitulado representa los relevos intermedios: «Tras varios días por los caminos del oeste…». La ropa y provisiones de Wayra permanecen. Evitar que parezca que recorrió cientos de kilómetros en diez minutos.

1. **Lomas en garúa.** Visibilidad cambiante, pero los bordes del camino y apoyos se ven siempre. El suelo resbaladizo exige bajar la velocidad en dos pendientes; correr sin cuidado provoca un deslizamiento corto recuperable, no una caída inevitable. Hay muros bajos de piedra y vegetación propia del clima, no los árboles densos de los niveles 6 y 7 reutilizados sin cambio.
2. **Valle habitado.** Un canal de riego, cultivos y depósitos muestran actividad humana. Wayra conversa con un cuidador que vio retirar bultos de una posta antes de tiempo. Para obtener la prueba debe ayudar a cerrar una compuerta simple y cruzar por un puente de piedra bajo; un desvío permite evitar el agua. El agua sigue un cauce excavado y no flota ni termina en un rectángulo.
3. **Rastreo del depósito.** La encargada señala dos marcas de carga: una corresponde a la ruta legítima y otra a un desvío reciente. Wayra contrasta lo oído en el nivel 9 con el registro del nivel 8. Una interacción de inspección breve confirma cuál puerta de la posta final debe evitar. La pista recompensa explorar, pero el diálogo principal asegura que nadie quede bloqueado por no hallar un objeto minúsculo.
4. **Revelación del mar.** Al subir al mirador, la cámara abre lentamente el horizonte. Costa irregular, oleaje con espuma en orilla, bruma marina, aves lejanas y sonido de mar que crece de forma espacial. Se ve la posta final sobre una terraza, no sobre el agua. Una silueta de mensajero hace una señal incompleta antes de desaparecer tras un muro.

**Recursos y controles.** Agua y cancha en el valle, ch’arki antes de la subida al mirador, coca opcional junto al depósito. Controles tras las lomas, junto a la encargada y en el mirador. La garúa reduce contraste, no añade una barra nueva. La música se abre en el primer vistazo al mar y baja al acercarse a la posta silenciosa.

**Cierre.** Wayra toca el pututu desde el mirador. La posta responde con una sola nota cortada. La encargada dice: «Yo entraré por el depósito. Tú busca a quien debe recibir el registro». La manta «EL MAR Y LA ÚLTIMA POSTA» enlaza con el nivel 12 en esa misma terraza, con la posta, el mar, la luz y ambos personajes en idénticas posiciones.

#### El valle y el primer mar

El descenso no termina abruptamente en una playa. Primero se ve una franja de lomas húmedas y suelo arenoso; después un cauce que riega campos y caminos de tierra; solo desde un mirador alto aparece el horizonte del Pacífico. Esta secuencia espacial explica el paso de la sierra a la costa. El mar debe tener orilla irregular, olas que avanzan hacia la arena y espuma baja. No usar un plano azul que atraviese montañas ni agua que flote sobre un barranco. Rocas de costa parcialmente enterradas, aves a distancia y bruma dan escala.

En las lomas, un deslizamiento se activa solo si Wayra corre sobre una superficie marcada como resbaladiza. Se ve cómo el pie pierde agarre, se permite corregir dirección y el personaje termina en una zona segura cercana. La consecuencia enseña a leer terreno, no repite un derrumbe mortal. Hay una ruta estable más larga. En el valle, la compuerta de riego tiene agua aguas arriba, canal tallado y tierra húmeda aguas abajo. Al cerrarla, desciende el caudal y queda accesible un puente bajo; la animación muestra manos en la madera y resistencia al empujar. Si el jugador se aleja, la compuerta vuelve a una posición lógica y no deja un collider invisible.

La encargada del depósito es un personaje propio, no otra copia del protagonista. Conoce el orden de los bultos, pero no sabe lo ocurrido en Cajamarca. Su conversación distingue observación de interpretación: «Vi que salieron antes del turno» es un testimonio; «alguien alteró todas las rutas» sería una conclusión que todavía no posee. Wayra muestra el registro recuperado, ella reconoce la marca local y enseña un acceso de servicio. Si faltaba la pista de la chuspa del nivel 10, la marca del depósito la reemplaza. Su ayuda no convierte la investigación en una larga escena de texto: la acción principal es llegar, comprobar y preparar la entrada.

#### Puesta en escena, interfaz y sonido

La música cambia en el mirador después de un segundo de silencio; Wayra se detiene por decisión del jugador o al entrar lentamente en una zona amplia, nunca en un salto. La cámara sube unos grados y revela mar, posta y sendero de llegada en un plano continuo. El control vuelve en cuanto el jugador lo pide. El minimapa mantiene el norte y muestra la senda y el puesto costero, no una costa invertida. En el puesto se ve movimiento distante de dos figuras, pero no se revela aún su lealtad. El pututu tiene eco suave al aire libre y respuesta cortada desde la dirección real de la posta.

Paso sobre grava húmeda, arena compacta y piedra con timbres distintos; garúa de baja intensidad, canal y oleaje regulados por distancia. El panel de objetivo se actualiza de «Busca la encargada» a «Acércate al mirador» y luego «Examina la posta». No tapar el horizonte con el minimapa ni usar subtítulos sobre las zonas de salto. La interfaz de pausa y la chuspa siguen funcionando con ratón liberado solo cuando se abre un menú.

#### Guardado y pruebas específicas

El primer control está tras la loma resbaladiza, el segundo en el depósito y el tercero en el mirador antes de la última conversación. Guardar el estado de compuerta, prueba encontrada y pututu tocado. Al reintentar, no dejar el canal seco si la compuerta aparece abierta, ni volver a otorgar alimento ya recogido. El nivel 12 comienza con la misma encargada, la señal de pututu apagándose y Wayra en el mismo borde del mirador.

Comprobar: continuidad visual 10 → 11; dos rutas por la loma; corrección posible del deslizamiento; agua contenida y compuerta coherente; casa, puente y personajes asentados; prueba accesible aunque falte la pista opcional; mar con orilla y sonido; minimapa orientado; manta y enlace 11 → 12 sin salto de posición.

#### Paisaje costero construido en capas

El mapa no debe parecer una pieza de sierra pegada a un rectángulo de playa. El primer tercio conserva roca de quebrada y empieza a mostrar humedad; el segundo tiene lomas con vegetación baja y arena compactada; el último abre el valle irrigado, depósitos y costa. Las alturas descienden con continuidad. El camino mantiene un borde físico o una caída visible en tramos altos, y se ensancha cerca de cultivos. Los árboles aparecen donde hay agua; las lomas expuestas tienen plantas pequeñas, no un bosque idéntico al nivel 6. Rocas, canales y edificios usan alturas del terreno en sus bases para evitar flotación.

El mar se ve desde tres distancias: primero una franja de horizonte entre bruma, luego la línea de costa y al final olas reconocibles. Se puede usar una malla de agua animada de bajo coste con espuma solo cerca de orilla. La superficie tiene profundidad aparente y límite con arena; no debe verse el borde de un plano ni atravesar el acantilado. El sonido pasa de remoto a cercano según la posición. Aves marinas se mantienen lejos de la cámara y no generan sombra dinámica individual.

La compuerta de riego constituye una interacción diferente de correr y saltar: hay que observar el sentido del agua, soltar un pasador de madera, empujar la tabla y cruzar cuando el canal queda bajo. El cuidador ayuda con una frase si Wayra intenta cruzar antes. El canal sigue teniendo una ruta alternativa de tierra para quien no quiera manipular la compuerta; manipularla permite un atajo y un registro adicional. La acción no representa una tecnología moderna ni crea una presa gigantesca. El puente de piedra se coloca sobre el cauce y apoya en ambas orillas.

#### Personajes, misión y cierre emocional

El cuidador lleva ropa de trabajo y se mueve entre compuerta y campos. La encargada espera junto al depósito, donde tiene sentido su papel; no aparece como un NPC aislado en medio del sendero. Al mostrarle el registro, Wayra puede preguntar por el relevista desaparecido. Ella no conoce su destino, pero vio pasar a un corredor sin el bulto que debía transportar. Esto mantiene la historia del primer encargo presente sin resolverla con una frase fácil. El objetivo cambia a la última posta, y se ve físicamente desde el mirador antes del final.

La revelación del mar es un respiro tras cinco niveles de peligros en altura. No añadir un nuevo puma ni un ataque sorpresa en ese plano. La amenaza vuelve con la respuesta cortada al pututu: una señal incompleta y dos figuras que se apartan de la entrada. Wayra y la encargada acuerdan entrar por lados distintos, pero ambos parten del mismo mirador al inicio del nivel 12. La manta final resume lo aprendido sin contar todavía quién alteró las entregas.

**Organización prevista en Unity:** escena `Assets/Scenes/Campana/Nivel11_FinMontana.unity` y recursos en `Assets/Niveles/FinMontana/`. Separar cauce y compuerta de la malla de terreno para controlar estado y colisión. La costa puede usar malla de mar con animación de material y espuma local, sin cientos de objetos por ola. El mirador, la encargada y la última posta forman un enlace compartido con el nivel 12. Guardar compuerta, prueba del depósito y señal tocada de forma independiente.

### NIVEL 12 — El silencio del pututu

**Lugar y duración:** terraza costera, depósito, patio y puesto administrativo junto al mar; 15–20 minutos la primera vez. Es el nivel más largo, con varios objetivos y un cierre jugable. **Meta:** proteger el quipu auténtico, descubrir quién desvió los relevos y lograr que la noticia llegue a una red de mensajeros fiable. La situación histórica de 1533 es más amplia que el antagonista ficticio: el jugador no «salva» ni «derriba» por sí solo al Tawantinsuyu.

#### Marco histórico y tono

La guerra entre Atahualpa y Huáscar, la llegada de los españoles, la captura de Atahualpa en 1532 y su muerte en julio de 1533 son hechos históricos. La información no viajaba instantáneamente: Wayra puede recibir una noticia tardía transmitida por otros corredores, sin estar presente en Cajamarca ni representar una escena de ejecución inventada. El uso del Qhapaq Ñan para comunicaciones y, después, por los invasores forma parte del contexto documentado [H1, H11]. El puesto costero, sus funcionarios, los mensajes concretos y la persecución de Wayra son ficción. No atribuir la conquista a un único traidor ni presentar a todos los pueblos no incas como enemigos.

#### Acto I — La posta que no responde · 0:00–4:00

Wayra y la encargada comienzan en el mirador exacto del nivel 11. El mar y las lomas continúan sin cortes visibles. El pututu suena; el sonido rebota en muros de piedra, pero la respuesta es incompleta. El jugador debe descender por un acceso con dos alternativas: sendero expuesto con vigía o canal de servicio protegido por muros. Un pequeño desprendimiento bloquea el retorno inmediato, con aviso y ruta de salida, sin cerrar el nivel arbitrariamente.

En el patio hay una cuerda de señal cortada, huellas de varios corredores y provisiones que nadie retiró. Un guardia herido aún puede hablar: «Se llevaron el registro, no a todos los mensajeros». Wayra decide darle agua de su bolsa o tomar una vasija del patio. La ayuda no exige sacrificar un recurso imposible de recuperar. Se activa un control al terminar la conversación.

El sendero expuesto tiene un muro de altura suficiente para cubrirse, una atalaya visible y dos turnos del vigía marcados por el toque de una campanilla. El canal de servicio es más lento, con agua baja y piedras resbaladizas; termina detrás de un depósito. No se permite nadar ni cruzar por mar abierto. La encargada acompaña a Wayra a una distancia segura, se agacha cuando él usa cobertura y espera en el patio si el jugador toma el camino expuesto. No teletransportarla delante de una puerta ni hacerla atravesar muros. Un diálogo corto al entrar sustituye una cinemática larga: **Encargada:** «Ese puesto debía responder con dos notas». **Wayra:** «Solo escuché una».

El patio presenta tres pistas en orden visual: cuerda cortada a la altura del poste, fogón aún tibio y huellas que salen hacia el depósito. Examinar cualquiera actualiza el objetivo; las otras añaden contexto. El guardia herido señala que el desvío fue reciente y que la autoridad de confianza todavía está en el puesto. No sabe quién ordenó el cambio, por lo que no revela el misterio prematuramente. La interacción de agua usa el mismo sistema de chuspa del juego y la vasija alternativa se ve al lado de una pared, no aparece mágicamente tras seleccionar diálogo.

#### Acto II — Pruebas y vidas · 4:00–9:00

La encargada abre una puerta de depósito de cortina tejida y muestra cajas con marcas de destinos cambiados. Wayra reúne **dos de tres pruebas posibles**: el registro de entregas del nivel 8, una marca de carga del nivel 11 y el testimonio del guardia. Si el jugador omitió registros opcionales previos, las dos pruebas locales siguen disponibles; el final nunca depende de un coleccionable oculto. Un pequeño puzle consiste en ordenar el recorrido de dos bultos según fecha y posta, con explicación de la encargada. No simula descifrar quipus históricos sin especialista.

Al investigar, una patrulla descubre el depósito. Hay tres soluciones viables: esconderse y salir por el patio trasero, distraer con la huaraca una campanilla exterior o cruzar por el techo bajo de ichu mediante un acceso preparado. Ninguna exige luchar cuerpo a cuerpo contra varios hombres. Los vigías señalan, llaman refuerzos y buscan durante un tiempo limitado; su comportamiento tiene estados claros. El jugador puede elegir entre asegurar la salida de la encargada o ir primero al archivo. Ambas rutas se reúnen antes de la entrega, con diálogo distinto.

El depósito tiene objetos con peso y tamaño plausibles: bultos textiles, vasijas, cuerdas y una estantería de madera sencilla. Las marcas de carga están en etiquetas de tejido y arcilla, no en letras modernas impresas. Wayra manipula solo dos bultos relevantes y deja el resto como ambiente. El puzle ofrece un panel de manta con dos espacios para ordenar «salió de la sierra» y «debía llegar a la costa»; si se invierte, la encargada da una pista. Puede repetirse sin perder recursos. La recompensa no es un poder nuevo: se desbloquea una ruta de servicio y una línea de diálogo que identifica a quién mostrar las pruebas.

**Ruta de rescate.** Si Wayra acompaña primero a la encargada, juntos aseguran una cortina lateral y ella guía al guardia herido hasta un patio protegido. El jugador deja el depósito durante unos 45 segundos y puede volver a recoger la prueba. **Ruta del archivo.** Si Wayra inspecciona primero, obtiene una marca adicional, pero la encargada espera oculta y los vigías cierran temporalmente la salida directa. El acceso por techo o patio trasero sigue abierto. Ambas variantes conservan a los tres personajes vivos y permiten llegar al quipucamayoc. La decisión altera el orden y el diálogo, no produce una falsa elección entre la vida de un aliado y la misión.

La salida por techo es un tramo construido, con escalera de piedra, superficie de ichu reforzada y descenso preparado. No se salta sobre un techo decorativo sin collider ni se cae a través de fibras. La huaraca puede golpear la campanilla para distraer, pero no destruir una pared. Si Wayra es visto, tiene tiempo y ruta visible para huir; se evita el combate obligatorio contra múltiples patrulleros.

#### Acto III — El mensaje auténtico · 9:00–13:00

Wayra alcanza el patio del puesto. Un funcionario ficticio intenta aceptar una copia y enviar el quipu verdadero a otra ruta. Un quipucamayoc que llegó con un relevo escucha el recado oral de Wayra y compara los registros. La escena alterna control y diálogo: Wayra muestra las pruebas elegidas, responde a una pregunta sobre el destino y protege el quipu mientras la encargada cierra la salida de los vigías. Si el jugador se equivoca, el especialista pide revisar la prueba; no se destruye el mensaje ni se impone un final malo sin aviso.

El antagonista admite haber desviado mensajes locales por interés y miedo durante la crisis, sin afirmar que organizó hechos históricos de 1532–1533. Su captura no resuelve la guerra ni la invasión. La secuencia jugable final usa las habilidades aprendidas: cruzar el patio bajo cobertura, saltar un obstáculo caído, accionar la cuerda de señal restaurada y tocar el pututu real de la cintura. La música baja para que el sonido se escuche completo. Desde otra posta llega una respuesta; luego otra más lejana. La red todavía tiene personas dispuestas a transmitir el aviso.

La autoridad de confianza no acepta automáticamente a Wayra porque lleve el uniforme de chasqui. El quipucamayoc solicita tres cosas: origen del encargo, recado oral y registro de relevo. Wayra los proporciona mediante el diálogo y las pruebas reunidas. El jugador selecciona la evidencia física que contradice la copia; una selección errónea provoca una aclaración, no una condena. La especialista del nivel 9 puede ser recordada por nombre en el diálogo, de modo que la investigación de capítulos anteriores tenga efecto aquí. La cámara muestra manos, quipu y rostros en alternancia; ninguna mano atraviesa la manta o el objeto.

Propuesta de diálogo central:

1. **Funcionario:** «Deja el quipu aquí. La ruta fue cambiada por orden del puesto».
2. **Wayra:** «La orden no coincide con el registro de la montaña ni con el recado que recibí».
3. **Quipucamayoc:** «Dime quién te entregó el mensaje y a qué posta debía seguir».
4. **Wayra:** «Salí de la posta cercana a Cusco. Cada relevo debía conservar este destino».
5. **Encargada:** «Estos bultos salieron antes del turno. Yo misma vi la marca de carga».
6. **Funcionario:** «Los caminos ya no obedecen como antes. Pensé que desviar los avisos me daría tiempo».
7. **Quipucamayoc:** «Tu miedo no cambia el mensaje. Restablezcan la señal».

El funcionario no explica «la caída del imperio» ni confiesa una conspiración omnipotente. La secuencia pasa enseguida al patio: un vigía intenta cortar otra vez la cuerda, Wayra se cubre tras un muro, rodea una piedra caída y alcanza el poste. El objetivo cambia con claridad de «Protege el quipu» a «Restablece la señal». Tras atar la cuerda, el jugador mantiene E para tensarla y F solo si necesita distraer al vigía; hay ruta de sigilo sin lanzar. Finalmente pulsa E para tocar el pututu. El sonido completo y las respuestas distantes constituyen la recompensa jugable, no solo un vídeo de cierre.

#### Acto IV — La noticia del norte · 13:00–18:00

Tras la entrega, un chasqui agotado entra desde el camino costero. La cámara no corta a una batalla inexistente: permanece con los mensajeros. Él comunica que Atahualpa murió en Cajamarca. Se deja un silencio breve y se muestra la reacción de Wayra, la encargada y el quipucamayoc sin dramatizar con gritos ni afirmar que esta posta fue la primera en saberlo. La noticia histórica se presenta como mensaje recibido, con subtítulo que ubica Cajamarca lejos de la escena [H11].

Wayra pregunta: «¿A quién avisamos ahora?». La especialista responde: «A quienes siguen en el camino. El mensaje no termina aquí». El jugador recupera el control para una última acción voluntaria: entregar la copia corregida a dos relevistas que parten en direcciones distintas. Uno va hacia la sierra; otro sigue la costa. Wayra los ve correr mientras el mar ocupa el fondo. No se suicida ni se arroja al barranco: no hay base histórica para presentar ese destino como el de los últimos chasquis. El cierre es triste por la noticia, pero muestra que las personas y sus caminos continúan.

La llegada del corredor del norte debe sentirse distinta de los diálogos de los niveles previos: se oye una carrera agotada y un pututu débil, el personaje entra por el mismo camino visible, se apoya en el muro y pide agua. La noticia se expresa con frases cortas. **Corredor:** «Vengo de relevos del norte. Atahualpa ha muerto en Cajamarca». Nadie pronuncia inmediatamente un discurso largo. Se dejan unos segundos con viento, mar y gestos discretos; Wayra baja la mirada, la encargada sostiene la cuerda y el especialista guarda el registro. El subtítulo contextual ubica la información como noticia que viajó por la red, no como hecho ocurrido en esa costa ante los personajes.

El jugador puede acercarse a los dos relevistas y elegir primero a quién entregar una copia. La elección cambia el orden de salida y una línea final de Wayra; ambos mensajes parten. La entrega usa mano a mano y un gesto de asentimiento, sin copiar el mismo movimiento robótico del nivel 2. Si el jugador tarda, los relevistas esperan en puestos naturales y el mar sigue animado. No aparece un cronómetro que contradiga el tono del momento.

#### Desenlace y créditos

La cámara sigue unos segundos a los dos relevistas, vuelve al rostro de Wayra y asciende hasta mostrar camino, posta y mar en un mismo plano. Se oye el pututu a lo lejos y entra el título «EL ÚLTIMO MENSAJE». Texto final: «Wayra no pudo cambiar lo ocurrido en Cajamarca. Sí logró que su aviso llegara a quienes aún podían actuar». Luego aparece una nota histórica separada: «Atahualpa fue capturado en 1532 y ejecutado en julio de 1533. Wayra y esta misión son personajes y hechos ficticios inspirados en la red vial andina». Créditos y fuentes accesibles desde el menú, sin hacer pasar las escenas inventadas por reconstrucción documental.

La manta final bordada ofrece **Repetir nivel**, **Menú principal** y **Ver créditos** con iconos y botones funcionales. No mostrar «Siguiente nivel» si este es el final de la campaña. Se puede omitir el plano final después de verlo una vez; la primera vez no se corta el diálogo sin que el jugador lo pida. Guardar el nivel completado antes de abrir la manta.

#### Recursos, fallos y presentación

Tres controles: al entrar en el patio, tras reunir pruebas y antes de restaurar la señal. Comida y agua disponibles en lugares lógicos; no habrá una carrera obligatoria que exija una cantidad exacta de resistencia. Los recursos gastados y pruebas aseguradas no se duplican al reintentar. Captura por vigías devuelve al último control con una transición breve; el quipu auténtico permanece en el inventario narrativo. Esc pausa incluso durante subtítulos y permite hacer clic sin que el ratón gire la cámara.

El puesto usa muros de piedra, depósitos de barro, cuerdas, cortinas tejidas y techos de ichu con volumen; sin bisagras metálicas ni tablones modernos. El mar tiene costa, oleaje y sonido espacial de baja intensidad. Cada personaje se apoya en el suelo y cada puerta, piedra y pared tienen colisión coherente. Se reutilizan sistemas de movimiento, sigilo, huaraca, pututu, comida, diálogo y manta de cierre; el trabajo nuevo se concentra en secuencias, actuación, vegetación costera y horizonte marino.

#### Cámara, sonido y actuación de cierre

Cuatro encuadres especiales bastan: vista inicial desde el mirador, plano del depósito para la investigación, plano de manos y quipu en la confrontación y plano abierto de la respuesta de pututus. Todos vuelven al seguimiento normal mediante transición suave; si Wayra muere o se pausa, la cámara no queda atascada en un encuadre de diálogo. Evitar sacudidas constantes, zoom brusco y barras cinematográficas que oculten controles. Los subtítulos tienen tamaño legible y fondo tejido discreto, distintos de los letreros tallados del mundo.

El audio organiza la tensión: mar y viento al entrar, silencio relativo en el depósito, pasos y voces durante la búsqueda, música grave al confrontar, pausa musical para la señal, respuesta de dos pututus a distinta distancia, y solo ambiente marino cuando llega la noticia. La voz grabada es opcional; si no existe, el diseño funciona con subtítulos temporizados y botón para avanzar. El sonido de muerte de Atahualpa no se ilustra con gritos o batalla fuera de pantalla: es una noticia recibida, no un espectáculo.

La capa, el cabello y la ropa reaccionan a la brisa costera con amplitud moderada. Durante entrega, quipu y pututu, las manos siguen trayectorias preparadas fuera del pecho. El guardia herido conserva postura y apoyo; la encargada no se desliza al moverse; los relevistas parten con animación de carrera hacia puntos visibles y no desaparecen al cruzar la primera esquina. El plano final puede hacer un fundido después de que se alejen lo suficiente.

#### Escena, guardado y pruebas de aceptación del final

Escena propuesta `Assets/Scenes/Campana/Nivel12_SilencioPututu.unity`; recursos en `Assets/Niveles/SilencioPututu/`. Construir el puesto en módulos reutilizables: patio, depósito, puesto de señal, acceso por canal, acceso por techo y mirador compartido con el nivel 11. El enlace conserva el mismo prefab o subescena de mirador. Separar en componentes el estado de pruebas, el control de patrullas, el diálogo, la señal y los créditos. No hacer depender toda la misión de un único script que se rompa al repetir un evento.

Guardar al llegar, tras reunir pruebas y antes de la señal. Guardar además las decisiones de rescate y el orden de salida de relevistas, sin convertirlas en múltiples finales históricamente incompatibles. Repetir nivel restaura el inicio del 12; reintentar restaura solo el último control con objetos ya consumidos según guardado; Continuar vuelve al último estado válido. Tras completar, el menú principal ofrece historia, créditos y repetir sin borrar la campaña. No habilitar un «nivel 13» inexistente.

Comprobaciones obligatorias: 1) inicio idéntico al mirador final del 11; 2) dos accesos a la posta y tres salidas del depósito viables; 3) pruebas principales disponibles aunque falten pistas opcionales; 4) IA anticipable y sin paredes atravesadas; 5) todos los NPC apoyados y con diálogo en orden; 6) quipu auténtico nunca sustituido por la copia; 7) señal y respuestas audibles en dirección correcta; 8) noticia histórica fechada y separada de la ficción; 9) dos relevistas reciben copias y salen; 10) manta, créditos, pausa, cursor y guardado funcionan; 11) costa y mar no flotan; 12) partida completa desde el 11, FPS sostenidos y consola sin errores.

**Comprobación de aceptación de los niveles 7–12:** jugar cada enlace desde el final del nivel previo; comprobar posición, orientación, resistencia, inventario y clima; verificar todas las rutas alternativas, controles y desenlaces; revisar que el minimapa no invierta el movimiento; que no haya roca, casa o agua flotante; que los textos no atraviesen geometría; que las cámaras no vibren ni entren en paredes; y medir duración, FPS y errores de consola en una partida continua. Son criterios de diseño pendientes de implementar y probar, no una declaración de que esas escenas ya existen.

---

## MECÁNICAS GENERALES DEL VIDEOJUEGO

- **Resistencia:** Correr, saltar y escalar consume energía.
- **Hojas de coca:** Potenciador temporal para reducir el desgaste de resistencia.
- **Alimentación:** Cancha, charqui, agua y otros alimentos para recuperar energía.
- **Pututu:** Se utiliza para anunciar la llegada a las postas y activar los relevos.
- **Huaraca:** Arma de defensa y herramienta para lanzar piedras a objetivos.
- **Quipu:** Objeto principal de las misiones; debe protegerse y entregarse.
- **Sigilo:** Esconderse de enemigos y evitar enfrentamientos innecesarios.
- **Clima:** Viento, lluvia, niebla, frío y tormentas que afectan el recorrido.
- **Puntos de control:** Chaskiwasis y tambos permiten guardar avances y reabastecerse.
- **Coleccionables:** Quipus, relatos y objetos históricos que desbloquean información sobre la civilización inca.

## FINAL Y CONTINUACIÓN

**Capítulo I: El último mensaje** termina con el quipu auténtico entregado, la señal de la posta restaurada y la noticia histórica de la muerte de Atahualpa recibida por los mensajeros. La aventura de Wayra y el desvío local son ficción.

**Capítulo II: La sombra sobre Cusco**, si se realiza, seguiría a los relevistas que llevan el aviso hacia la sierra. Tendría que tratar los acontecimientos posteriores con investigación histórica propia, sin atribuir el derrumbe del Estado a un solo villano ficticio.

El segundo capítulo podría incorporar nuevas regiones, enemigos, personajes y decisiones que afecten el desarrollo de la historia.

## Reglas de juego para el prototipo

- En el pueblo, W o flecha arriba para avanzar y S o flecha abajo para retroceder. Espacio permite saltar, C permite agacharse y E se propone para hablar. A/D y las flechas laterales no desplazan al personaje. La cámara lateral muestra el avance y retroceso en pantalla con el encuadre fijo. En tercera persona se mantienen WASD o flechas, ratón, Espacio para saltar y C para agacharse. E para interactuar y Q para consumir son controles propuestos.
- Desde el nivel 3: 100 puntos; correr gasta 1,5/s y saltar 3. Cancha +20, ch’arki +45, agua +30; coca +10 y gasto al correr −20 % durante 20 s. Sin regeneración gratuita en refugios, controles o al esperar. Son valores ficticios de balance. No acumular bonificaciones.
- Las postas guardan el progreso y reponen recursos. Las caídas devuelven a un punto seguro con el mensaje y el inventario guardados. El recorrido obligatorio debe poder completarse sin consumibles.
- El pututu avisa en puntos señalados. Los quipus de misión se entregan junto con un recado oral. Los coleccionables desbloquean notas breves y los objetos de misión quedan identificados por separado.
- Las secciones de fauna, sigilo y persecución priorizan rutas de escape y peligros anticipables. Se reserva la escalada para puntos preparados, después de validar salto y controles.

## Orden de implementación

1. Construir una versión sencilla del pueblo con una pantalla lateral, la vivienda y la posta. Comprobar que el personaje conserve su aspecto y que W/S muevan a Wayra solo por el sendero y que el salto y la recuperación al agacharse funcionen bajo la viga.
2. Conectar la entrega del quipu con el prototipo del nivel 2 y probar el paso de cámara fija a tercera persona, incluidas las ayudas de control y la reaparición.
3. Añadir la historieta con narración, subtítulos y opción de omitir. Después probar el nivel 2 con el objetivo del relevo ausente.
4. Prototipar los demás niveles con geometría simple antes de invertir en decoración. Reutilizar postas, roca, vegetación y tramos de puente.

## Base histórica y fuentes

### Qué eran los chasquis

Eran mensajeros del Estado inca que transmitían información mediante relevos. Las crónicas describen noticias orales y transporte de quipus. No se debe atribuir a un solo corredor la distancia que cubría diariamente toda una cadena de mensajeros. [H3]

Un **chaskiwasi** era una estación de relevo; un **tambo** era una instalación de alojamiento y apoyo de la red vial. No construiremos todos como edificios idénticos ni trataremos los dos nombres como sinónimos. La separación entre puestos y su personal variaban. Las distancias indicadas por una crónica no son una regla universal. [H3, H4]

### Cuándo aparecieron y con qué inca

**No hay un año exacto de fundación ni un único inca fundador demostrado por las fuentes que verificamos.** No presentaremos como hecho que los inventó Inca Roca, Pachacútec u otro gobernante en una fecha precisa.

La red de caminos aprovechó antecedentes andinos y alcanzó gran expansión durante la consolidación del Tawantinsuyu, especialmente en el **siglo XV**, con continuidad en el **siglo XVI**. La cronología tradicional sitúa a **Pachacútec aproximadamente entre 1438 y 1471**; después gobernaron Túpac Inca Yupanqui y Huayna Cápac. Esto contextualiza la expansión, pero no demuestra quién creó el oficio de chasqui. Las investigaciones arqueológicas también cuestionan explicar toda la formación del Estado como obra de una sola persona. [H1, H2, H5]

Texto educativo recomendado: «En los siglos XV y XVI, una red de mensajeros por relevos mantenía comunicados los territorios del Tawantinsuyu».

- **[H1] UNESCO — Qhapaq Ñan, Andean Road System.** Antecedentes y expansión de la red: https://whc.unesco.org/en/list/1459/
- **[H2] Smithsonian, National Museum of the American Indian — Inka Road History Timeline.** Cronología educativa: https://americanindian.si.edu/nk360/inka-water/timeline/timeline
- **[H3] Inca Garcilaso de la Vega — Comentarios reales, primera parte, «Postas y correos, y los despachos que llevaban».** Crónica publicada en 1609 que requiere lectura crítica; edición alojada por el Museo Histórico Regional de Cusco: https://museogarcilaso.culturacusco.gob.pe/mediaelement/pdf/3-ComentariosReales.pdf
- **[H4] Consejo de Monumentos Nacionales de Chile — Qhapaq Ñan: el sistema vial andino y los incas en el norte de Chile.** Apartado sobre chasquis y correo: https://www.monumentos.gob.cl/sites/default/files/articles-55450_doc_pdf.pdf
- **[H5] University Press of Colorado — «The Inka Capital Cusco as the Model of an Imperial Cultural Landscape».** Formación estatal y revisión de atribuciones a Pachacútec: https://read.upcolorado.com/read/d0ed6e41-13e1-48ab-8647-13eb36ce32d7/section/f1b00e58-d5ff-4223-9b1b-1444bfd9c887
- **[H11] Smithsonian, National Museum of the American Indian — «El camino hacia la conquista».** Contexto de la guerra entre Atahualpa y Huáscar, encuentro y captura en 1532, muerte de Atahualpa en julio de 1533 y uso posterior del Qhapaq Ñan por los invasores: https://americanindian.si.edu/caminoinka/invasion/colonial-road.html
- **[H10] Smithsonian Folklife Festival — Q’eswachaka Bridge.** Tecnología y mantenimiento comunitario: https://festival.si.edu/2015/peru/traditional-knowledge/qeswachaka-bridge/smithsonian
