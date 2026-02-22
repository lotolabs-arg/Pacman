# 👻 Pac-Man

Un clon completamente funcional de **Pac-Man** desarrollado como proyecto final de la materia **[Oficial - ES] -
Programación 3 - CSPR-231** en Jala University. Construido íntegramente en **C# con .NET 9**, siguiendo de forma
estricta el **patrón arquitectónico MVVM**, y renderizado mediante **Avalonia UI** — un framework de UI multiplataforma
entre de los requisitos base del proyecto.

---

## 📌 Objetivos del Proyecto

- Implementar el **patrón arquitectónico MVVM** como requisito estructural obligatorio, separando de manera limpia la
  lógica del juego (Modelo), el enlace de datos (ViewModel) y la interfaz gráfica (Vista).
- Diseñar y desarrollar un juego de Pac-Man completamente jugable con movimiento auténtico, sistema de puntuación y
  condiciones de victoria/derrota.
- Implementar **cuatro IAs individuales para los fantasmas** (Blinky, Pinky, Inky, Clyde), cada uno con su estrategia de
  seguimiento única.
- Aplicar **múltiples patrones de diseño** (State, Strategy, Observer, Command, Factory Method, Flyweight, Singleton) a
  lo largo de la base de código.
- Diseñar y construir un **motor de audio multihilo y de baja latencia** capaz de reproducir múltiples efectos de sonido
  simultáneos con el menor retardo perceptible.
- Persistir las puntuaciones de los jugadores en un archivo local y mostrar overlays de victoria/derrota.
- Gestionar toda la navegación y el control del juego exclusivamente mediante **pulsaciones únicas y discretas de
  teclado**.

---

## 🚀 Primeros Pasos

### Requisitos Previos

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- Sistema operativo compatible: Windows, Linux o macOS

### Ejecutar el Proyecto

```bash
# Clonar el repositorio
git clone https://github.com/lotolabs-arg/pacman.git
cd pacman

# Restaurar dependencias y ejecutar
dotnet run --project Pacman.csproj
```

O abrir `Pacman.sln` en **Visual Studio**, **JetBrains Rider** o **VS Code** y presionar `F5`.

---

## 🎮 Controles

Toda la navegación y el juego se gestionan exclusivamente mediante **eventos de pulsación única y discreta de teclado**.
No existe detección de tecla mantenida — cada acción responde a un toque individual de tecla.

| Tecla             | Acción                                   |
|-------------------|------------------------------------------|
| `W` / `↑`         | Mover hacia arriba / Navegar menú arriba |
| `A` / `←`         | Mover hacia la izquierda / (reservado)   |
| `S` / `↓`         | Mover hacia abajo / Navegar menú abajo   |
| `D` / `→`         | Mover hacia la derecha / (reservado)     |
| `SPACE` / `ENTER` | Confirmar / Interactuar                  |
| `ESC`             | Pausar juego / Regresar                  |
| `M`               | Activar/Desactivar mute                  |

---

## ✨ Funcionalidades

> La mayoría de las siguientes funcionalidades son **requisitos obligatorios** para aprobar la materia. Un subconjunto
> representa decisiones técnicas opcionales tomadas para llevar el proyecto más allá de los requisitos base.

### 🗺️ Gameplay Clásico de Pac-Man

Una recreación fiel del juego arcade original utilizando un mapa definido por un layout de texto (`GameMap.cs`). El
tablero se parsea completamente en tiempo de ejecución mediante el `BoardFactory`, que convierte símbolos de caracteres
en objetos C# fuertemente tipados (`Wall`, `Pellet`, `SuperPellet`, `GhostGate`, `Player`, `Ghost`).

### 👾 Cuatro IAs de Fantasmas con Estrategias Individuales *(Obligatorio)*

Cada fantasma posee su propia lógica de IA distinta implementada como una `IMovementStrategy` dedicada:

- **Blinky** (`BlinkyMovementAI`) — Persigue directamente la posición actual de Pac-Man.
- **Pinky** (`PinkyMovementAI`) — Apunta 4 casillas adelante de la dirección actual de Pac-Man para tenderle una
  emboscada.
- **Inky** (`InkyMovementAI`) — Utiliza un cálculo vectorial compuesto que combina la posición de Blinky y la dirección
  de desplazamiento de Pac-Man.
- **Clyde** (`ClydeMovementAI`) — Alterna entre perseguir y retroceder en función de su proximidad a Pac-Man.

### 👻 Máquina de Estados de Fantasmas *(Obligatorio)*

Los fantasmas operan con una máquina de estados de tres fases (`IGhostState`):

- **NormalState** — Delega el movimiento a la `IMovementStrategy` asignada al fantasma.
- **FrightenedState** — Activado al consumir un Super Pellet; los fantasmas se vuelven azules y se mueven aleatoriamente
  durante una duración fija (50 ticks), revirtiendo automáticamente al terminar.
- **EatenState** — Activado cuando un fantasma asustado es consumido; el fantasma (renderizado solo como ojos) navega
  directamente de vuelta a la casa de spawn y revierte a `NormalState`.

### 🍒 Sistema de Frutas con Disparadores Basados en Puntuación *(Obligatorio)*

- **Cereza** — Aparece cada 1.000 puntos. Al comerla, otorga una vida extra (hasta 3) y condicionalmente reaparece todos
  los pellets básicos si la puntuación módulo 10.000 se sitúa entre 7.000 y 9.000.
- **Manzana** — Aparece cada 3.000 puntos. Al comerla, reaparece todos los Super Pellets y condicionalmente restaura las
  3 vidas completas si la puntuación satisface una fórmula de divisibilidad específica que requiere que la unidad de centena del puntaje, sea divisible en 3
- Las frutas aparecen en una celda vacía aleatoria, excluyendo explícitamente el área de la casa de los fantasmas.

### ❤️ Sistema de Vidas y Manejo de Muerte *(Obligatorio)*

Los jugadores comienzan con 3 vidas. Al morir, todos los fantasmas se reinician a sus posiciones iniciales, el loop de
audio de consumir pellets se detiene, y los estados de los fantasmas se normalizan — todo antes de que comience la
siguiente vida.

### 🏆 Condiciones de Victoria y Derrota *(Obligatorio)*

- **Victoria** — Disparada cuando el tablero no contiene ninguna instancia restante de `Pellet` o `SuperPellet`. Muestra
  un overlay "YOU WIN!".
- **Derrota** — Disparada cuando se agotan las 3 vidas. Muestra un overlay "GAME OVER".

### 💾 Persistencia de Puntuación *(Obligatorio)*

Al terminar el juego, el jugador puede ingresar un pseudónimo/iniciales de 1 a 5 caracteres. La puntuación se anexa a un
archivo `scores.txt` en el directorio del ejecutable de la aplicación mediante `ScoreManager`.

### ⏸️ Sistema de Pausa *(Obligatorio)*

Presionar `ESC` durante el gameplay alterna el estado de pausa del juego (`GameContext.TogglePause()`). Presionar
`SPACE` o `ENTER` mientras está pausado regresa al menú principal.

### 🔇 Toggle Global de Mute *(Obligatorio)*

Presionar `M` en la vista Settings alterna el estado global de silencio mediante `GameSettings.ToggleMuted()`, que
difunde a todos los suscriptores — incluyendo el `AudioContext` — deteniendo inmediatamente todo el audio activo y en
cola. La pantalla de ajustes muestra el estado actual de forma dinámica.

### 🎨 Sistema de Animación de Sprites *(Mejora Opcional)*

- **Pac-Man** tiene una animación de mordida direccional (ciclo de 3 fotogramas) que cambia las carpetas de sprites
  según la dirección de movimiento actual (`pacman-up`, `pacman-down`, `pacman-left`, `pacman-right`).
- **Los fantasmas** cambian dinámicamente entre sprites direccionales (`blinky-up.png`, etc.), un sprite azul asustado (
  `blue_ghost.png`) y sprites de ojos que indican la dirección cuando son comidos.

### 🖼️ Caché de Assets de Imagen *(Mejora Opcional)*

`ImageHelper` provee un `Dictionary<string, Bitmap>` estático en memoria. Cada imagen se carga desde el disco
exactamente una vez y se reutiliza en cada solicitud posterior, evitando E/S redundante en un ciclo de renderizado de
150ms.

### 🖥️ Menú Principal Animado *(Mejora Opcional)*

El menú principal presenta dos animaciones de UI impulsadas por `DispatcherTimer` independientes del game loop: un
toggle de texto "INSERT COIN" / "START GAME" con parpadeo de 1 segundo, y un efecto de pulso de color/escala de 400ms
sobre un elemento del menú. Un overlay visual de teclado (reflejado en `MainWindowViewModel`) resalta las teclas activas
en tiempo real.

### 🎬 Movimiento Suave de Entidades *(Mejora Opcional)*

Las actualizaciones de posición de las entidades se impulsan mediante la `DoubleTransition` de Avalonia (150ms
`LinearEasing`) aplicada a `Canvas.Left` y `Canvas.Top`, produciendo movimiento interpolado y fluido entre ticks del
grid en lugar de saltos bruscos.

### ↩️ Mecánica de Reaparición de Pellets *(Mejora Opcional)*

Consumir ítems de fruta específicos bajo condiciones de puntuación desencadena una reaparición completa de todos los
Pellets o todos los Super Pellets mediante `RespawnFood<T>()`, que cruza referencias con un tablero de referencia nuevo
construido desde el `GameMap.Layout` original.

---

## 🏗️ Arquitectura y Estructura del Proyecto

El proyecto se adhiere estrictamente al patrón **MVVM (Modelo-Vista-ViewModel)**, un requisito obligatorio de la
materia. Cada capa tiene una responsabilidad claramente definida y aislada.

```
Pacman/
├── Factories/
│   └── BoardFactory.cs          # Factory Method: parsea GameMap → Cell[,]
├── Helpers/
│   └── ImageHelper.cs           # Caché en memoria de assets de imagen
├── Models/
│   ├── Board/
│   │   ├── GameMap.cs           # Definición estática del mapa por texto
│   │   └── Cells/
│   │       ├── Cell.cs          # Celda base abstracta
│   │       ├── Empty.cs
│   │       ├── Wall.cs
│   │       ├── GhostGate.cs
│   │       ├── Entities/
│   │       │   ├── Entity.cs
│   │       │   ├── Player.cs    # Movimiento del jugador, vidas, eventos de muerte
│   │       │   └── Ghosts/
│   │       │       ├── Ghost.cs
│   │       │       └── Ghosts_AI/
│   │       │           ├── BaseAI.cs
│   │       │           ├── BlinkyMovementAI.cs
│   │       │           ├── PinkyMovementAI.cs
│   │       │           ├── InkyMovementAI.cs
│   │       │           └── ClydeMovementAI.cs
│   │       └── Food/
│   │           ├── Food.cs      # Consumible abstracto (orientado a eventos)
│   │           ├── Pellet.cs    # 10 pts
│   │           ├── SuperPellet.cs # 50 pts + activa modo asustado
│   │           ├── Cherry.cs   # Vida + reaparición de pellets
│   │           └── Apple.cs    # Reaparición de super pellets + restauración de vidas
│   ├── Core/
│   │   ├── GameContext.cs       # Motor central del juego (fuente única de verdad)
│   │   └── GameSettings.cs     # Configuración global estática (mute, eventos)
│   └── Enums/
│       ├── AppState.cs          # Menu | Playing | GameOver | Settings
│       ├── Direction.cs         # None | Up | Down | Left | Right
│       └── MenuIndex.cs         # Start | Settings | Exit
├── Services/
│   ├── AudioService.cs          # Fachada pública sobre AudioContext
│   ├── KeyboardInputService.cs  # Mapeo Tecla → string normalizado
│   ├── ScoreManager.cs          # Persistencia de puntuaciones en archivo
│   └── Audio/
│       ├── AudioAssetCache.cs   # Flyweight: copias físicas aisladas por hilo
│       ├── AudioContext.cs      # Motor singleton de audio (State+Command+Observer)
│       ├── Commands/
│       │   ├── IAudioCommand.cs
│       │   └── AudioCommands.cs # PlaySfxCommand
│       ├── Observer/
│       │   ├── AudioEvents.cs   # Constantes de eventos fuertemente tipadas
│       │   ├── IAudioEventPublisher.cs
│       │   ├── IAudioEventObserver.cs
│       │   └── GameAudioObserver.cs
│       └── States/
│           ├── IAudioState.cs
│           ├── MenuAudioState.cs
│           ├── PlayingAudioState.cs
│           ├── PowerUpAudioState.cs
│           └── DeathAudioState.cs
├── Strategies/
│   ├── IMovementStrategy.cs
│   └── GhostsStates/
│       ├── IGhostState.cs
│       ├── NormalState.cs
│       ├── FrightenedState.cs
│       └── EatenState.cs
├── ViewModels/
│   ├── MainWindowViewModel.cs   # Orquestador raíz, navegación, enrutamiento de teclas
│   ├── MenuViewModel.cs         # Estado del menú + animaciones + audio
│   ├── GameViewModel.cs         # Proyección visual del GameContext
│   ├── GridItemViewModel.cs     # Celda/entidad renderable individual
│   ├── SettingsViewModel.cs     # Toggle de mute + navegación de regreso
│   └── GameOverViewModel.cs     # Guardar puntuación + overlay victoria/derrota
└── Views/
    ├── MainWindow.axaml(.cs)    # Ventana raíz + manejador global de teclas
    ├── MenuView.axaml(.cs)      # UI del menú + sincronización de animaciones
    ├── GameView.axaml(.cs)      # Pantalla de juego (tablero + HUD + overlays)
    ├── BoardView.axaml(.cs)     # Canvas ItemsControl para todos los sprites
    ├── InGameMenuView.axaml(.cs)
    ├── KeyboardVisualsView.axaml(.cs)
    ├── GameOverView.axaml(.cs)  # Overlay Victoria/Derrota + input de iniciales
    └── SettingsView.axaml(.cs)  # Referencia de controles + toggle de mute
```

### Interacción entre Capas MVVM

```
┌──────────────────────────────────────────────────────────────┐
│                 VISTAS (Avalonia AXAML)                       │
│  Reciben eventos de teclado → enrutan a ViewModel.HandleInput │
│  Se enlazan a ObservableProperties via bindings XAML compilados│
└─────────────────────────────┬────────────────────────────────┘
                              │ Data Binding (INotifyPropertyChanged)
                              │ Eventos de Teclado (OnKeyDown → HandleInput)
┌─────────────────────────────▼────────────────────────────────┐
│                   VIEWMODELS (C#)                             │
│  Traducen strings de input → llamadas al modelo              │
│  Se suscriben a eventos del modelo → actualizan colecciones  │
│  Impulsan game loop y animaciones de UI con DispatcherTimer  │
└─────────────────────────────┬────────────────────────────────┘
                              │ Llamadas directas a métodos
                              │ Eventos C# (delegados Action)
┌─────────────────────────────▼────────────────────────────────┐
│                     MODELOS (C#)                              │
│  GameContext: lógica pura del juego, cero dependencia de UI  │
│  Entidades: jerarquía Player, Ghost, Food                    │
│  Servicios: AudioContext, ScoreManager                       │
└──────────────────────────────────────────────────────────────┘
```

---

## 🔑 Sistema de Input de Teclado

Un requisito técnico fundamental de este proyecto es que **todo el input se maneja mediante eventos de pulsación única y
discreta de tecla** — no mediante detección de tecla mantenida. Este diseño fue aplicado tanto arquitectónicamente como
a nivel de framework.

`KeyboardInputService` proporciona un mapper estático centralizado que convierte los valores del enum `Key` de Avalonia
en strings normalizados (`"UP"`, `"ESC"`, `"Mute"`). Cada Vista gestiona `OnKeyDown` de forma independiente, mapea la
tecla y llama al método `HandleInput()` de su ViewModel. El ViewModel entonces actúa sobre el string normalizado —
dirigiendo a Pac-Man, navegando menús o alternando el audio — sin ningún conocimiento de la tecla de hardware
subyacente.

`MainWindowViewModel.UpdateKeyState()` mantiene adicionalmente un conjunto de propiedades observables booleanas
`IsXPressed` que impulsan la animación del overlay de teclado en tiempo real visible en la UI.

---

## 🔊 Sistema de Audio — Análisis en Profundidad

El sistema de audio es uno de los componentes arquitectónicamente más significativos de este proyecto. Fue diseñado
desde cero para resolver un desafío técnico crítico: **reproducir múltiples archivos de audio de forma simultánea y
continua sin latencia perceptible**.

### El Problema: MCI de Windows y la Concurrencia

La biblioteca de audio subyacente (`NetCoreAudio`) utiliza la **Media Control Interface (MCI)** de Windows por debajo.
MCI es inherentemente secuencial — si dos hilos intentan reproducir audio a través de la misma instancia de `Player` al
mismo tiempo, una llamada bloquea, se descarta o provoca una `IOException` por bloqueo de archivo. En un juego como
Pac-Man, donde los sonidos se superponen constantemente (loop de comer pellets + SFX de fantasma comido + jingle de
inicio simultáneamente), esto es un problema bloqueante.

Una implementación naive — llamar a `player.Play()` una vez por pellet consumido, en cada tick de 150ms del game loop —
produjo severo stuttering de audio y condiciones de carrera en el prototipado temprano.

### Por Qué se Integró Inteligencia Artificial en el Diseño del Sistema de Audio

Resolver este problema de audio multihilo requirió investigar patrones de concurrencia avanzados y su comportamiento
específico bajo las restricciones de MCI de Windows. Se consultó un modelo de Inteligencia Artificial (Claude, de
Anthropic) durante la fase de diseño para asistir en la identificación de la causa raíz del comportamiento de bloqueo de
MCI, la selección de patrones apropiados (pool de hilos Producer-Consumer, aislamiento de archivos Flyweight, máquina de
estados), y la validación de las decisiones arquitectónicas antes de la implementación. El objetivo fue singular: **eliminar la latencia de audio perceptible cuando múltiples sonidos deben reproducirse de forma concurrente y continua**. La arquitectura final descrita a continuación es el resultado de ese proceso de diseño asistido por IA.

### Visión General de la Arquitectura

El sistema de audio está construido alrededor de `AudioContext`, un **Singleton** que combina tres patrones de diseño en
un pipeline unificado:

```
Evento del Juego (ej. Fantasma Comido)
        │
        ▼
 AudioService.PlaySfx()   ← Fachada pública
        │
        ▼
 AudioContext.Dispatch()  ← Enruta a través del IAudioState activo
        │
        ▼
 IAudioState.HandlePlayRequest()   ← El estado decide: encolar o suprimir
        │
        ▼
 ConcurrentQueue<(IAudioCommand, string)>   ← Lado productor thread-safe
        │
        ▼
 Pool de Hilos SFX Worker [0..7]   ← 8 hilos background, cada uno con su Player
        │
        ▼
 AudioAssetCache.ResolveThreadPath()  ← Copia de archivo aislada por hilo (Flyweight)
        │
        ▼
 NetCoreAudio.Player.Play(rutaAislada)  ← Sin conflictos de bloqueo de archivo
```

### Desglose de Componentes

**`AudioContext` (Singleton + State + Command + Observer)**
El motor central. Aprovisiona exactamente **8 hilos worker SFX independientes**, cada uno con su propia instancia
dedicada de `NetCoreAudio.Player` y su propio directorio dedicado de archivos de audio. Una `ConcurrentQueue` actúa como
puente thread-safe entre la lógica del juego (productor) y los hilos worker (consumidores). Adicionalmente, dos
instancias `Player` completamente separadas gestionan el **loop de BGM** y el **loop de comer pellets** de forma
independiente, asegurando que nunca compitan con la reproducción de SFX.

**`AudioAssetCache` (Flyweight)**
En la inicialización, esta clase copia físicamente todos los assets de audio desde el directorio fuente `Assets/sounds/`
hacia la carpeta temporal del sistema (`%TEMP%/PacmanAudioIsolated/`), creando un subdirectorio por hilo worker (
`Thread_0/`, `Thread_1/`, ... `Thread_7/`) más un directorio dedicado `BGM/`. Como cada hilo accede exclusivamente a su
propia copia física del archivo, MCI de Windows nunca encuentra un conflicto de bloqueo de archivo entre solicitudes de
reproducción concurrentes. Los archivos ya presentes en la caché se omiten en lugar de sobrescribirse, previniendo
`IOException` de archivos bloqueados por una sesión anterior de la aplicación.

**`IAudioState` / Máquina de Estados**
El contexto de audio transiciona entre cuatro estados según la fase del juego:

| Estado              | Disparador                      | Comportamiento                                                                                       |
|---------------------|---------------------------------|------------------------------------------------------------------------------------------------------|
| `MenuAudioState`    | Inicio de app / Regreso al menú | Inicia loop de BGM (pista aleatoria de 5 variantes)                                                  |
| `PlayingAudioState` | Inicia el juego                 | Pasa todos los SFX; el caller controla el jingle de inicio                                           |
| `DeathAudioState`   | El jugador muere                | Limpia la cola SFX, espera 150ms, reproduce sonido de muerte, regresa automáticamente a PlayingState |
| `PowerUpAudioState` | Se consume Super Pellet         | Pasa todos los SFX (separado para extensión futura de comportamiento)                                |

**`IAudioCommand` / Patrón Command**
Todas las operaciones de reproducción se encapsulan como implementaciones de `IAudioCommand` (`PlaySfxCommand`). Los
comandos se encolan como objetos en la `ConcurrentQueue` y son ejecutados por el hilo worker que los desencola primero.
Esto desacopla completamente la lógica del juego de la infraestructura de reproducción física.

**`IAudioEventObserver` / Patrón Observer**
`GameAudioObserver` se suscribe al `AudioContext` y reacciona a strings normalizados de eventos del juego (constantes de
`AudioEvents`): `SuperPelletEaten`, `GhostEaten`, `FruitEaten`, `FruitEatenExtra`, `PlayerDied`, `GameOver`. Esto
conecta la capa de lógica del juego con la capa de audio sin que ninguna conozca los internos de la otra.

**Loop de Racha de Pellets (Canal Dedicado)**
El audio de los pellets intencionalmente *no* se gestiona mediante el pipeline Observer. En su lugar, `GameContext`
dispara `OnPelletStreakStarted` cuando se consume el primer pellet de una racha, y `OnPelletStreakEnded` tras un timeout
de inactividad de 400ms. `AudioContext` responde iniciando/deteniendo un loop continuo aleatorio (`eat-pellet-0.wav` /
`eat-pellet-1.wav`) en el `_pelletLoopPlayer` dedicado — completamente aislado de los workers SFX. Esto evita que el
tick de 150ms del juego dispare 10+ llamadas `Play()` por segundo, lo que saturaria MCI independientemente del
threading.

**Seguridad del Mute (Multicapa)**
El mute se verifica en el punto de reproducción real en los tres caminos de audio (workers SFX, loop BGM, loop pellets),
no solo en el punto de despacho de entrada. Esto evita que los sonidos que ya estaban en vuelo o en medio de una pista
eludan un mute que se activó después de que fueron encolados.

---

## 📦 Dependencias

| Paquete                  | Versión | Propósito                                                       |
|--------------------------|---------|-----------------------------------------------------------------|
| `Avalonia`               | 11.3.10 | Framework de UI multiplataforma                                 |
| `Avalonia.Desktop`       | 11.3.10 | Runtime de escritorio                                           |
| `Avalonia.Themes.Fluent` | 11.3.10 | Tema Fluent UI                                                  |
| `Avalonia.Fonts.Inter`   | 11.3.10 | Paquete de fuentes Inter                                        |
| `Avalonia.Diagnostics`   | 11.3.10 | Herramientas de debug (excluidas de Release)                    |
| `CommunityToolkit.Mvvm`  | 8.2.1   | ObservableObject y RelayCommand generados por source generators |
| `NetCoreAudio`           | 2.0.1   | Reproducción de audio multiplataforma                           |

---

## 🧩 Patrones de Diseño Aplicados

| Patrón                | Dónde se Aplica                                        |
|-----------------------|--------------------------------------------------------|
| **MVVM**              | Arquitectura completa de la aplicación (obligatorio)   |
| **Factory Method**    | `BoardFactory.CreateBoard()` → `Cell[,]`               |
| **Singleton**         | `AudioContext.Instance`                                |
| **State** (Fantasma)  | `IGhostState`: Normal, Frightened, Eaten               |
| **State** (Audio)     | `IAudioState`: Menu, Playing, Death, PowerUp           |
| **Strategy**          | `IMovementStrategy`: IAs de Blinky, Pinky, Inky, Clyde |
| **Observer**          | `IAudioEventPublisher` / `IAudioEventObserver`         |
| **Command**           | `IAudioCommand` / `PlaySfxCommand`                     |
| **Flyweight**         | `AudioAssetCache` — aislamiento de archivos por hilo   |
| **Facade**            | `AudioService` sobre `AudioContext`                    |
| **Producer-Consumer** | `ConcurrentQueue` + pool de hilos worker SFX           |

---

## 🧑‍💻 Autor

Proyecto desarrollado en **Jala University | [Oficial - ES] - Programación 3**
por:

- **Toloza Leonel Alejandro** (Cohorte 5 _T1/2025_ — Argentina) \
  ID de Estudiante: `STU-953.ARG-C5` \
  Email Institucional: `Leonel.Toloza0125@jala.university`

Instructores:

- Profesor: *Juan Zaldumbide*
- Practicante: *Javier Mercado*
