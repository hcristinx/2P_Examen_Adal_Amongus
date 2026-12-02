# Historial de prompts — Experiencia VR (Proyecto 3)

Registro de todos los prompts usados con herramientas de IA, incluidos los que no funcionaron.

| Campo | Qué se escribe |
|---|---|
| Fecha y herramienta | Cuándo y con qué IA se trabajó |
| Prompt | El texto exacto, copiado, no resumido |
| Respuesta | Resumen breve de lo que propuso la IA |
| Decisión | Qué se aceptó, modificó o rechazó, y por qué |
| Verificación | Cómo se comprobó |
| Lo que aprendí | Explicación con palabras propias |

---

# Historial de prompts — Experiencia VR (Proyecto 3)

Registro de todos los prompts usados con herramientas de IA, incluidos los que no funcionaron.

| Campo | Qué se escribe |
|---|---|
| Fecha y herramienta | Cuándo y con qué IA se trabajó |
| Prompt | El texto exacto, copiado, no resumido |
| Respuesta | Resumen breve de lo que propuso la IA |
| Decisión | Qué se aceptó, modificó o rechazó, y por qué |
| Verificación | Cómo se comprobó |
| Lo que aprendí | Explicación con palabras propias |

---

---

## 1. Optimización del nivel para VR (Leslie)

**Fecha y herramienta:** 25/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> Implementa eso y haz que la optimizacion sea real. 

**Respuesta:** Encontré cinco problemas de rendimiento: el HUD de munición se reescribe en cada cuadro, cada enemigo recalcula su ruta en cada cuadro, ningún objeto está marcado como estático, las sombras son costosas y no hay XR instalado. Ahora corrijo el código.

**Decisión:** Bien implementado. Lo dejaremos así.

**Verificación:** Aún se traba, la UI no se ve, estoy algo pequeño.

**Lo que aprendí:** Las luces dinámicas consumen muchos recursos. Render Mode de Multi-pass a Single Pass Instanced ayuda a optimizar la escena, pero aún no es suficiente. La UI en world space no funciona del todo en VR, se necesitará hacer algo más.

---

## 2. Enemigos con nuestro modelo y otro color (Leslie)

**Fecha y herramienta:** 25/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> El among us player es modelado por nosotros, los enemigos que son among us negros noi. Asi que haz que los enemigos sean tambien como el player pero de otro color por favor, que no sean rojos.

**Respuesta:** Encontró que el prefab del enemigo usa nuestro modelo, pero con el cuerpo rojo y dos piezas con un material negro del mapa descargado. Propuso materiales propios (azul para el base, morado y verde para las variantes) y crear las variantes Rápido y Resistente con distinta vida, velocidad y daño, con un Spawner que elige una al azar.

**Decisión:** Se aceptó.

**Verificación:** El script se aplicó sin errores: se crearon el enemigo base azul y las variantes Rápido (morado) y Resistente (verde), y el Spawner las tiene asignadas.

**Lo que aprendí:** Las variantes de un Prefab conservan las características del objeto original y permiten modificar únicamente ciertos atributos, como el color, la vida, la velocidad o el daño. Además, cualquier cambio realizado en el prefab principal se refleja automáticamente en sus variantes.


## 3. Optimización para VR y altura del jugador (Leslie)

**Fecha y herramienta:** 25/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> Claude, el nivel del proyecto de unity va muy lento, ayúdame a optimizarlo y encuentra lo que corra mal

**Respuesta:** Encontró cinco problemas que pesan en VR, donde todo se dibuja una vez por ojo: SSAO encendido en el renderer de PC (el que se usa con los lentes por Link), Depth Texture y Opaque Texture encendidos sin que nada los use, el mapa descargado sin marcar como estático, texturas de 2024×2024 para el visor, y el XR Origin con Tracking Origin Mode en Not Specified, que en Quest pone la cámara a una altura fija de 1.36 m en lugar de la estatura real. Apagó SSAO y las texturas extra, marcó el mapa como estático, bajó las texturas grandes a 1024 en Android y cambió el modo a Floor.

## 4. Optimización para el modelo de la espada (Cristina)

**Fecha y herramienta:** 26/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> Claude, la espada aun tiene muchos vértices, ayudame a hacerla más ligera con máximo 5000 vértices

**Respuesta:** Hay 9,700 vértices en Unity para 4,195 triángulos, porque el sombreado plano y las muchas islas de UV duplican los vértices. Lo corrijo con sombreado suave, menos islas y un poco menos de geometría en la hoja. Bajó a 5,695, pero todavía hay exceso, sobre todo en la hoja por las gomitas sueltas con sus propios bordes. Ahora le reduzco la geometría solo a la hoja. El modelo quedó en 4.571 vértices según el conteo de Unity (3.065 triángulos), unos 430 por debajo del límite y con el mismo aspecto. Voy a copiar la versión final al proyecto antes de ejecutar el script que arma la espada.

**Decisión:** Se aceptó.

**Verificación:**  No hecha aún. No tengo aquí los oculus, en la tarde después de clases lo revisaré.

**Lo que aprendí:** Hay que aprender a gestionar los recursos porque a pesar de que uno quiera que se vea super detallado, hay que optimizar para que pueda correrse sin problema

## 5. Optimización para el modelo de la espada (Zapata)

**Fecha y herramienta:** 27/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> Como hago que el HUD siga a la cabeza

**Respuesta:** 1. El Canvas debes pasarlo de Screen Space a World Space
Screen Space - Overlay: el Canvas se dibuja "pegado" a la pantalla del monitor. En VR no hay monitor, cada ojo tiene su propia imagen, así que Unity simplemente no lo dibuja. Por eso no veías nada.
World Space: el Canvas se vuelve un objeto más del mundo 3D, como un letrero colgado en el aire, y los lentes sí lo ven.
Al pasarlo a World Space hay que darle un tamaño en metros. Como un Canvas mide en píxeles, le puse 1280 × 720 píxeles con escala 0.001:


1280 px × 0.001 = 1.28 m de ancho
 720 px × 0.001 = 0.72 m de alto
Así el HUD se verá como una pantalla de 1.28 m flotando enfrente de ti.

2. Un script lo mantiene enfrente de tus ojos
Un letrero en World Space se queda quieto en el mapa, y si caminas lo dejas atrás. Un script lo mueve en cada cuadro.

a) Encontrar la cabeza. En VR, la cámara es tu cabeza, porque el visor la mueve. En Start():


cabeza = Camera.main.transform;
b) Calcular dónde debería estar el HUD. 1.5 m enfrente de hacia donde miras y un poquito abajo de los ojos:


Vector3 frente = cabeza.forward;
frente.y = 0f;          // solo la dirección horizontal
frente.Normalize();
return cabeza.position + frente * distancia + Vector3.up * altura;
El frente.y = 0 es para que, si miras al piso o al techo, el HUD no se vaya arriba o abajo contigo. Solo te sigue cuando giras a los lados.

c) Que te mire de frente. Hay que girarlo para que quede viendo en la dirección de la cámara hacia el letrero, porque si no se vería de lado o al revés:


Vector3 haciaFuera = transform.position - cabeza.position;
haciaFuera.y = 0f;
return Quaternion.LookRotation(haciaFuera);
d) Moverlo con suavidad, no de golpe. Si el HUD se pegara exacto a tu cabeza, cualquier movimiento chiquito lo haría temblar y marea. Por eso se usa Lerp y Slerp: en cada cuadro avanza solo una parte del camino hacia donde debería estar, y te alcanza en un instante:


float t = suavidad * Time.unscaledDeltaTime;
transform.position = Vector3.Lerp(transform.position, PuntoDeseado(), t);
transform.rotation = Quaternion.Slerp(transform.rotation, RotacionDeseada(), t);
El documento lo pide así: "un panel que sigue la cabeza con suavidad".

e) unscaledDeltaTime en lugar de deltaTime. Cuando pierdes, el GameManager pone Time.timeScale = 0 para pausar el juego. Con eso, Time.deltaTime vale 0 y el HUD se quedaría congelado donde estaba, quizá a tus espaldas. Time.unscaledDeltaTime ignora la pausa, así que el panel de derrota te sigue aunque el juego esté detenido.

f) LateUpdate() en lugar de Update(). LateUpdate corre después de que todo lo demás se movió en ese cuadro, incluida tu cabeza. Así el HUD usa la posición final y no la del cuadro anterior.

**Decisión:** Se implementó. 

**Verificación:**  Funcionó.

**Lo que aprendí:** Lerp y Slerp para que la pantalita alcance luego de dejar fija la cabeza, no durante todo el recorrido y la UI en LateUpdate.


## 6. Animaciones recarga y disparo (Cristina)

**Fecha y herramienta:** 01/12/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> como hago lo de los keyframes de la animacion de recarga? dame todas las instrucciones por fis

**Respuesta:** Antes de empezar
Baja lo último del repo: en la carpeta del proyecto, git pull (o "Fetch/Pull" en GitHub Desktop).
Sal de Play si estás en él.
Paso 1: un "Modelo" que se pueda mover
La espada se agarra con XR Grab, y el agarre controla la posición del objeto raíz Espada. Si animas la raíz, el agarre y la animación se pelean. Por eso se anima un hijo.

En Project, abre Assets/Prefab/Espada.prefab con doble clic (entras al modo Prefab).
En Hierarchy, clic derecho sobre Espada → Create Empty. Nómbralo Modelo.
En el Inspector de Modelo revisa que Position y Rotation estén en 0,0,0 y Scale en 1,1,1.
Arrastra dentro de Modelo estas piezas: Hoja, Hoja_Centro, Hoja_Centro2, Hoja_Centro3, Guarda, Guarda_Izq, Guarda_Der, Mango y Pomo.
No muevas Agarre, PuntoDisparo ni ContadorMunicion. Se quedan directo en Espada.
No le cambies el nombre a ninguna pieza.
Paso 2: crear las animaciones
En Project, crea la carpeta Assets/Animaciones (clic derecho → Create → Folder).
Abre la ventana Window → Animation → Animation (Ctrl + 6) y acomódala abajo.
En Hierarchy selecciona la raíz Espada (no Modelo). Así el Animator queda junto al script del arma, que es donde tiene que estar.
En la ventana Animation presiona Create y guarda como Assets/Animaciones/Espada_Reposo.anim. Unity crea solo el Animator Controller y le pone un Animator a la espada.
Reposo (la espada quieta)
Add Property → despliega Modelo → Transform → Rotation (clic en el +).
Ya aparecen dos keyframes en 0. No cambies nada.
Disparo (retroceso, dura 0.25 s)
Arriba a la izquierda de la ventana Animation, en el menú del clip (dice Espada_Reposo) → Create New Clip... → Assets/Animaciones/Espada_Disparo.anim.
Add Property → Modelo → Transform → Rotation, y otra vez para Position.
Presiona el botón rojo de grabar (Record). Lo que muevas se guarda como keyframe.
Pon los keyframes escribiendo el número de cuadro en la cajita junto a los botones de play:
Cuadro	Modelo Rotation X	Modelo Position Z
0	0	0
4	-20	-0.03
15	0	0
En cada cuadro, escribe el valor en el Inspector de Modelo y se crea el keyframe.
Dale Play en la ventana Animation para verla. Si la espada se va hacia el lado equivocado, usa 20 en lugar de -20.
Apaga el botón rojo.
Recarga (dura 1.5 s, igual que tiempoRecarga)
El pomo baja y regresa, como si fuera un cargador, mientras la espada da una vuelta. Así se anima una pieza separada, que es lo que pide la rúbrica.

Create New Clip... → Assets/Animaciones/Espada_Recarga.anim.
Add Property → Modelo → Transform → Rotation. Luego Add Property → Modelo → Pomo → Transform → Position.
Graba (botón rojo) estos keyframes:
Cuadro	Modelo Rotation Y	Pomo Position Y
0	0	(su valor original)
20	120	original − 0.08
40	240	original − 0.08
60	360	original
90	360	original
Para "original" fíjate en el valor de Position Y de Pomo en el cuadro 0 y réstale 0.08 en los cuadros 20 y 40.
Pon tres pasos en la rotación (120, 240, 360). Si pones 0 y 360 directo, Unity cree que es la misma posición y no gira.
El Animation Event (lo revisa la rúbrica):

Ve al cuadro 90, el último.
Presiona el botón Add Event, la banderita blanca junto a los números de cuadros. Aparece una marquita arriba de la línea de tiempo.
Deja la función vacía por ahora. Yo creo el método FinRecarga() y lo conecto. Ese evento es el que llena la munición al terminar la animación.
Que no se repitan
En Project, selecciona Espada_Disparo.anim y en el Inspector desmarca Loop Time. Haz lo mismo con Espada_Recarga.anim. Espada_Reposo puede quedarse con Loop.

Paso 3: el Animator (estados y triggers)
Abre Window → Animation → Animator, con Espada seleccionada.
Verás los tres estados. Espada_Reposo debe estar en naranja (el inicial). Si no, clic derecho → Set as Layer Default State.
En la pestaña Parameters, clic en + → Trigger, nómbralo Disparo. Otro + → Trigger, nómbralo Recarga. Escríbelos exactamente así, con mayúscula, porque el código los busca por nombre.
Transiciones (clic derecho en un estado → Make Transition → clic en el destino):
De → A	Condición	Has Exit Time	Transition Duration
Any State → Espada_Disparo	Disparo	❌ desmarcado	0
Espada_Disparo → Espada_Reposo	(ninguna)	✅ marcado, Exit Time 1	0
Any State → Espada_Recarga	Recarga	❌ desmarcado	0
Espada_Recarga → Espada_Reposo	(ninguna)	✅ marcado, Exit Time 1	0
Para editar una transición, haz clic en la flecha. Duration y Exit Time están en el Inspector, dentro de Settings.
En las dos transiciones que salen de Any State, desmarca Can Transition To Self.
Selecciona la raíz Espada y, en su componente Animator, revisa que Apply Root Motion esté desmarcado.
Paso 4: guardar y probar
Guarda el Prefab (Ctrl + S) y sal del modo Prefab con la flechita < de arriba de la Hierarchy.
Dale Play, selecciona la espada en la escena y, en la ventana Animator, haz clic en el trigger Disparo o Recarga para ver cada animación.

**Decisión:** Funcionó todo como lo explicó así que lo aceptamos.
**Verificación:**  No hecha aún. No tengo aquí los oculus, Less me los prestará más tarde, pero desde el play aquí sí funciona y se entiende la animacón.

**Lo que aprendí:** Como poner un event para posteriormente conectarlo a través de scrpits, maravillosoo

## 7. Canción de fondo y feedback sonoro de daño. (Cristina)

**Fecha y herramienta:** 02/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> Atravese la pared y me caí. Me ayduarías con eso por fis?

**Respuesta:** Ya quedó: no puedes atravesar las paredes y, si de todas formas te caes, regresas solo al punto de inicio. Lo probé en Play.

La causa: el modelo del escenario tiene huecos en el collider de las paredes, sobre todo del lado izquierdo del mapa y en la pared del fondo. Los encontré lanzando rayos desde todo el piso: en 107 direcciones salían del edificio sin chocar con nada. Afuera no hay piso, así que te caías.

Qué hice:

Límites invisibles. Un script revisó dónde hay piso y puso 170 colliders invisibles solo en la orilla que da hacia afuera. El objeto se llama LimitesInvisibles y está en la escena.
Están en la capa Ignore Raycast, así que no les pegan las balas ni el rayo de la UI.
Alrededor de mesas y muebles no pusieron nada.
Revisión: 0 fugas y 0 lugares de afuera a los que se pueda llegar.
Collider del jugador más ancho. Era de 0.1 m de radio, muy delgado para chocar bien con las paredes; ahora es de 0.2 m (en el prefab JugadorVR).
Red de seguridad. En GameManager.cs, si quedas más de 5 m abajo del punto de inicio, te regresa ahí (alturaCaida en el Inspector). Reutilicé el mismo código que mueve al jugador al reiniciar, que ahora está en el método RegresarAlInicio().
Resultado de la prueba:

Prueba	Resultado
Caminar 3 m hacia los lados	Avanza normal
Caminar directo al hueco de la pared del fondo	Se detiene en la pared (z = -6.99)
Simular una caída fuera del mapa	Regresa al inicio
Lo que no se puede bloquear: si caminas con tu cuerpo real (no con el joystick) y metes la cabeza en una pared, los lentes la atraviesan, porque nada detiene tu cuerpo físico. Pero ya no te puedes salir del mapa ni caer: el límite y la red de seguridad lo evitan. Para jugar lo ideal es quedarse en un lugar y moverse con el joystick.

Algo que noté: el punto de inicio está a 1.6 m de altura y el piso está a 1.03 m, así que parece que empiezas parado encima de la mesa del centro. Ya estaba así antes.

**Decisión:** Se aceptó.

**Verificación:**  Funcional.

**Lo que aprendí:** El "Streaming" hace que los archivos pesen menos al correr en Play.

## 8. Faltaban box colliders que aseguraban la zona. (Cristina)

**Fecha y herramienta:** 02/11/2026 · Claude (Claude Code, modelo Claude Opus 5.5)

**Prompt:**
> Ya quedó: no puedes atravesar las paredes y, si de todas formas te caes, regresas solo al punto de inicio. Lo probé en Play.

La causa: el modelo del escenario tiene huecos en el collider de las paredes, sobre todo del lado izquierdo del mapa y en la pared del fondo. Los encontré lanzando rayos desde todo el piso: en 107 direcciones salían del edificio sin chocar con nada. Afuera no hay piso, así que te caías.

Te lo explico por partes.

1. Lo que ves y lo que "toca" Unity son dos cosas distintas

Cada objeto puede tener dos partes:

El modelo (Mesh Renderer): lo que ves, la pared con su textura.
El collider: una forma invisible que Unity usa para saber con qué chocas. Tu jugador no choca con lo que ve, choca con el collider.
Normalmente coinciden, pero no siempre. En nuestra escena, el escenario (Esenario) es un modelo importado. La pared Parede tiene un MeshCollider hecho con su propia malla, y esa malla tiene partes donde no hay pared. Además, algunas piezas no tienen collider:

Janela, la ventana del fondo.
Parede.002 y Parede.003.
Los parches Cube (2) a Cube (6). Tienen escala negativa y Unity hasta avisaba en la consola que su collider podía quedar mal.
Entonces ahí ves una pared, pero para Unity no hay nada, y tu jugador pasaba de largo.

2. Cómo encontré dónde estaban los huecos

Imagina que te paras en un punto del piso con un láser y lo apuntas a tu alrededor, girando de 10 en 10 grados (36 direcciones):

Si el láser choca con algo, ahí hay pared (o una mesa): bien.
Si el láser sigue derecho 40 metros sin chocar con nada, salió del edificio, así que en esa dirección hay un hueco.
Eso hizo el script: repitió esa prueba desde puntos de todo el piso, separados un metro entre sí, y a tres alturas (rodilla, cintura y pecho). En Unity el "láser" es un Physics.Raycast, lo mismo que usa la espada para disparar.

3. Qué significa "107 direcciones"

Al juntar todos los resultados, hubo 107 combinaciones distintas de dirección y altura en las que el láser escapaba del edificio. La mayoría salían de la zona izquierda del mapa (más o menos x entre -14 y -6) y de la pared del fondo, que es donde está la ventana.

4. Por qué te caías

Afuera del edificio no hay piso. Al cruzar uno de esos huecos quedabas en el aire y la gravedad del XR Origin te jalaba hacia abajo sin fin.

5. Lo que hicimos

En lugar de arreglar la malla del modelo, pusimos paredes invisibles propias (LimitesInvisibles) justo en la orilla del piso, solo donde el piso da hacia afuera. Son cajas con BoxCollider y sin modelo: no se ven, pero chocas con ellas. Después repetí la prueba de los láseres y ya no escapó ninguno.

Si quieres verlas, selecciona LimitesInvisibles en la Hierarchy y en la vista Scene se dibujan como cajas verdes.

**Respuesta:** Ya están los dos sonidos y los probé en Play:

Música de fondo: el Among Us OST empieza solo al dar Play y se repite en loop.
Golpe: cada vez que un enemigo te baja vida suena el "oof" de Roblox.
Qué hice:

Golpe: en PlayerHealth.cs agregué el campo sonidoDanio y le asigné el "oof" en el prefab JugadorVR. Si el jugador no tiene un AudioSource, el script le agrega uno al iniciar, en 2D para que se oiga igual mires hacia donde mires.

Música: la escena tiene un objeto nuevo, MusicaFondo, con un AudioSource configurado en el Inspector:

Play On Awake y Loop activados
sonido 2D
volumen en 0.35, para que no tape los demás sonidos (súbelo ahí si la quieres más fuerte)
No necesitó código.

Importación: la canción dura 6 minutos, así que la puse en Streaming para que no ocupe tanta memoria en los lentes. El "oof" quedó en Decompress On Load para que suene sin retraso.

Al reiniciar la música no se corta, porque el reinicio no cambia de escena.

**Decisión:** Se aceptó.

**Verificación:**  Funcional.

**Lo que aprendí:** Box colliders pesa poco y es fundamental para hacer simular la colisión con obstáculos.

