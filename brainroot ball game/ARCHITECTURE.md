# 🏗️ Rolling Ball Game - Архитектура и Структура

## 📐 Общая Архитектура

```
┌─────────────────────────────────────────────────────────┐
│                     UNITY GAME ENGINE                    │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  ┌────────────────────────────────────────────────────┐ │
│  │              SCENE (SampleScene.unity)              │ │
│  ├────────────────────────────────────────────────────┤ │
│  │                                                    │ │
│  │  ┌─────────────────────┐   ┌──────────────────┐  │ │
│  │  │   PLAYER/BALL       │   │   GAME MANAGER   │  │ │
│  │  ├─────────────────────┤   ├──────────────────┤  │ │
│  │  │ Rigidbody           │   │ Singleton        │  │ │
│  │  │ Collider (Sphere)   │   │ Tracks coins     │  │ │
│  │  │ PlayerController    │   │ Tracks time      │  │ │
│  │  │ JumpController ⭐  │   │ Win condition    │  │ │
│  │  │ PlayerHealth ⭐    │   │ Updates UI       │  │ │
│  │  │ CameraController    │   │                  │  │ │
│  │  └─────────────────────┘   └──────────────────┘  │ │
│  │                                                    │ │
│  │  ┌─────────────────────┐   ┌──────────────────┐  │ │
│  │  │    HAZARDS          │   │   COLLECTIBLES   │  │ │
│  │  ├─────────────────────┤   ├──────────────────┤  │ │
│  │  │ Lava (Continuous)   │   │ Coins (x10+)     │  │ │
│  │  │ Spikes (Damage)     │   │ Health Pickups   │  │ │
│  │  │ → Deal damage       │   │ → Give bonuses   │  │ │
│  │  │ → Knockback         │   │ → Update UI      │  │ │
│  │  └─────────────────────┘   └──────────────────┘  │ │
│  │                                                    │ │
│  │  ┌─────────────────────┐   ┌──────────────────┐  │ │
│  │  │   ACCELERATORS      │   │  DYNAMIC OBJECTS │  │ │
│  │  ├─────────────────────┤   ├──────────────────┤  │ │
│  │  │ Ramp Accelerator    │   │ Moving Platforms │  │ │
│  │  │ Boost Pad           │   │ Level Finish     │  │ │
│  │  │ → Speed boost       │   │ → Complete level │  │ │
│  │  │ → Direction control │   │ → Next level     │  │ │
│  │  └─────────────────────┘   └──────────────────┘  │ │
│  │                                                    │ │
│  │  ┌────────────────────────────────────────────┐  │ │
│  │  │              UI CANVAS                     │  │ │
│  │  ├────────────────────────────────────────────┤  │ │
│  │  │ ┌──────────┐ ┌──────────┐ ┌──────────┐   │  │ │
│  │  │ │  Coins   │ │  Timer   │ │  Health  │   │  │ │
│  │  │ │  5/10    │ │ 00:45:32 │ │ ▓▓▓▓░░░░ │   │  │ │
│  │  │ └──────────┘ └──────────┘ └──────────┘   │  │ │
│  │  │                                          │  │ │
│  │  │ ┌────────────────────────────────────┐  │  │ │
│  │  │ │    LEVEL COMPLETE MESSAGE          │  │  │ │
│  │  │ │ \"You Win! Time: 01:23:45\"        │  │  │ │
│  │  │ │ Press R to Restart or ESC to Exit  │  │  │ │
│  │  │ └────────────────────────────────────┘  │  │ │
│  │  └────────────────────────────────────────────┘  │ │
│  │                                                    │ │
│  └────────────────────────────────────────────────────┘ │
│                                                          │
│  ┌────────────────────────────────────────────────────┐ │
│  │         MANAGERS (Singletons)                       │ │
│  ├────────────────────────────────────────────────────┤ │
│  │ • GameManager      (Game state)                    │ │
│  │ • UIManager        (UI control)                    │ │
│  │ • SoundManager     (Audio management)              │ │
│  └────────────────────────────────────────────────────┘ │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

---

## 🔄 Поток Данных

```
INPUT
  ↓
  ├─→ PlayerController (WASD movement)
  ├─→ JumpController (Space input)
  └─→ GameManager (R restart, ESC quit)
        ↓
   ╔═══════════════════════════════════════╗
   ║     GAME LOGIC UPDATE                 ║
   ╠═══════════════════════════════════════╣
   ║ • Physics calculations                ║
   ║ • Collision detection                 ║
   ║ • Damage application                  ║
   ║ • Coin counting                       ║
   ║ • Timer updates                       ║
   ╚═══════════════════════════════════════╝
        ↓
      OUTPUT
        ├─→ UI Updates (Text, Slider)
        ├─→ Player State Changes
        ├─→ Sound Effects
        └─→ Particle Effects
```

---

## 🎯 Компонентная Архитектура

### Player (Мячик)

```
PlayerGameObject
│
├── Transform
│   ├── Position (x, y, z)
│   ├── Rotation (quaternion)
│   └── Scale
│
├── Rigidbody ⭐
│   ├── Mass: 1.0
│   ├── Velocity
│   ├── Angular Velocity
│   └── Physics simulation
│
├── Collider (SphereCollider) ⭐
│   ├── Radius
│   ├── IsTrigger: false
│   └── Physics collision
│
├── PlayerController (Original)
│   ├── Movement (WASD)
│   └── Coin counting
│
├── JumpController ⭐ (NEW)
│   ├── Jump detection
│   ├── Ground raycast
│   └── Jump impulse
│
├── PlayerHealth ⭐ (NEW)
│   ├── Current health
│   ├── Damage receiving
│   ├── Respawn logic
│   └── UI updates
│
└── CameraController
    ├── Offset
    └── Follow logic
```

---

## 📊 Система Урона

```
         HAZARD TRIGGER
              ↓
        ┌─────┴─────┐
        ↓           ↓
    LAVA         SPIKES
    (Continuous)  (Single Hit)
        ↓           ↓
        └─────┬─────┘
              ↓
        PlayerHealth.TakeDamage()
              ↓
        currentHealth -= damage
              ↓
    ┌─────────┴─────────┐
    ↓                   ↓
HP > 0              HP <= 0
    ↓                   ↓
Update UI         Die() → Respawn()
    ↓                   ↓
Continue         Reset Position
                 Reset Health
                 Spawn at checkpoint
```

---

## 🎮 Система Игровых События

```
START GAME
    ↓
Initialize GameManager
    ↓
START PLAYER
    ├─ Set respawn point
    ├─ Set health = maxHealth
    └─ Reset coin count
    ↓
MAIN LOOP
    ├─ Handle Input
    │  ├─ WASD → PlayerController
    │  ├─ Space → JumpController
    │  ├─ R → Reload scene
    │  └─ ESC → Quit
    │
    ├─ Update Physics
    │  ├─ Apply forces
    │  ├─ Check ground
    │  └─ Apply drag
    │
    ├─ Collision Detection
    │  ├─ Coin? → AddCoin()
    │  ├─ Health? → Heal()
    │  ├─ Hazard? → TakeDamage()
    │  └─ Finish? → WinLevel()
    │
    └─ Update UI
       ├─ Coins text
       ├─ Timer text
       ├─ Health bar
       └─ Messages
    
    ↓
CONDITION CHECK
    ├─ HP > 0? → Continue loop
    ├─ HP <= 0? → Die() → Respawn()
    └─ Coins >= needed? → WinLevel() → Show message
    ↓
END GAME / NEXT LEVEL
```

---

## 📦 Зависимости Скриптов

```
GameManager (Singleton)
    ↑
    ├── UI Updates (Text elements)
    ├── Coin tracking
    └── Win condition
    
PlayerHealth (On Player)
    ↑
    ├── PlayerController (damage info)
    ├── SpikeHazard (TakeDamage)
    ├── LavaHazard (TakeDamage)
    └── HealthPickup (Heal)
    
CoinPickup (On Coin)
    ↑
    └── GameManager (AddCoin)
    
JumpController (On Player)
    ↑
    ├── Rigidbody
    └── Ground detection
    
RampAccelerator (On Ramp)
    ↑
    ├── Rigidbody (target)
    └── Collision detection
    
LevelFinish (On Finish)
    ↑
    └── Player collision
```

---

## 🎨 Система UI

```
CANVAS (Screen Space - Overlay)
│
├── CoinText (Text)
│   ├── Position: Top-Left
│   ├── Format: "Coins: 5/10"
│   └── Updated by: GameManager
│
├── TimerText (Text)
│   ├── Position: Top-Center
│   ├── Format: "Time: 00:45:32"
│   └── Updated by: GameManager
│
├── HealthText (Text)
│   ├── Position: Top-Right
│   ├── Format: "HP: 75/100"
│   └── Updated by: PlayerHealth
│
├── HealthBar (Slider)
│   ├── Position: Right side
│   ├── Value: 0-100
│   └── Updated by: PlayerHealth
│
├── LevelCompleteText (Text)
│   ├── Position: Center
│   ├── Format: "You Win!\nTime: 01:23:45\n..."
│   ├── Visible: Only on victory
│   └── Updated by: GameManager
│
└── (Optional) FPS Counter, Debug info
```

---

## ⚡ Поток Физики

```
RIGIDBODY PHYSICS
    ↓
┌───────────────────────────────┐
│ Fixed Update (60 times/sec)   │
├───────────────────────────────┤
│ 1. Apply forces               │
│    ├─ Gravity                 │
│    ├─ Movement input          │
│    └─ Jump impulse            │
│                               │
│ 2. Collision detection        │
│    ├─ OnTriggerEnter          │
│    ├─ OnCollisionEnter        │
│    └─ OnTriggerStay           │
│                               │
│ 3. Constraints applied        │
│    └─ Freeze Z rotation       │
│                               │
│ 4. Calculate next frame       │
│    ├─ New velocity            │
│    ├─ New position            │
│    └─ New rotation            │
└───────────────────────────────┘
    ↓
UPDATE (Variable frame rate)
    ├─ Input handling
    ├─ UI updates
    └─ Non-physics logic
```

---

## 🔧 Инициализация при Старте

```
UNITY START SEQUENCE

1. Awake() - Все компоненты
   ├─ GameManager.Awake() → Singleton check
   ├─ SoundManager.Awake() → Singleton check
   └─ Другие компоненты

2. Start() - Логика инициализации
   ├─ Player
   │  ├─ JumpController
   │  │  ├─ Get Rigidbody
   │  │  ├─ Set ground layer
   │  │  └─ Initialize variables
   │  ├─ PlayerHealth
   │  │  ├─ Set maxHealth
   │  │  ├─ Get Rigidbody
   │  │  └─ Store start position
   │  └─ PlayerController
   │     └─ Initialize movement
   │
   ├─ GameManager
   │  ├─ Reset coin count
   │  ├─ Start timer
   │  └─ Update UI
   │
   └─ Level objects
      ├─ Coins initialized
      ├─ Hazards armed
      └─ Accelerators ready

3. First FixedUpdate() - Physics begins
```

---

## 📈 Сложность Сцены

```
MINIMAL SCENE (Testing)
├─ Player
├─ Ground
├─ 1 Coin
└─ 1 UI text

↓

BASIC LEVEL (Easy)
├─ Player
├─ Ground + Platforms
├─ 10 Coins
├─ 1 Hazard
├─ UI full
└─ GameManager

↓

COMPLEX LEVEL (Medium/Hard)
├─ Player
├─ Multiple platforms
├─ Moving platforms
├─ 15-20 Coins
├─ 2-3 Hazards
├─ 2-3 Accelerators
├─ UI full
├─ GameManager
├─ UIManager
└─ SoundManager
```

---

## 🎛️ Управление Игровой Сложностью

```
DIFFICULTY SCALING

Параметры:
├─ Player Speed (50-90)
├─ Jump Force (10-16)
├─ Health (50-100)
├─ Damage values (50-100)
├─ Platform speed (1-4)
└─ Coins needed (10-20)

Easy (Default):
│ Speed: 50, Jump: 10, Health: 100
│ Damage: 50, Platform: 2, Coins: 10
│
Medium (Adjusted):
│ Speed: 70, Jump: 12, Health: 75
│ Damage: 75, Platform: 3, Coins: 15
│
Hard (Challenge):
│ Speed: 90, Jump: 16, Health: 50
│ Damage: 100, Platform: 4, Coins: 20

GAMEPLAY DIFFICULTY CURVE

█████░░░░░ Easy
████████░░ Medium
██████████ Hard
│        │
Start                              End Level
```

---

## 🔐 Безопасность и Проверки

```
При каждой операции повреждения:
    ↓
┌─────────────────────────────────┐
│ Check 1: PlayerHealth exists?   │
│ Check 2: Damage > 0?            │
│ Check 3: Player is alive?       │
│ Check 4: Damage is valid type?  │
└─────────────────────────────────┘
    ↓
Если все ОК → Apply damage
Если НЕ ОК → Skip / Log error

При сборе монеты:
    ↓
┌─────────────────────────────────┐
│ Check 1: GameManager exists?    │
│ Check 2: Already collected?     │
│ Check 3: Coin value valid?      │
└─────────────────────────────────┘
    ↓
Если все ОК → Add coin + Animate
Если НЕ ОК → Skip / Log error
```

---

## 📊 Память и Производительность

```
TYPICAL MEMORY USAGE

Runtime Objects:
├─ Player GameObject        ~1 MB
├─ 15 Coins                 ~2 MB
├─ 10 Platforms             ~3 MB
├─ Hazards & Accelerators   ~2 MB
├─ UI Elements              ~1 MB
├─ Scripts & Logic          ~5 MB
└─ Physics cache            ~2 MB

Total: ~16 MB (minimal)

FPS TARGET: 60 FPS
Frame time: 16.67 ms

Optimization:
├─ Object pooling (coins, effects)
├─ LOD (Level of Detail)
├─ Batch rendering
└─ Coroutines for delays
```

---

## 🚀 Расширяемость

```
Current Architecture allows for:

╔═══════════════════════════════════╗
║ EASILY EXTENDABLE SYSTEMS         ║
╠═══════════════════════════════════╣
║ ✓ New hazard types (fire, ice)    ║
║ ✓ New collectibles (buffs, keys)  ║
║ ✓ Enemy AI                        ║
║ ✓ Weapon systems                  ║
║ ✓ Puzzle mechanics                ║
║ ✓ Save/Load system                ║
║ ✓ Achievements                    ║
║ ✓ Multiple levels                 ║
║ ✓ Story/Narrative                 ║
║ ✓ Cosmetic items                  ║
╚═══════════════════════════════════╝

Примеры расширения:
├─ class FireHazard extends Hazard
├─ class TimeSlowPowerup
├─ class EnemyAI
├─ class SaveSystem
└─ class AchievementManager
```

---

## 📝 Итоговая Диаграмма

```
┌─────────────────────────────────────────────┐
│          ROLLING BALL GAME ENGINE            │
├─────────────────────────────────────────────┤
│                                             │
│  INPUT → LOGIC → PHYSICS → RENDER → OUTPUT │
│                                             │
│  ┌─────────────────────────────────────┐  │
│  │ Managers (GameManager, UIManager)   │  │
│  ├─────────────────────────────────────┤  │
│  │ Player (JumpController, Health)     │  │
│  ├─────────────────────────────────────┤  │
│  │ Collectibles (Coins, Health items)  │  │
│  ├─────────────────────────────────────┤  │
│  │ Hazards (Lava, Spikes)              │  │
│  ├─────────────────────────────────────┤  │
│  │ Accelerators (Ramps, Boost pads)    │  │
│  ├─────────────────────────────────────┤  │
│  │ UI (Canvas, Texts, Sliders)         │  │
│  └─────────────────────────────────────┘  │
│                                             │
│  = FULLY FUNCTIONAL GAME READY FOR PLAY =  │
│                                             │
└─────────────────────────────────────────────┘
```

---

*Эта архитектура обеспечивает баланс между простотой и функциональностью!*
