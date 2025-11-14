# SCRIPTS DOCUMENTATION
## Game: Đảo Hoang - Cuộc Sinh Tồn

---

## 📁 CẤU TRÚC THƯ MỤC

```
Scripts/
├── Core/
│   ├── Singleton.cs          # Base singleton class
│   ├── EventManager.cs       # Event system
│   ├── GameManager.cs        # Main game manager
│   └── GameSettings.cs       # Game settings ScriptableObject
├── Managers/
│   ├── ResourceManager.cs    # Resource management
│   ├── BuildingManager.cs    # Building system
│   ├── NPCManager.cs         # NPC management
│   ├── QuestManager.cs       # Quest system
│   ├── TimeManager.cs        # Time and day/night cycle
│   ├── WeatherManager.cs     # Weather system
│   └── SaveLoadManager.cs    # Save/Load system
├── Player/
│   ├── PlayerController.cs   # Player movement and control
│   └── SurvivalStats.cs     # Survival statistics
└── Building/
    └── Building.cs           # Building class
```

---

## 🚀 SETUP HƯỚNG DẪN

### Bước 1: Tạo GameManager GameObject

1. Trong Unity, tạo một GameObject mới tên "GameManager"
2. Add Component: `GameManager`
3. GameManager sẽ tự động tìm và khởi tạo các Manager khác

### Bước 2: Setup các Manager

Các Manager sẽ tự động được tìm và khởi tạo bởi GameManager. Nếu không tìm thấy, GameManager sẽ tự tạo.

**Hoặc bạn có thể thủ công:**
1. Add Component các Manager vào GameManager GameObject:
   - ResourceManager
   - BuildingManager
   - NPCManager
   - QuestManager
   - TimeManager
   - WeatherManager
   - SaveLoadManager

### Bước 3: Tạo GameSettings

1. Right-click trong Project window
2. Create > Game > Settings > GameSettings
3. Điều chỉnh các settings theo ý muốn
4. Assign vào GameManager

### Bước 4: Tạo Player (Isometric 2D)

**Cách 1: Tự động (Khuyến nghị)**
- Vào menu: **Game → Setup Player**
- Script sẽ tự động tạo:
  - Player với tất cả components cần thiết
  - Isometric Camera với góc nhìn 30° nghiêng, 45° xoay
  - Ground test để test ngay

**Cách 2: Thủ công**
1. Tạo GameObject mới tên "Player" và gán tag "Player"
2. Add Component: `Rigidbody2D`
   - Gravity Scale: 0 (isometric không cần gravity, hoặc 2 nếu muốn có jump)
   - Freeze Rotation Z
   - Collision Detection: Continuous
   - Interpolation: Interpolate
3. Add Component: `CapsuleCollider2D` (hoặc `BoxCollider2D`)
   - Size: (0.5, 2)
   - Offset: (0, 1)
4. Add Component: `PlayerInput`
   - Actions: chọn `InputSystem_Actions.inputactions`
   - Default Map: `Player`
   - Behavior: `Invoke C# Events`
5. Add Component: `PlayerController`
   - Enable Jump: false (isometric thường không cần)
6. Tạo child object `GroundCheck` đặt dưới chân, gán vào field `groundCheck`
7. Setup Isometric Camera:
   - Chọn Main Camera
   - Add Component: `IsometricCameraController`
   - Gán Player vào field `Target`
   - Camera sẽ tự động follow với góc nhìn isometric
8. Đảm bảo có `Ground` (Sprite/Tilemap) với `Collider2D` được gán vào layer "Ground"

**Lưu ý Isometric:**
- Di chuyển 4 hướng (WASD hoặc mũi tên)
- Camera orthographic, xoay 45° và nghiêng 30°
- Sprite sẽ tự động xoay theo hướng di chuyển

### Bước 5: Test

1. Play scene
2. Kiểm tra Console để xem các Manager đã khởi tạo chưa
3. Test các chức năng cơ bản

---

## 📝 CÁC HỆ THỐNG ĐÃ IMPLEMENT

### ✅ Core Systems
- [x] Singleton Pattern
- [x] EventManager
- [x] GameManager
- [x] GameSettings

### ✅ Managers
- [x] ResourceManager
- [x] BuildingManager
- [x] NPCManager (basic)
- [x] QuestManager (basic)
- [x] TimeManager
- [x] WeatherManager
- [x] SaveLoadManager

### ✅ Player Systems
- [x] PlayerController
- [x] SurvivalStats

### ✅ Building Systems
- [x] Building class

---

## 🔧 CẦN HOÀN THIỆN

### NPC System
- [ ] NPC AI behavior
- [ ] Task system hoàn chỉnh
- [ ] Relationship system
- [ ] Dialogue system

### Quest System
- [ ] Quest database (ScriptableObject)
- [ ] Quest UI
- [ ] Quest tracking

### Building System
- [ ] Building database (ScriptableObject)
- [ ] Building placement UI
- [ ] Building preview

### Resource System
- [ ] Resource spawners
- [ ] Resource gathering
- [ ] Storage system

### Save/Load System
- [ ] Complete save data structures
- [ ] Load all game data
- [ ] Save/Load UI

### UI Systems
- [ ] HUD (Health, Hunger, etc.)
- [ ] Inventory UI
- [ ] Building UI
- [ ] Quest UI
- [ ] Menu system

---

## 🎮 SỬ DỤNG

### ResourceManager
```csharp
// Add resource
GameManager.Instance.ResourceManager.AddResource(ResourceType.Wood, 10);

// Remove resource
bool success = GameManager.Instance.ResourceManager.RemoveResource(ResourceType.Wood, 5);

// Check resource
int wood = GameManager.Instance.ResourceManager.GetResource(ResourceType.Wood);
```

### EventManager
```csharp
// Subscribe to event
EventManager.Instance.Subscribe(GameEvents.RESOURCE_CHANGED, OnResourceChanged);

// Trigger event
EventManager.Instance.Trigger(GameEvents.RESOURCE_CHANGED, resourceData);

// Unsubscribe
EventManager.Instance.Unsubscribe(GameEvents.RESOURCE_CHANGED, OnResourceChanged);
```

### TimeManager
```csharp
// Get current time
int day = GameManager.Instance.TimeManager.CurrentDay;
TimeOfDay timeOfDay = GameManager.Instance.TimeManager.TimeOfDay;
string timeString = GameManager.Instance.TimeManager.GetTimeString();
```

### BuildingManager
```csharp
// Check if can build
bool canBuild = GameManager.Instance.BuildingManager.CanBuild(BuildingType.SmallHouse, position);

// Start building
Building building = GameManager.Instance.BuildingManager.StartBuilding(BuildingType.SmallHouse, position);
```

---

## 📚 TÀI LIỆU THAM KHẢO

- Technical Design Document: `TechnicalDesignDocument.md`
- Game Design Document: `GameDesignDocument_Gameplay.md`
- Game Design Document - World: `GameDesignDocument_TheGioi.md`

---

## ⚠️ LƯU Ý

- Tất cả các Manager cần được khởi tạo trước khi sử dụng
- Sử dụng EventManager để giao tiếp giữa các hệ thống
- Save/Load system chưa hoàn chỉnh, cần implement thêm
- NPC và Quest system chỉ có cấu trúc cơ bản, cần phát triển thêm

---

**Last Updated:** [Current Date]

