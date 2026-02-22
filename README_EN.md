# 👻 Pac-Man

A fully functional **Pac-Man** clone developed as the final project for **[Official - ES] - Programación 3 - CSPR-231**
at Jala University. Built entirely in **C# with .NET 9**, following a strict **MVVM architectural pattern**, and
rendered through **Avalonia UI** — a cross-platform UI framework chosen as an mandatory base project requirement.

---

## 📌 Project Objectives

- Implement the **MVVM architectural pattern** as a strict structural requirement, cleanly separating game logic (
  Model), view binding (ViewModel), and UI rendering (View).
- Design and develop a fully playable Pac-Man game with authentic movement, scoring, and win/loss conditions.
- Implement **four individual ghost AIs** (Blinky, Pinky, Inky, Clyde) each with their own unique targeting strategy.
- Apply **multiple design patterns** (State, Strategy, Observer, Command, Factory Method, Flyweight, Singleton)
  throughout the codebase.
- Architect and build a **multi-threaded, low-latency audio engine** capable of playing multiple concurrent sound
  effects with the minimum perceptible delay.
- Persist player scores to a local file and display win/loss overlays.
- Handle all navigation and gameplay input exclusively via **single key-press events**.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- A compatible OS: Windows, Linux, or macOS

### Running the Project

```bash
# Clone the repository
git clone https://github.com/lotolabs-arg/pacman.git
cd pacman

# Restore dependencies and run
dotnet run --project Pacman.csproj
```

Or open `Pacman.sln` in **Visual Studio**, **JetBrains Rider**, or **VS Code** and press `F5`.

---

## 🎮 Controls

All navigation and gameplay are handled exclusively through **discrete single key-press events**. There is no key-hold
detection — every action responds to an individual key tap.

| Key               | Action                         |
|-------------------|--------------------------------|
| `W` / `↑`         | Move Up / Navigate Menu Up     |
| `A` / `←`         | Move Left / (reserved)         |
| `S` / `↓`         | Move Down / Navigate Menu Down |
| `D` / `→`         | Move Right / (reserved)        |
| `SPACE` / `ENTER` | Confirm / Interact             |
| `ESC`             | Pause Game / Go Back           |
| `M`               | Toggle Mute                    |

---

## ✨ Features

> Most of the following features were **mandatory requirements** to pass the subject. A subset of them represent
> optional technical decisions made to push the project beyond the baseline expectations.

### 🗺️ Classic Pac-Man Gameplay

A faithful recreation of the original arcade game using a text-layout-defined map (`GameMap.cs`). The board is fully
parsed at runtime by the `BoardFactory`, which converts character symbols into strongly typed C# objects (`Wall`,
`Pellet`, `SuperPellet`, `GhostGate`, `Player`, `Ghost`).

### 👾 Four Ghost AIs with Individual Strategies *(Required)*

Each ghost has its own distinct AI logic implemented as a dedicated `IMovementStrategy`:

- **Blinky** (`BlinkyMovementAI`) — Directly pursues Pac-Man's current position.
- **Pinky** (`PinkyMovementAI`) — Aims 4 tiles ahead of Pac-Man's current direction to ambush.
- **Inky** (`InkyMovementAI`) — Uses a compound vector calculation combining Blinky's position and Pac-Man's facing
  direction.
- **Clyde** (`ClydeMovementAI`) — Alternates between chasing and retreating based on proximity to Pac-Man.

### 👻 Ghost State Machine

Ghosts operate on a three-state behavioral machine (`IGhostState`):

- **NormalState** — Delegates movement to the ghost's assigned `IMovementStrategy`.
- **FrightenedState** — Activated by Super Pellet consumption; ghosts turn blue and move randomly for a fixed duration (
  50 ticks), then automatically revert.
- **EatenState** — Activated when a frightened ghost is consumed; the ghost (rendered as eyes only) navigates directly
  back to the spawn house, then reverts to `NormalState`.

### 🍒 Fruit System with Score-Based Triggers *(Required)*

- **Cherry** — Spawns every 1,000 points. When eaten, grants an extra life (up to 3) and conditionally respawns all
  basic pellets if the score modulo sits between 7,000 and 9,000 or 17,000 and 19,000 or 27.000 and 29,000, etc.
- **Apple** — It appears every 3000 points. When consumed, it regenerates all Super Pills and conditionally restores
  3 lives if the hundreds digit of this score is divisible by 3.
- Fruits spawn in a random empty cell, explicitly excluding the ghost house area.

### ❤️ Life System & Death Handling *(Required)*

Players start with 3 lives. On death, all ghosts are reset to their starting positions, the pellet streak audio loop is
halted, and the ghost states are normalized — all before the next life begins.

### 🏆 Win & Loss Conditions *(Required)*

- **Win** — Triggered when the board contains zero remaining `Pellet` or `SuperPellet` instances. Displays a "YOU WIN!"
  overlay.
- **Loss** — Triggered when all 3 lives are depleted. Displays a "GAME OVER" overlay.

### 💾 Score Persistence *(Required)*

After a game ends, the player is prompted to enter a 1–5 character pseudonym/initials. The score is appended to a
`scores.txt` file in the application's executable directory via `ScoreManager`.

### ⏸️ Pause System *(Required)*

Pressing `ESC` during gameplay toggles the game's paused state (`GameContext.TogglePause()`). Pressing `SPACE` or
`ENTER` while paused returns to the main menu.

### 🔇 Global Mute Toggle *(Required)*

Pressing `M` at the setting screen toggles the global audio mute state through `GameSettings.ToggleMuted()`, which broadcasts to
all subscribers — including the `AudioContext` — immediately halting all active and queued audio. The Settings screen
displays the current state dynamically.

### 🎨 Sprite Animation System *(Optional Enhancement)*

- **Pac-Man** features a directional chomping animation (3-frame cycle) that switches sprite folders based on current
  movement direction (`pacman-up`, `pacman-down`, `pacman-left`, `pacman-right`).
- **Ghosts** dynamically switch between directional sprites (`blinky-up.png`, etc.), a blue frightened sprite (
  `blue_ghost.png`), and eye sprites indicating direction when eaten.

### 🖼️ Image Asset Cache *(Optional Enhancement)*

`ImageHelper` provides a static in-memory `Dictionary<string, Bitmap>` cache. Each image is loaded from disk exactly
once and reused on every subsequent request, preventing redundant I/O on a 150ms render cycle.

### 🖥️ Animated Main Menu *(Optional Enhancement)*

The main menu features two `DispatcherTimer`-driven UI animations independent of the game loop: a 1-second blinking "
INSERT COIN" / "START GAME" text toggle, and a 400ms pulsing color/scale effect on a menu element. A visual keyboard
overlay (reflected in `MainWindowViewModel`) highlights active keys in real-time.

### 🎬 Smooth Entity Movement *(Optional Enhancement)*

Entity position updates are driven by Avalonia's `DoubleTransition` (150ms `LinearEasing`) applied to `Canvas.Left` and
`Canvas.Top`, producing smooth interpolated movement between grid ticks rather than jarring snaps.

### ↩️ Pellet Respawn Mechanic *(Optional Enhancement)*

Consuming specific fruit items under score conditions triggers a full respawn of either all Pellets or all Super Pellets
via `RespawnFood<T>()`, which cross-references a fresh reference board built from the original `GameMap.Layout`.

---

## 🏗️ Architecture & Project Structure

The project strictly adheres to the **MVVM (Model-View-ViewModel)** pattern, a mandatory requirement of the subject.
Each layer has a clearly defined, isolated responsibility.

```
Pacman/
├── Factories/
│   └── BoardFactory.cs          # Factory Method: parses GameMap → Cell[,]
├── Helpers/
│   └── ImageHelper.cs           # In-memory image asset cache
├── Models/
│   ├── Board/
│   │   ├── GameMap.cs           # Static text-layout map definition
│   │   └── Cells/
│   │       ├── Cell.cs          # Abstract base cell
│   │       ├── Empty.cs
│   │       ├── Wall.cs
│   │       ├── GhostGate.cs
│   │       ├── Entities/
│   │       │   ├── Entity.cs
│   │       │   ├── Player.cs    # Player movement, lives, death events
│   │       │   └── Ghosts/
│   │       │       ├── Ghost.cs
│   │       │       └── Ghosts_AI/
│   │       │           ├── BaseAI.cs
│   │       │           ├── BlinkyMovementAI.cs
│   │       │           ├── PinkyMovementAI.cs
│   │       │           ├── InkyMovementAI.cs
│   │       │           └── ClydeMovementAI.cs
│   │       └── Food/
│   │           ├── Food.cs      # Abstract consumable (event-driven)
│   │           ├── Pellet.cs    # 10 pts
│   │           ├── SuperPellet.cs # 50 pts + frightened trigger
│   │           ├── Cherry.cs   # Life + pellet respawn bonus
│   │           └── Apple.cs    # Super pellet respawn + full life restore
│   ├── Core/
│   │   ├── GameContext.cs       # Core game engine (single source of truth)
│   │   └── GameSettings.cs     # Global static config (mute state, events)
│   └── Enums/
│       ├── AppState.cs          # Menu | Playing | GameOver | Settings
│       ├── Direction.cs         # None | Up | Down | Left | Right
│       └── MenuIndex.cs         # Start | Settings | Exit
├── Services/
│   ├── AudioService.cs          # Public facade over AudioContext
│   ├── KeyboardInputService.cs  # Key → string mapper
│   ├── ScoreManager.cs          # Score file persistence
│   └── Audio/
│       ├── AudioAssetCache.cs   # Flyweight: per-thread isolated file copies
│       ├── AudioContext.cs      # Singleton audio engine (State+Command+Observer)
│       ├── Commands/
│       │   ├── IAudioCommand.cs
│       │   └── AudioCommands.cs # PlaySfxCommand
│       ├── Observer/
│       │   ├── AudioEvents.cs   # Strongly-typed event constants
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
│   ├── MainWindowViewModel.cs   # Root orchestrator, navigation, key routing
│   ├── MenuViewModel.cs         # Menu state + animations + audio
│   ├── GameViewModel.cs         # Visual projection of GameContext
│   ├── GridItemViewModel.cs     # Single renderable cell/entity
│   ├── SettingsViewModel.cs     # Mute toggle + back navigation
│   └── GameOverViewModel.cs     # Score save + win/loss overlay
└── Views/
    ├── MainWindow.axaml(.cs)    # Root window + global key event handler
    ├── MenuView.axaml(.cs)      # Menu UI + animation sync
    ├── GameView.axaml(.cs)      # Game screen (board + HUD + overlays)
    ├── BoardView.axaml(.cs)     # ItemsControl canvas for all sprites
    ├── InGameMenuView.axaml(.cs)
    ├── KeyboardVisualsView.axaml(.cs)
    ├── GameOverView.axaml(.cs)  # Win/Loss overlay + initials input
    └── SettingsView.axaml(.cs)  # Controls reference + mute toggle
```

### MVVM Layer Interaction

```
┌─────────────────────────────────────────────────────────────┐
│                        VIEWS (Avalonia AXAML)                │
│  Receive keyboard events → route to ViewModel.HandleInput()  │
│  Bind to ObservableProperties via compiled XAML bindings     │
└────────────────────────────┬────────────────────────────────┘
                             │ Data Binding (INotifyPropertyChanged)
                             │ Key Events (OnKeyDown → HandleInput)
┌────────────────────────────▼────────────────────────────────┐
│                      VIEWMODELS (C#)                         │
│  Translate input strings → model calls                       │
│  Subscribe to model events → update ObservableCollections    │
│  Drive DispatcherTimer-based game loop and UI animations     │
└────────────────────────────┬────────────────────────────────┘
                             │ Direct method calls
                             │ C# Events (Action delegates)
┌────────────────────────────▼────────────────────────────────┐
│                       MODELS (C#)                            │
│  GameContext: pure game logic, zero UI dependency            │
│  Entities: Player, Ghost, Food hierarchy                     │
│  Services: AudioContext, ScoreManager                        │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔑 Keyboard Input System

A fundamental technical requirement of this project is that **all input is handled via single key-press events**
— not key-hold detection. This design was enforced both architecturally and at the framework level.

`KeyboardInputService` provides a centralized static mapper that converts Avalonia `Key` enum values into normalized
strings (`"UP"`, `"ESC"`, `"Mute"`). Each view independently handles `OnKeyDown`, maps the key, and calls its
ViewModel's `HandleInput()` method. The ViewModel then acts on the normalized string — directing Pac-Man, navigating
menus, or toggling audio — without any awareness of the underlying hardware key.

`MainWindowViewModel.UpdateKeyState()` additionally maintains a set of boolean `IsXPressed` observable properties that
power the real-time keyboard overlay animation shown in the UI.

---

## 🔊 Audio System — Deep Dive

The audio system is one of the most architecturally significant components of this project. It was designed from the
ground up to solve a critical technical challenge: **playing multiple audio files simultaneously and continuously
without perceptible latency**.

### The Problem: Windows MCI and Concurrency

The underlying audio library (`NetCoreAudio`) uses the Windows **Media Control Interface (MCI)** under the hood. MCI is
inherently sequential — if two threads attempt to play audio through the same player instance at the same time, one call
blocks, is dropped, or causes an `IOException` due to file locking. In a game like Pac-Man, where sounds overlap
constantly (pellet eating loop + ghost eaten SFX + game start jingle simultaneously), this is a showstopper.

A naive implementation — calling `player.Play()` once per pellet consumed, on every 150ms game tick — produced severe
audio stuttering and race conditions in early prototyping.

### Why AI Was Integrated in the Audio System's Design

Solving this multi-threaded audio problem required research into advanced concurrency patterns and their specific
behavior under Windows MCI constraints. An AI language model (Claude, by Anthropic) was consulted during the design
phase to assist in identifying the root cause of the MCI locking behavior, selecting appropriate patterns (
Producer-Consumer thread pool, Flyweight file isolation, State machine), and validating the architectural decisions
before implementation. The goal was singular: **eliminate perceptible audio latency when multiple sounds must play
concurrently and continuously**. The final architecture described below is the result of that AI-assisted design
process.

### Architecture Overview

The audio system is built around `AudioContext`, a **Singleton** that combines three design patterns into a unified
pipeline:

```
Game Event (e.g. Ghost Eaten)
        │
        ▼
 AudioService.PlaySfx()   ← Public Facade
        │
        ▼
 AudioContext.Dispatch()  ← Routes through active IAudioState
        │
        ▼
 IAudioState.HandlePlayRequest()   ← State decides: enqueue or suppress
        │
        ▼
 ConcurrentQueue<(IAudioCommand, string)>   ← Thread-safe producer side
        │
        ▼
 SFX Worker Thread Pool [0..7]   ← 8 background threads, each with own Player
        │
        ▼
 AudioAssetCache.ResolveThreadPath()  ← Per-thread isolated file copy (Flyweight)
        │
        ▼
 NetCoreAudio.Player.Play(isolatedPath)  ← No file lock conflicts
```

### Component Breakdown

**`AudioContext` (Singleton + State + Command + Observer)**
The central engine. It provisions exactly **8 independent SFX worker threads**, each with its own dedicated
`NetCoreAudio.Player` instance and its own dedicated directory of audio files. A `ConcurrentQueue` acts as the
thread-safe bridge between the game logic (producer) and the worker threads (consumers). Additionally, two completely
separate `Player` instances handle the **BGM loop** and the **pellet eating loop** independently, ensuring they never
contend with SFX playback.

**`AudioAssetCache` (Flyweight)**
On initialization, this class physically copies every audio asset from the source `Assets/sounds/` directory into the
system's temporary folder (`%TEMP%/PacmanAudioIsolated/`), creating one subdirectory per worker thread (`Thread_0/`,
`Thread_1/`, ... `Thread_7/`) plus a dedicated `BGM/` directory. Because each thread exclusively accesses its own
physical file copy, Windows MCI never encounters a file lock conflict between concurrent playback requests. Files
already present in the cache are skipped rather than overwritten, preventing `IOException` from files locked by a
previous application session.

**`IAudioState` / State Machine**
The audio context transitions between four states based on game phase:

| State               | Trigger                     | Behavior                                                                       |
|---------------------|-----------------------------|--------------------------------------------------------------------------------|
| `MenuAudioState`    | App launch / Return to menu | Starts BGM loop (random track from 5 variants)                                 |
| `PlayingAudioState` | Game starts                 | Passes all SFX through; caller controls start jingle                           |
| `DeathAudioState`   | Player dies                 | Clears SFX queue, waits 150ms, plays death sound, auto-returns to PlayingState |
| `PowerUpAudioState` | Super Pellet consumed       | Passes all SFX through (kept separate for future behavior extension)           |

**`IAudioCommand` / `Command Pattern`** \
All playback operations are encapsulated as `IAudioCommand` implementations (`PlaySfxCommand`). Commands are enqueued as
objects into the `ConcurrentQueue` and executed by whichever worker thread dequeues them first. This decouples the game
logic completely from the physical playback infrastructure.

**`IAudioEventObserver` / `Observer Pattern`** \
`GameAudioObserver` subscribes to `AudioContext` and reacts to normalized game event strings (`AudioEvents` constants):
`SuperPelletEaten`, `GhostEaten`, `FruitEaten`, `FruitEatenExtra`, `PlayerDied`, `GameOver`. This bridges the game logic
layer to the audio layer without either knowing about the other's internals.

**Pellet Streak Loop (Dedicated Channel)** \
Pellet audio is intentionally *not* handled via the Observer pipeline. Instead, `GameContext` fires
`OnPelletStreakStarted` when the first pellet of a streak is consumed, and `OnPelletStreakEnded` after a 400ms
inactivity timeout. `AudioContext` responds by starting/stopping a continuous random loop (`eat-pellet-0.wav` /
`eat-pellet-1.wav`) on the dedicated `_pelletLoopPlayer` — completely isolated from SFX workers. This prevents the 150ms
game tick from firing 10+ `Play()` calls per second, which would overwhelm MCI regardless of threading.

**Mute Safety (Multi-Layer)**
Mute is checked at the point of actual playback in all three audio paths (SFX workers, BGM loop, pellet loop), not only
at the dispatch entry point. This prevents sounds that were already in-flight or mid-track from bypassing a mute that
was activated after they were enqueued.

---

## 📦 Dependencies

| Package                  | Version | Purpose                                         |
|--------------------------|---------|-------------------------------------------------|
| `Avalonia`               | 11.3.10 | Cross-platform UI framework                     |
| `Avalonia.Desktop`       | 11.3.10 | Desktop runtime                                 |
| `Avalonia.Themes.Fluent` | 11.3.10 | Fluent UI theme                                 |
| `Avalonia.Fonts.Inter`   | 11.3.10 | Inter font bundle                               |
| `Avalonia.Diagnostics`   | 11.3.10 | Debug tooling (excluded from Release)           |
| `CommunityToolkit.Mvvm`  | 8.2.1   | Source-generated ObservableObject, RelayCommand |
| `NetCoreAudio`           | 2.0.1   | Cross-platform audio playback                   |

---

## 🧩 Design Patterns Applied

| Pattern               | Where Applied                                      |
|-----------------------|----------------------------------------------------|
| **MVVM**              | Entire application architecture (mandatory)        |
| **Factory Method**    | `BoardFactory.CreateBoard()` → `Cell[,]`           |
| **Singleton**         | `AudioContext.Instance`                            |
| **State** (Ghost)     | `IGhostState`: Normal, Frightened, Eaten           |
| **State** (Audio)     | `IAudioState`: Menu, Playing, Death, PowerUp       |
| **Strategy**          | `IMovementStrategy`: Blinky, Pinky, Inky, Clyde AI |
| **Observer**          | `IAudioEventPublisher` / `IAudioEventObserver`     |
| **Command**           | `IAudioCommand` / `PlaySfxCommand`                 |
| **Flyweight**         | `AudioAssetCache` per-thread file isolation        |
| **Facade**            | `AudioService` over `AudioContext`                 |
| **Producer-Consumer** | `ConcurrentQueue` + SFX worker thread pool         |

---

## 🧑‍💻 Author

Project developed at **Jala University | [Official - ES] - Programación 3**
by:

- **Toloza Leonel Alejandro** (Cohort 5 _T1/2025_ — Argentina) \
  Student ID: `STU-953.ARG-C5` \
  Institutional Email: `Leonel.Toloza0125@jala.university`

Instructors:

- Professor: *Juan Zaldumbide*
- Practitioner: *Javier Mercado*
