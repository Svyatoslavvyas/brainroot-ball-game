# ⚡ Rolling Ball Game - Финальный Чеклист Установки

## 🚀 ФАЗА 1: Подготовка (5 минут)

### Шаг 1: Скачайте все файлы ✅

```
✓ Все 14 скриптов в Assets/Script/
✓ Все документации в корень проекта
✓ Никакие старые файлы не удалены
```

### Шаг 2: Откройте сцену ✅

```
File → Open Scene
↓
Assets/Scenes/SampleScene.unity
↓
Нажмите Open
```

### Шаг 3: Проверьте структуру ✅

```
Hierarchy должна иметь:
✓ Player (с Rigidbody)
✓ Ground (платформы)
✓ Camera Main
✓ Canvas (для UI)

Если чего-то нет → создайте вручную
```

---

## 🎮 ФАЗА 2: Player Setup (5 минут)

### Шаг 1: Выберите Player ✅

```
Нажмите на мячик в Hierarchy
↓
Проверьте Inspector (должны быть компоненты)
```

### Шаг 2: Установите тег "Player" ✅

```
Inspector → Tag dropdown (вверху справа)
↓
Выберите "Player" или создайте новый
↓
Apply
```

### Шаг 3: Проверьте Rigidbody ✅

```
Должен быть компонент Rigidbody
Параметры:
  Mass: 1
  Drag: 0.05
  Angular Drag: 0.05
  Freeze Rotation Z: ✓
```

### Шаг 4: Проверьте Collider ✅

```
Должен быть SphereCollider
Параметры:
  Is Trigger: ✗ (НЕ триггер!)
  Radius: 0.5
```

### Шаг 5: Добавьте новые скрипты ✅

```
Inspector → Add Component
↓
Введите "JumpController"
↓
Add
↓
Повторите для "PlayerHealth"
```

### Шаг 6: Настройте параметры ✅

```
JumpController:
  Jump Force: 10-12
  Ground Drag: 5
  Air Drag: 2

PlayerHealth:
  Max Health: 100
```

---

## 🎨 ФАЗА 3: UI Setup (5 минут)

### Шаг 1: Создайте Canvas ✅

```
Hierarchy → Right-click
↓
UI → Canvas
↓
Переименуйте на "GameUICanvas"
```

### Шаг 2: Добавьте текстовые элементы ✅

```
Выберите Canvas в Hierarchy
↓
Right-click → UI → Text - TextMeshPro
↓
Создайте 3 текста:
  ✓ CoinText
  ✓ TimerText  
  ✓ HealthText
  ✓ LevelCompleteText

Позиционируйте в нужных местах (углы)
```

### Шаг 3: Добавьте Health Slider ✅

```
Выберите Canvas
↓
Right-click → UI → Slider
↓
Переименуйте на "HealthBar"
↓
Позиционируйте справа на экране
```

### Шаг 4: Настройте Slider ✅

```
Выберите HealthBar
↓
Inspector → Slider
  Min Value: 0
  Max Value: 100
  Value: 100
  Whole Numbers: ✓
```

---

## 🎮 ФАЗА 4: GameManager Setup (3 минуты)

### Шаг 1: Создайте пустой объект ✅

```
Hierarchy → Right-click → Create Empty
↓
Переименуйте на "GameManager"
```

### Шаг 2: Добавьте скрипт ✅

```
Выберите GameManager
↓
Inspector → Add Component → GameManager
```

### Шаг 3: Свяжите UI элементы ✅

```
Выберите GameManager в Hierarchy
↓
Inspector → найдите поля GameManager
  Coin Text: перетащите CoinText из Hierarchy
  Timer Text: перетащите TimerText
  Level Complete Text: перетащите LevelCompleteText
  
Coins Required To Win: 10
```

### Шаг 4: Свяжите UI для PlayerHealth ✅

```
Выберите Player в Hierarchy
↓
Найдите компонент PlayerHealth
  Health Bar: перетащите HealthBar из Hierarchy
  Health Text: перетащите HealthText
```

---

## 🎁 ФАЗА 5: Добавьте Монеты (5 минут)

### Шаг 1: Создайте монету ✅

```
Hierarchy → Right-click → 3D Object → Sphere
↓
Переименуйте на "Coin"
↓
Scale: 0.5, 0.5, 0.5
↓
Position: (0, 1, 0)
```

### Шаг 2: Добавьте материал ✅

```
Выберите Coin
↓
Inspector → Mesh Renderer
↓ 
Создайте новый Material (желтого цвета)
↓
Перетащите на Coin
```

### Шаг 3: Добавьте скрипт ✅

```
Выберите Coin
↓
Add Component → CoinPickup
```

### Шаг 4: Скопируйте монету ✅

```
Выберите Coin
↓
Ctrl+D (копировать) 9 раз
↓
Разместите по сцене (нужно 10 монет минимум)
```

---

## 🚨 ФАЗА 6: Добавьте Опасности (5 минут)

### Шаг 1: Создайте Лаву ✅

```
Hierarchy → Right-click → 3D Object → Cube
↓
Переименуйте на "Lava"
↓
Scale: (5, 1, 5)
↓
Position: (x, y, z) выбранной позиции
↓
Материал: красный
```

### Шаг 2: Добавьте скрипт ✅

```
Выберите Lava
↓
Add Component → LavaHazard
↓
Параметры:
  Damage Amount: 50
  Damage Interval: 0.5
```

### Шаг 3: Создайте Шипы ✅

```
Hierarchy → Right-click → 3D Object → Cube
↓
Переименуйте на "Spikes"
↓
Scale: (3, 1, 1)
↓
Position: выбранной позиции
↓
Материал: темно-серый
```

### Шаг 4: Добавьте скрипт ✅

```
Выберите Spikes
↓
Add Component → SpikeHazard
↓
Параметры:
  Damage Amount: 100
  Knockback Force: 20
```

---

## ⚡ ФАЗА 7: Добавьте Ускорители (3 минуты)

### Шаг 1: Создайте Рампу ✅

```
Hierarchy → Right-click → 3D Object → Cube
↓
Переименуйте на "Ramp"
↓
Scale: (2, 1, 4)
↓
Rotation: (45, 0, 0) - наклонить
↓
Position: выбранной позиции
↓
Материал: зеленый
```

### Шаг 2: Добавьте скрипт ✅

```
Выберите Ramp
↓
Add Component → RampAccelerator
↓
Параметры:
  Acceleration Force: 50
  Acceleration Direction: (0, 0.5, 1)
```

---

## 🏁 ФАЗА 8: Финиш (2 минуты)

### Шаг 1: Создайте Финиш ✅

```
Hierarchy → Right-click → 3D Object → Cube
↓
Переименуйте на "Finish"
↓
Scale: (3, 1, 3)
↓
Position: конца уровня
↓
Материал: золотой/белый
```

### Шаг 2: Добавьте скрипт ✅

```
Выберите Finish
↓
Add Component → LevelFinish
```

---

## ✅ ФАЗА 9: ФИНАЛЬНАЯ ПРОВЕРКА (2 минуты)

### Проверьте все элементы:

```
✓ Player имеет:
  ├─ JumpController
  ├─ PlayerHealth
  ├─ PlayerController (существующий)
  ├─ Rigidbody (не kinematic)
  ├─ SphereCollider (не триггер)
  └─ Тег "Player"

✓ GameManager в сцене с:
  ├─ GameManager скриптом
  ├─ Связанными UI элементами
  └─ Правильными параметрами

✓ UI Canvas имеет:
  ├─ CoinText
  ├─ TimerText
  ├─ HealthText
  ├─ HealthBar (Slider)
  └─ LevelCompleteText

✓ Монеты (x10+):
  ├─ CoinPickup скрипт
  ├─ Желтый материал
  └─ Разбросаны по сцене

✓ Опасности:
  ├─ Lava (LavaHazard)
  ├─ Spikes (SpikeHazard)
  └─ Коллайдеры установлены как триггеры

✓ Ускорители:
  ├─ Ramp (RampAccelerator)
  ├─ Направление установлено
  └─ Финиш (LevelFinish)

✓ Нет красных ошибок в Console
```

---

## 🎮 ФАЗА 10: ТЕСТИРОВАНИЕ (1-2 минуты)

### Нажмите Play ✅

```
Editor → Play (или Ctrl+P)
```

### Проверьте функционал:

```
✓ WASD → Движение работает?
✓ Space → Прыжок работает?
✓ Монета → Можно собрать?
✓ Счетчик → Обновился?
✓ Таймер → Отсчитывает?
✓ Health → Показывает HP?
✓ Лава → Наносит урон?
✓ Шипы → Наносят урон?
✓ R → Перезагружает?
✓ ESC → Выходит?

Если ВСЁ ОК → ✨ ГОТОВО! ✨
```

---

## 🐛 Если Что-то Не Работает

### Проблема: "Ошибка в Console"
```
1. Откройте Console (Ctrl+Shift+C)
2. Прочитайте сообщение об ошибке
3. Найдите файл с ошибкой
4. Проверьте синтаксис
5. Сохраните (Ctrl+S)
6. Вернитесь в Unity
```

### Проблема: "Не видно UI"
```
1. Проверьте что Canvas видим
2. Проверьте Position текстов
3. Проверьте Size текстов
4. Проверьте что текст не белый на белом фоне
5. Проверьте что Canvas не сзади camera
```

### Проблема: "Мячик не собирает монеты"
```
1. Проверьте тег "Player"
2. Проверьте GameManager в сцене
3. Проверьте CoinPickup на монете
4. Посмотрите Console на ошибки
```

### Проблема: "Не могу прыгать"
```
1. Проверьте JumpController на Player
2. Проверьте что Rigidbody не kinematic
3. Проверьте что Collider не триггер
4. Увеличьте Jump Force
```

---

## 📚 ДЛЯ ДОПОЛНИТЕЛЬНОЙ ПОМОЩИ

```
Читайте файлы в этом порядке:

1. НАЧНИ_ОТСЮДА.md ← ПРОЧИТАЙТЕ ПЕРВЫМ!
2. SETUP_GUIDE_RU.md ← Подробно
3. SCRIPTS_REFERENCE.md ← Справочник
4. LEVEL_EXAMPLES.md ← Примеры уровней
5. ARCHITECTURE.md ← Как всё устроено
6. BEST_PRACTICES.md ← Советы профессионалов
7. INTEGRATION_GUIDE.md ← Для интеграции
```

---

## ✨ ГОТОВО!

Если все пункты чеклиста ✓, то ваша игра готова к:
- 🎮 Тестированию
- 🎨 Настройке уровней
- 🚀 Развитию

**Поздравляем! Ваша Rolling Ball Game полностью установлена!** 🎉

---

## 📊 Статистика Времени Установки

```
Фаза 1: Подготовка       ~5 минут
Фаза 2: Player Setup      ~5 минут
Фаза 3: UI Setup          ~5 минут
Фаза 4: GameManager       ~3 минуты
Фаза 5: Монеты            ~5 минут
Фаза 6: Опасности         ~5 минут
Фаза 7: Ускорители        ~3 минуты
Фаза 8: Финиш             ~2 минуты
Фаза 9: Проверка          ~2 минуты
Фаза 10: Тестирование     ~2 минуты

ИТОГО: ~37 минут
```

---

**Начните прямо сейчас! ⚡**

*После установки откройте НАЧНИ_ОТСЮДА.md для следующих шагов*
