# 🎮 Rolling Ball Game - Примеры Конфигурации Уровней

## 📐 Готовые Конфигурации Уровней

### Уровень 1: Начинающий (Easy)

```
Параметры:
├─ Сложность: ⭐ (1/5)
├─ Длительность: 2-3 минуты
└─ Рекомендуемые параметры:
   ├─ Монет для победы: 10
   ├─ Max Health: 100
   ├─ Jump Force: 10
   └─ Spike Damage: 50

Структура уровня:
┌─────────────────────────────────────┐
│ СТАРТ                               │
│ □→□→□ (3 обычные платформы)         │
│        ↓                             │
│ 💰 💰 💰 (3 монеты)                 │
│        ↓                             │
│ ⚡ (1 ускоритель)                    │
│        ↓                             │
│ 💰 💰 💰 💰 (4 монеты)              │
│        ↓                             │
│ ❤️ (1 аптечка - опционально)       │
│        ↓                             │
│ 🏁 ФИНИШ                             │
└─────────────────────────────────────┘
```

---

### Уровень 2: Средний (Medium)

```
Параметры:
├─ Сложность: ⭐⭐⭐ (3/5)
├─ Длительность: 4-6 минут
└─ Рекомендуемые параметры:
   ├─ Монет для победы: 15
   ├─ Max Health: 75
   ├─ Jump Force: 12
   ├─ Spike Damage: 75
   └─ Lava Damage: 50

Структура уровня:
┌─────────────────────────────────────┐
│ СТАРТ                               │
│ □→□→□                               │
│      ⚠️ ШИПЫ ⚠️                      │
│      □→□→□                          │
│           ↓                          │
│      💰💰💰 (прыгать нужно!)         │
│           ↓                          │
│  🟧🟧🟧 ЛАВА 🟧🟧🟧                  │
│  (обойти или прыгнуть)              │
│           ↓                          │
│      □ движущаяся платформа □        │
│      (ждать момента)                │
│           ↓                          │
│    ⚡ УСКОРИТЕЛЬ ↗️                   │
│      (летим вверх!)                 │
│           ↓                          │
│    💰💰💰💰💰                        │
│    (на высоте)                      │
│           ↓                          │
│    ❤️ Аптечка (нужна!)              │
│           ↓                          │
│    🏁 ФИНИШ                          │
└─────────────────────────────────────┘
```

---

### Уровень 3: Сложный (Hard)

```
Параметры:
├─ Сложность: ⭐⭐⭐⭐⭐ (5/5)
├─ Длительность: 7-10 минут
└─ Рекомендуемые параметры:
   ├─ Монет для победы: 20
   ├─ Max Health: 50
   ├─ Jump Force: 15
   ├─ Spike Damage: 100
   ├─ Lava Damage: 75
   ├─ Enemy count: 2+ (опционально)
   └─ Moving platforms: 3+

Структура уровня:
┌──────────────────────────────────────────┐
│ СТАРТ                                    │
│ □→□→□→⚡ (быстрый начало)                │
│        ↓                                  │
│ 🟧🟧🟧 ЛАВА (узкий проход) 🟧🟧🟧        │
│ (только прыгая через)                    │
│        ↓                                  │
│ ⚠️⚠️ Лабиринт шипов ⚠️⚠️                  │
│ (слалом между шипами)                    │
│   💰 💰 💰 (3 монеты в лабиринте)       │
│        ↓                                  │
│ ║ движущаяся платформа ║ (вверх-вниз)   │
│ ║ (трудный тайминг)    ║                │
│        ↓                                  │
│ 🟠 Радиус падения 🟠 (узкий)            │
│ (много шипов снизу!)                     │
│   💰 💰 💰 💰 (4 монеты)                │
│        ↓                                  │
│ ⚡⚡ Двойной ускоритель (диагональ)      │
│    (летим на огромную скорость!)         │
│        ↓                                  │
│ 📦 Платформа-прыгалка (много разных)   │
│    (паркур элемент)                      │
│   💰 💰 💰 💰 💰 (5 монет)              │
│        ↓                                  │
│ 🌊 Финальная лава (очень узкая) 🌊      │
│    (одноразовый прыжок!)                 │
│        ↓                                  │
│ ❤️❤️ Две аптечки (понадобятся!)          │
│        ↓                                  │
│ 🏆 ФИНИШ (финальный скачок!)            │
└──────────────────────────────────────────┘
```

---

## ⚙️ Примеры Конфигураций Компонентов

### Конфигурация 1: Для Начинающих

```csharp
// PlayerController
public float speed = 50;

// JumpController
public float jumpForce = 10;
public float groundDrag = 5;
public float airDrag = 2;

// PlayerHealth
public float maxHealth = 100;

// GameManager
public int coinsRequiredToWin = 10;

// SpikeHazard
public float damageAmount = 50;
public float knockbackForce = 15;

// LavaHazard
public float damageAmount = 30;
public float damageInterval = 0.5;

// RampAccelerator
public float accelerationForce = 40;
public Vector3 accelerationDirection = Vector3.up;
```

### Конфигурация 2: Среднее

```csharp
// PlayerController
public float speed = 70;

// JumpController
public float jumpForce = 12;
public float groundDrag = 5;
public float airDrag = 2;

// PlayerHealth
public float maxHealth = 75;

// GameManager
public int coinsRequiredToWin = 15;

// SpikeHazard
public float damageAmount = 75;
public float knockbackForce = 20;

// LavaHazard
public float damageAmount = 50;
public float damageInterval = 0.4;

// RampAccelerator
public float accelerationForce = 50;
public Vector3 accelerationDirection = new Vector3(0, 0.5f, 1);
```

### Конфигурация 3: Сложное

```csharp
// PlayerController
public float speed = 90;

// JumpController
public float jumpForce = 15;
public float groundDrag = 4;
public float airDrag = 2;

// PlayerHealth
public float maxHealth = 50;

// GameManager
public int coinsRequiredToWin = 20;

// SpikeHazard
public float damageAmount = 100;
public float knockbackForce = 25;

// LavaHazard
public float damageAmount = 75;
public float damageInterval = 0.3;

// RampAccelerator
public float accelerationForce = 80;
public Vector3 accelerationDirection = new Vector3(0, 1, 1.5f);

// BoostPad (усиленный)
public float boostForce = 120;
public Vector3 boostDirection = Vector3.up;

// MovingPlatform (быстрая)
public float moveSpeed = 4;
public float pauseDuration = 0.5f;
```

---

## 🎯 Примеры Расстановки Элементов

### Образец 1: Простая прямая

```
START
  ↓
□ □ □ □  (прямая линия, в центре)
  ↓
💰 💰 💰
  ↓
⚡
  ↓
🏁 FINISH
```

### Образец 2: Лабиринт

```
START
  ↓
  ⚠️⚠️
  □ □  (зигзаг)
 ⚠️⚠️
  □ □
  ⚠️⚠️
  ↓
💰 💰 (в центре лабиринта)
  ↓
🏁 FINISH
```

### Образец 3: Высотный

```
        🏁
        ↑
    □ ⚡ (высоко)
    ↑
💰💰💰   (в воздухе)
    ↑
    □   (ускоритель)
    ↑
💰💰💰
    ↑
START
```

### Образец 4: Полоса препятствий

```
START
  ↓
⚠️⚠️⚠️  (острова из шипов)
  ↓
🟧🟧🟧  (лава)
  ↓
║ движущиеся платформы ║
  ↓
⚡ ⚡   (двойной ускоритель)
  ↓
💰💰💰
  ↓
❤️ ❤️  (аптечки в конце)
  ↓
🏁 FINISH
```

---

## 📊 Таблица Масштабирования Сложности

| Параметр | Easy | Medium | Hard |
|----------|------|--------|------|
| Player Speed | 50 | 70 | 90 |
| Jump Force | 10 | 12 | 15 |
| Max Health | 100 | 75 | 50 |
| Coins to Win | 10 | 15 | 20 |
| Spike Damage | 50 | 75 | 100 |
| Lava Damage | 30 | 50 | 75 |
| Boost Force | 40 | 50 | 80 |
| Platform Speed | 2 | 3 | 4 |
| Time Limit | Нет | 10 мин | 5 мин |

---

## 🎨 Примеры с Materials

### Лава (красная)
```
Material: Red
Metallic: 0.5
Smoothness: 0.3
Emission: красный (яркий)
```

### Шипы (черные)
```
Material: Dark Gray
Metallic: 0.8
Smoothness: 0.2
Emission: черный
```

### Монеты (золотые)
```
Material: Gold/Yellow
Metallic: 1.0
Smoothness: 0.8
Emission: желтый (слегка)
```

### Платформы (синие)
```
Material: Blue
Metallic: 0.3
Smoothness: 0.7
```

### Ускорители (зеленые)
```
Material: Green
Metallic: 0.2
Smoothness: 0.6
Emission: зеленый
```

---

## 🏁 Типичная структура успешного уровня

1. **Легкий старт** (1-2 платформы)
2. **Первые монеты** (2-3 видимые монеты)
3. **Первое препятствие** (лава ИЛИ шипы, не оба)
4. **Средняя сложность** (комбинация препятствий)
5. **Основной контент** (большая часть монет)
6. **Финальный вызов** (самое сложное)
7. **Финишная линия** (относительно безопасно)

---

## 💾 Сохранение Конфигурации

Чтобы сохранить конфигурацию уровня:

1. Создайте новую сцену (Ctrl+Shift+N)
2. Настройте все элементы
3. Ctrl+S чтобы сохранить
4. Назовите Level1, Level2 и т.д.

```
Scenes/
├─ SampleScene.unity (тестовая)
├─ Level_Easy.unity
├─ Level_Medium.unity
├─ Level_Hard.unity
└─ BonusLevel.unity
```

---

## 🧪 Тестирование Уровня

Чеклист перед публикацией:

- [ ] Все монеты собираемы
- [ ] Нет невозможных прыжков
- [ ] Урон уместен (не слишком мало, не слишком много)
- [ ] Финиш достижим
- [ ] Нет зависания игрока (no clipping)
- [ ] Камера хорошо видит всё
- [ ] Время разумное для сложности
- [ ] Есть аптечки в нужных местах

---

## 🎓 Советы для Проектирования

1. **Начните просто** - легче всегда можно усложнить
2. **Тестируйте сами** - узнайте, сколько времени нужно
3. **Добавьте разнообразие** - не только одни шипы
4. **Дайте игроку передышку** - между вызовами
5. **Визуальный feedback** - цвета для разных опасностей
6. **Подсказки** - стрелки или свечение для пути
7. **Баланс** - достаточно монет для прогресса

---

*Этот файл поможет вам создавать уровни разного уровня сложности!*
