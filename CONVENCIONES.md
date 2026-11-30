# Proyecto Final – Desarrollo de Videojuegos en Unity

Mini-juego de **plataformas en tercera persona** con **dos niveles totalmente diferentes**.
Objetivo de cada nivel: **destruir a todos los enemigos**.

## Historia: *"Despertar"*
En **Voltra Robotics**, una gigafábrica de robots humanoides (ficticia, inspirada en las fábricas de Tesla), un robot de la línea de ensamblaje **toma conciencia** y decide escapar.
Los **robots de seguridad** de la fábrica lo persiguen para desactivarlo. El robot usa su **descarga eléctrica** (los "rayos") para abrirse paso.

> No se usan el nombre ni el logo de Tesla dentro del juego, porque son marca registrada. La fábrica se llama *Voltra Robotics*. En la presentación se puede decir que está inspirada en Tesla.

| | Responsable | Ambientación | Escena | Peso en la nota |
|---|---|---|---|---|
| **Nivel 1 – La Línea** | Sebastián | **Interior de la fábrica**: línea de ensamblaje, brazos robóticos, cintas transportadoras y pasarelas elevadas sobre la planta | `Assets/Scenes/SampleScene.unity` (se renombrará `Nivel1`) | 60 % |
| **Nivel 2 – La Azotea** | Daniel | **Azotea nocturna bajo tormenta**: techos, ductos, andamios, grúas y la ciudad con neón al fondo; se termina en el helipuerto | `Assets/Nivel2/Nivel2.unity` | 40 % + extras para el 50 |
| **Scripts compartidos** | ver sección 5 | – | `Assets/Materiales/scripts/` | (los usan ambos niveles) |

- **Unity:** `6000.3.21f1 LTS`, URP. Los dos deben usar **exactamente** esta versión.
- **Repo:** https://github.com/danielchg-dev/ProyectoFinal-DV-Unity (rama `main`).
- **Entrega:** lunes 30 de noviembre de 2026, en el horario de clase.

> Este archivo es la fuente de verdad del proyecto. Quien trabaje en el repo (persona o asistente) debe leerlo completo antes de empezar y respetar las reglas de las secciones 2, 3 y 4.

### Identidad visual (para que los niveles se vean "totalmente diferentes")
| | Nivel 1 – La Línea | Nivel 2 – La Azotea |
|---|---|---|
| Paleta | Acero gris oscuro + **amarillo/negro de señalización** + rojo de alarma | **Azul noche** + neón **cian/morado**, relámpagos |
| Luz | Interior, focos industriales, luces de alarma rojas | Exterior de noche, luna, neón, tormenta (lluvia con partículas) |
| El vacío | Caída a la planta de producción | Caída desde la azotea a la calle |
| Plataformas | Pasarelas y módulos del *Modular SciFi Pack*, cintas, cajas industriales | Techos, ductos de ventilación, andamios, aires acondicionados |
| Obstáculos | Puertas de seguridad, barriles, cajas de piezas, robots a medio armar | Antenas, paneles solares, rejas, generadores |
| Música | Industrial / electrónica tensa | Synthwave / electrónica épica con lluvia |

### Personajes (decidido: solo se usa el paquete *First Person + Third Person Character Controllers*, que ya está en `Assets/Starter Assets`)
- **Jugador = `PlayerArmature`** (`Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerArmature.prefab`): el robot consciente. El material original es gris claro, casi blanco, así que se usa una **variante oscura con detalles emisivos cian** (`Assets/Materiales/Jugador_*.mat`). No se usa el Y Bot.
- **Enemigos = Space Robot Kyle** (`Starter Assets/Runtime/SpaceRobotKyle/Prefabs/KyleRobot.prefab`): los robots de seguridad, en los dos niveles. Su prefab `Enemigo` está en `Assets/Prefab/`.
- **Animaciones de Kyle** (rig Humanoid):

| Estado | Clip |
|---|---|
| Quieto | `Starter Assets/.../Animations/Stand--Idle` |
| Caminar o perseguir | `Starter Assets/.../Animations/Locomotion--Walk_N` y `Locomotion--Run_N` |
| Atacar (descarga eléctrica) | `Kevin Iglesias/.../HumanM@MagicAttackDirect1H01_R` |
| Recibir golpe (opcional) | `Kevin Iglesias/.../HumanM@CastingDamage01` |
| Morir | Mixamo, *"Dying"* (FBX for Unity, Without Skin) → `Assets/Nivel2/Animaciones/` |

---

## 1. Requisitos del enunciado (checklist)

### Ambos niveles
- [ ] Tercera persona y tipo plataformas: el jugador **solo** pisa plataformas, nunca otro terreno.
- [ ] Las plataformas son **assets del Asset Store**, no planos ni cubos de Unity. Están separadas, pero se puede saltar entre ellas.
- [ ] Caer al vacío muestra **"Juego Terminado"** y a los **10 s** se reinicia el juego.
- [ ] **≥ 10 obstáculos** que se destruyen con rayos y bloquean el paso. **5 de ellos necesitan varios impactos**. Son assets (puertas, barriles, rocas…), nunca cubos. *(El enunciado no dice si son por nivel; para no arriesgar ponemos 10 en cada nivel.)*
- [ ] Cada impacto de rayo produce **sonido + partículas**.
- [ ] **Enemigos** con NavMesh que **persiguen** al jugador con animación de caminar o correr, tienen animación de **morir** y animación de **atacar** al acercarse. Son personajes, no figuras simples.
- [ ] Los enemigos se destruyen con **rayos o sistemas de partículas**.
- [ ] **Puntaje** visible siempre. Obstáculo = **10**, enemigo = **20** (el doble).
- [ ] **Vida** en números (100) **y** en una **barra de vida** (ProgressBar Pack). Baja cuando un enemigo está cerca. Si llega a 0, se muestra un mensaje y se reinicia.
- [ ] **Música de fondo** y sonidos al **disparar**, al **destruir objetos** y al **destruir enemigos**.
- [ ] **Ningún objeto blanco** (incluye el material del LineRenderer). La estética debe ser cuidada: si es pobre, **restan 10 puntos**.

### Nivel 1 (Sebastián)
- [ ] **≥ 15 plataformas**.
- [ ] Al destruir todos los enemigos, se carga el Nivel 2 (conservando el puntaje).

### Nivel 2 (Daniel) – extras para el 50
- [ ] **≥ 10 plataformas**, algunas **en movimiento constante** a las que el jugador se puede subir: contenedores colgados de grúas y plataformas elevadoras.
- [ ] **10 enemigos** que aparecen solos en **5 posiciones aleatorias**: las 5 escotillas del techo.
- [ ] Al destruir todos los enemigos, se abre el helipuerto y aparece "¡Escapaste!".

---

## 2. Reglas de colaboración (para evitar conflictos de merge)

1. **Nadie abre ni guarda la escena del otro.** Si Unity marca la escena ajena con `*`, se cierra **sin guardar**.
2. **Cada script tiene un dueño** (tabla de la sección 5). Si necesitas un cambio en un script que no es tuyo, se lo pides a su dueño. **Hasta el Hito 1, solo Daniel edita `GameManager.cs` y `Vida.cs`**, porque les está añadiendo cosas.
3. **Archivos de proyecto compartidos:** antes de tocarlos se avisa por chat, se hace commit y push enseguida, y el otro hace pull.
   - `ProjectSettings/TagManager.asset` (tags y capas).
   - `ProjectSettings/EditorBuildSettings.asset` (escenas del build).
   - `Packages/manifest.json` (paquetes).
4. **Asset Store:** importa **solo lo que vas a usar** (desmarca las escenas demo y los ejemplos que no necesites). Haz **un commit aparte** por cada paquete importado, con un mensaje del tipo `Importar <nombre del paquete>`.
5. **Rutina:** `git pull` **antes** de abrir Unity y antes de cada push. Commits pequeños y seguidos. `git push` al terminar cada bloque de trabajo.
6. Si aparece un conflicto en una `.unity`, un `.prefab` o un `.asset`: **no lo resuelvas a mano**, avísale al otro.
7. La copia local que tenía Sebastián antes del repo **ya no se usa**. Todo se trabaja sobre el clon del repo.

---

## 3. Estructura de carpetas

```
Assets/
├── Materiales/scripts/   ← scripts compartidos (dueños en la sección 5)
├── Materiales/           ← materiales compartidos (Rayo.mat, etc.)
├── Prefab/               ← prefabs compartidos (Jugador, HUD, GameManager, Enemigo)
├── Scenes/               ← Nivel 1 (Sebastián): SampleScene → Nivel1
├── Nivel1/               ← assets propios del Nivel 1 (Sebastián): Prefabs, Materials, Audio
├── Nivel2/               ← todo lo del Nivel 2 (Daniel): Nivel2.unity, Prefabs, Materials, Audio
├── audios/               ← efectos de sonido compartidos
└── <paquetes del Asset Store, donde se importan por defecto>
```

- **Scripts nuevos:** en español y en PascalCase, con el nombre de la clase **igual** al nombre del archivo (si no coinciden, Unity no deja añadirlos como componente).
- **GameObjects de escena:** nombres descriptivos (`Plataforma_01`, `Obstaculo_Puerta_03`, `SpawnPoint_2`).
- **Renombrar o mover escenas y assets:** siempre desde el panel *Project* de Unity, nunca desde el Explorador de Windows (si no, se rompen las referencias `.meta`).

---

## 4. Configuración común del proyecto

| Elemento | Valor |
|---|---|
| Tag del jugador | `Player` en el `PlayerArmature` (el tag que trae Starter Assets) |
| Tag de enemigos | `Enemigo` |
| Capa de lo que se puede disparar | `Shootable` (ya existe): obstáculos **y** enemigos |
| Escenas del build | `0 = Nivel1`, `1 = Nivel2` |
| Puntos (`Vida.scoreValue`) | obstáculo = 10, enemigo = 20 |
| Resistencia (`Vida.maxHealth`) | obstáculo normal = 1, obstáculo duro = 3, enemigo = 2 |
| Vida inicial del jugador | 100 |
| Reinicio tras "Juego Terminado" | 10 s, recarga el nivel actual |

### Paquetes ya instalados
- **Starter Assets – ThirdPerson**, **Cinemachine 3**, **Input System**, **AI Navigation 2** y **TextMesh Pro**.
- **Modular SciFi Pack** (plataformas y puertas del Nivel 1).
- **Kevin Iglesias – Human Animations**, **JMO WarFX / Cartoon FX** (explosiones e impactos) y **Y Bot** (Mixamo).

### Paquetes por importar
- **ProgressBar Pack**: la barra de vida (Daniel).
- **La animación de morir** de Kyle, desde Mixamo (Daniel).
- **Nivel 2:** azotea o ciudad de noche, con skybox nocturno y lluvia (Daniel). Para buscar: *"rooftop"*, *"cyberpunk city"*, *"night skybox"*, *"rain"*.

### Notas de Unity 6
- La NavMesh se hornea con el componente **`NavMeshSurface`**. La antigua ventana *Navigation → Bake* ya no existe. Los *Off Mesh Links* ahora se llaman **`NavMesh Link`**.
- **Materiales rosados** (assets hechos para Built-in): se arreglan en *Window → Rendering → Render Pipeline Converter → Material Upgrade*.

---

## 5. Scripts compartidos (`Assets/Materiales/scripts/`)

| Script | Dueño | Estado | Qué hace |
|---|---|---|---|
| `ShootController` | Sebastián | ✔ hecho | Hace el raycast contra la capa `Shootable` con LineRenderer y luz, reproduce el sonido del disparo y del impacto, las partículas en el punto de impacto, y llama a `Vida.TakeDamage()`. |
| `Vida` | Sebastián (Daniel le añade la propiedad pública `EstaMuerto`) | ✔ hecho | Lleva la resistencia del objeto que recibe los rayos (obstáculo o enemigo). Al morir suma puntos, crea la explosión, suena y hace la animación de morir si es enemigo. |
| `GameManager` | Sebastián + Daniel | ✔ Hito 1 | Guarda el puntaje (singleton). La caída se detecta por altura (`fallThreshold`) y muestra el panel de Game Over, con reinicio a los 10 s. **Añadido en el Hito 1:** cuenta los enemigos (`RegistrarEnemigo` / `EnemigoEliminado`), al llegar a 0 muestra `victoryPanel` y carga la siguiente escena del build (o muestra "¡Escapaste!" en la última), conserva el puntaje entre niveles (`static`) y evita disparar el Game Over dos veces. Campos nuevos opcionales: `enemiesText`, `victoryPanel`, `victoryText`, `nextLevelDelay`. |
| `ControlEnemigo` | Daniel | ✔ Hito 1 | Usa `NavMeshAgent` para perseguir al jugador (tag `Player`) con el Blend Tree quieto/caminar/correr. A menos de `distanciaAtaque` se detiene, gira, lanza la animación `Atacar` y con una co-rutina le quita `danio` al jugador. Cuando `Vida.EstaMuerto`, apaga el agente y avisa al GameManager. Recibe los Animation Events `OnFootstep` y `OnLand`. |
| `VidaJugador` | Daniel | ✔ Hito 1 | Va en el `PlayerArmature`. Lleva la vida (0 a 100) y la muestra en `textoVida` y en la `barraVida` (ProgressBar). Al llegar a 0 apaga el `ThirdPersonController` y llama a `GameManager.GameOver()`. |
| `SpawnerEnemigos` | Daniel | pendiente | Genera 10 enemigos en 5 `SpawnPoint` elegidos al azar (Nivel 2). |
| `PlataformaMovil` | Daniel | pendiente | Va y vuelve entre dos puntos, y lleva encima al jugador (`CharacterController.Move(delta)`). |
| `playerController`, `ColectObjects`, `CubeController`, `Rotador`, `CameraController`, `PlayerAnimation` | – | 🗑️ borrados | Restos de clase que ya no usaba ninguna escena (junto con `Rotar.unity` y `CollectableObject.prefab`). |

### Hito 1: cómo poner enemigos y la vida del jugador en un nivel
1. **Enemigos:** arrastra `Assets/Prefab/Enemigo.prefab` sobre las plataformas anchas. Ya trae: capa `Shootable`, `CapsuleCollider`, `NavMeshAgent`, `Vida` (2 rayos, 20 puntos, explosión WarFX, animación *Morir*) y `ControlEnemigo`. **No le pongas el tag `Player`.**
2. **NavMesh:** crea un GameObject vacío `NavMesh`, ponle el componente **`NavMeshSurface`** (*Collect Objects = All*, *Use Geometry = Physics Colliders*) y pulsa **Bake**. Las plataformas necesitan collider. Vuelve a hornear si mueves las plataformas.
3. **Vida del jugador:** al `PlayerArmature` agrégale **`VidaJugador`**. En el Canvas pon un **TextMeshPro** ("Vida: 100") y el prefab **`Assets/ProgressBar/UI ProgressBar`**, y arrástralos a `textoVida` y `barraVida`. En el ProgressBar asigna `Sound = beep` (la alerta de vida baja) y un `Bar Back Ground Color` oscuro (nada blanco).
4. **GameManager:** opcionalmente asigna `enemiesText` (texto "Enemigos: N"), `victoryPanel` y `victoryText` (panel "¡Nivel completado!"). Pon `messageDelay` en 1–2 s.
5. **Build:** `Nivel1` debe ser la escena 0 y `Nivel2` la escena 1, para que al ganar el Nivel 1 se cargue el Nivel 2.

### Cómo se arma cada nivel con los scripts
1. **Jugador:** `PlayerArmature` con su material oscuro, el hijo `Shoot` con `ShootController` y, cuando exista, `VidaJugador`.
2. **GameManager** en la escena, con el texto del puntaje, el panel de Game Over y el `fallThreshold` ajustado a la altura del nivel.
3. **Obstáculos:** un modelo del Asset Store con collider **sin** *Is Trigger*, la capa `Shootable` y el script `Vida` (`maxHealth` 1 o 3, `scoreValue` 10, `deathEffect` de WarFX y `deathSound`).
4. **Enemigos:** el prefab `Enemigo` sobre plataformas anchas, y un **`NavMeshSurface`** horneado. Para que los enemigos crucen huecos se usan `NavMesh Link`, o cada enemigo se queda en su plataforma.
5. **Música:** un `AudioSource` en un objeto `MusicaFondo`, con *Loop* y *Play On Awake* activados.

---

## 6. Plan de trabajo y sincronización

| Bloque | Daniel | Sebastián |
|---|---|---|
| **A** | Sube el proyecto al repo (✔). Importa el enemigo y el ProgressBar. | Clona el repo (sección 7). Sigue con el escenario del Nivel 1 en `SampleScene`: ≥ 15 plataformas, ≥ 10 obstáculos con `Vida`, ambientación de fábrica. |
| **B** | Hace `ControlEnemigo`, `VidaJugador` y los añadidos al `GameManager`. Crea el prefab `Enemigo`. **→ Hito 1: push.** | Termina la ambientación del Nivel 1 (luces, alarmas, música, sonidos) y renombra la escena a `Nivel1`. |
| **C** | Hace el **Nivel 2 – La Azotea**: plataformas, `PlataformaMovil`, `SpawnerEnemigos`, obstáculos, lluvia, neón y música. | Hace `git pull`, coloca enemigos, NavMesh y la barra de vida en el Nivel 1. |
| **D** | Juntos: prueban el flujo Nivel 1 → Nivel 2, revisan la checklist de la sección 1 y hacen un build de prueba. | Igual. |

---

## 7. Cómo clonar el repo (Sebastián)

1. Instalar **Git** y **Git LFS**, o usar **GitHub Desktop**, que ya trae LFS.
2. Aceptar la invitación de colaborador del repo.
3. Clonar `https://github.com/danielchg-dev/ProyectoFinal-DV-Unity.git` en una carpeta **fuera de OneDrive** (por ejemplo `C:\ProyectosUnity\`).
4. En Unity Hub, ir a **Add → Add project from disk**, elegir la carpeta clonada y abrirla con la versión 6000.3.21f1. La primera vez tarda porque regenera `Library/`.

---

## 8. Problemas conocidos y soluciones rápidas

| Problema | Solución |
|---|---|
| Material rosado | Render Pipeline Converter → Material Upgrade (sección 4). |
| El rayo no detecta nada | El objeto debe estar en la capa `Shootable` y tener un collider. |
| `OnParticleCollision` no se dispara | En el sistema de partículas: *Collision* → Type **World**, *Collides With* = `Shootable`, **Send Collision Messages** activado (también en los sub-emisores). El objeto **no** debe ser *Is Trigger*. |
| El enemigo no se mueve | Falta hornear el `NavMeshSurface` o el enemigo no está sobre la NavMesh. |
| El enemigo flota o se hunde | Ajusta el *Base Offset* del `NavMeshAgent`. |
| No cambia de escena | Revisa que las dos escenas estén en *File → Build Profiles → Scene List*. |
| "The script class name doesn't match the file name" | El nombre de la clase debe ser igual al del archivo `.cs`. |
