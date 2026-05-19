# 🎮 Quick Start Guide - Rolling Ball Game

## 📋 What's Included

12 Complete Scripts for your Rolling Ball game:

| Script | Purpose |
|--------|---------|
| **JumpController.cs** | Ball jumping mechanic (Space to jump) |
| **PlayerHealth.cs** | Health system with respawning |
| **CoinPickup.cs** | Coin collection with animation |
| **GameManager.cs** | Game state, timer, win condition |
| **UIManager.cs** | UI management and messages |
| **LavaHazard.cs** | Lava that damages player |
| **SpikeHazard.cs** | Spikes that damage and knockback |
| **RampAccelerator.cs** | Ramps that accelerate the ball |
| **BoostPad.cs** | Extra boost pads with visual effects |
| **HealthPickup.cs** | Health recovery items |
| **LevelFinish.cs** | Level completion trigger |
| **SoundManager.cs** | Audio management system |

---

## ⚡ Super Quick Setup (5 minutes)

### 1. Open Your Scene
- Open `Assets/Scenes/SampleScene.unity`

### 2. Setup Player (Ball)
- Select your Player/Ball object
- Add Component → JumpController
- Add Component → PlayerHealth
- Configure jump settings if needed

### 3. Create GameManager
- Right-click in Hierarchy → Create Empty
- Rename to "GameManager"
- Add Component → GameManager

### 4. Create UI Canvas (if not exists)
- Right-click in Hierarchy → UI → Canvas
- Add 3 Text elements:
  - "CoinText" - for coin counter
  - "TimerText" - for timer display
  - "HealthText" - for health display
- Add Slider for health bar

### 5. Link UI to GameManager
- Select GameManager
- Drag CoinText to "Coin Text" field
- Drag TimerText to "Timer Text" field
- Drag HealthText to "Health Text" field (in PlayerHealth)

### 6. Add Hazards
- Create Cube → Add LavaHazard script → Scale and position
- Create Cube → Add SpikeHazard script → Rotate and position

### 7. Add Coins
- Create Sphere (scale 0.5)
- Add CoinPickup script
- Duplicate and place around level

### 8. **Press Play!** 🎮

---

## 🎮 Controls
- **WASD** - Move
- **Space** - Jump
- **R** - Restart
- **ESC** - Quit

---

## ⚙️ Important Settings

**On Player/Ball:**
```
JumpController:
  - Jump Force: 10-15
  - Ground Drag: 5
  - Air Drag: 2

PlayerHealth:
  - Max Health: 100
  - Link Health Slider and Text in UI
```

**On GameManager:**
```
- Coins Required To Win: 10-15
- Link all Text UI elements
```

---

## 💡 Pro Tips

1. **Make Coins Rotate:** Set rotation speed in CoinPickup
2. **Adjust Difficulty:** Increase damageAmount in hazards
3. **Speed Boost:** Use BoostPad instead of RampAccelerator
4. **Add Sounds:** Attach audio clips to SoundManager
5. **Custom Finish:** Add LevelFinish script to a cube at level end

---

## 🔧 Troubleshooting

| Problem | Solution |
|---------|----------|
| Coins not collected | Add "Player" tag to ball |
| Health not showing | Link Slider to PlayerHealth |
| Timer not working | Link TextText to GameManager |
| Can't jump | Check if JumpController is on ball |

---

## 📚 Full Documentation
See `SETUP_GUIDE_RU.md` for detailed Russian guide with all features explained!

---

**Happy Gaming!** 🚀✨
