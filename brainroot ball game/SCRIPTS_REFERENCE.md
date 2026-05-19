# Rolling Ball Game - Scripts Reference

## 📦 Complete Scripts List

### Core Systems

#### 1. GameManager.cs ⭐
**Main game controller - the heart of the game**
- Tracks coin collection
- Manages game timer  
- Determines win condition
- Updates UI in real-time

**Key Methods:**
```csharp
AddCoin(int amount)          // Add coins
GetCoinCount()               // Get current coins
GetLevelTime()               // Get elapsed time
IsLevelComplete()            // Check if level won
```

---

#### 2. PlayerHealth.cs ⭐
**Health and respawn system**
- Manages player health
- Auto-respawn on death
- Displays health UI
- Heal support

**Key Methods:**
```csharp
TakeDamage(float damage)     // Apply damage
Heal(float amount)           // Restore health
GetHealthPercent()           // Health as percentage
IsAlive()                    // Check if alive
```

---

### Player Mechanics

#### 3. JumpController.cs
**Jump and movement enhancement**
- Space to jump
- Automatic ground detection
- Physics-based jumping
- Air/ground drag adjustment

**Parameters:**
- `jumpForce` - Jump strength (10-15 recommended)
- `groundDrag` - Ground friction (5)
- `airDrag` - Air resistance (2)

---

#### 4. PlayerController.cs (Original)
**Basic movement** - Already in project
- WASD/Arrow keys to move
- Coin collection
- Level restart/quit

---

### Collectibles

#### 5. CoinPickup.cs
**Coin collection system**
- Rotating coins
- Pickup animation
- Adds to coin counter
- Destroys after collection

**Parameters:**
- `coinValue` - Points per coin (1)
- `rotationSpeed` - Rotation speed (100)

---

#### 6. HealthPickup.cs
**Health restoration items**
- Rotating and pulsing effect
- Restores player health
- Disappears after use

**Parameters:**
- `healAmount` - HP restored (25)
- `rotationSpeed` - Rotation speed (100)

---

### Hazards & Dangers

#### 7. SpikeHazard.cs
**Spike traps**
- Damages player on contact
- Knockback effect
- Damage cooldown to prevent spam
- Can be repeated hazards

**Parameters:**
- `damageAmount` - Damage dealt (100)
- `knockbackForce` - Knockback strength (20)
- `damageCooldown` - Time between damage (0.5s)

---

#### 8. LavaHazard.cs
**Lava pool hazard**
- Continuous damage while in contact
- Damage over time system
- Multiple players support

**Parameters:**
- `damageAmount` - Damage per tick (50)
- `damageInterval` - Time between damage (0.5s)

---

### Accelerators

#### 9. RampAccelerator.cs
**Ramp-based acceleration**
- Accelerates player when touched
- Directional boost
- Visual gizmo for debugging

**Parameters:**
- `accelerationForce` - Boost strength (50)
- `accelerationDirection` - Boost direction (Vector3)
- `accelerationCooldown` - Reuse delay (0.3s)

---

#### 10. BoostPad.cs
**Enhanced boost platform**
- Stronger acceleration
- Visual color feedback
- Reusable every 0.5 seconds

**Parameters:**
- `boostForce` - Boost power (80)
- `boostDirection` - Direction of boost (Vector3.up)

---

### UI & Management

#### 11. UIManager.cs
**Centralized UI control**
- Manage all UI elements
- Display messages
- Game pause/resume
- Canvas management

**Key Methods:**
```csharp
ShowGameOverScreen()        // Display game over
ShowPauseScreen()          // Pause game
ResumePauseScreen()        // Resume game
ShowMessage(string, float) // Temporary message
```

---

#### 12. SoundManager.cs
**Audio management system**
- Singleton pattern
- Background music
- Sound effects
- Volume control

**Key Methods:**
```csharp
PlayCoinSound()            // Play coin pickup
PlayJumpSound()            // Play jump sound
PlayDamageSound()          // Play damage sound
PlayVictorySound()         // Play victory sound
```

**Parameters:**
- `masterVolume` - Global volume (0-1)
- Audio clips for different events

---

#### 13. LevelFinish.cs
**Level completion trigger**
- Detects level completion
- Finish animation
- Particle effects support

**Features:**
- Scale animation on finish
- Particle system integration
- One-time trigger

---

## 🎮 Usage Flowchart

```
Player Ball
    ↓
├── JumpController (Space to jump)
├── PlayerHealth (Health management)
├── Rigidbody + Collider (Physics)
└── PlayerController (Basic movement)

Collectibles
    ↓
├── CoinPickup (Coins → GameManager)
└── HealthPickup (HP Restore)

Level Objects
    ↓
├── LavaHazard (Continuous damage)
├── SpikeHazard (Damage + knockback)
├── RampAccelerator (Boost)
├── BoostPad (Enhanced boost)
└── LevelFinish (Completion)

Game Control
    ↓
├── GameManager (Main controller)
├── UIManager (Display)
└── SoundManager (Audio)
```

---

## 📊 Parameter Quick Reference

| Component | Min | Recommended | Max |
|-----------|-----|-------------|-----|
| Jump Force | 5 | 10-15 | 25 |
| Damage Amount | 10 | 50-100 | 200 |
| Knockback Force | 5 | 20 | 50 |
| Acceleration Force | 20 | 50-80 | 150 |
| Health | 50 | 100 | 200 |
| Master Volume | 0 | 0.8 | 1 |

---

## 🔗 Dependencies

```
GameManager ← Requires UI Text elements
PlayerHealth ← Requires Rigidbody, UI Slider
JumpController ← Requires Rigidbody
SpikeHazard → Requires PlayerHealth
LavaHazard → Requires PlayerHealth
CoinPickup → Requires GameManager
HealthPickup → Requires PlayerHealth
```

---

## ✅ Checklist for Setup

- [ ] Player has "Player" tag
- [ ] Player has Rigidbody (not kinematic)
- [ ] JumpController on Player
- [ ] PlayerHealth on Player
- [ ] GameManager in scene (singleton)
- [ ] UI Canvas with text elements
- [ ] All UI elements linked to managers
- [ ] Hazards have collider set to trigger
- [ ] Coins have CoinPickup script
- [ ] Ground layer properly set

---

Made with ❤️ for your Rolling Ball Game!
