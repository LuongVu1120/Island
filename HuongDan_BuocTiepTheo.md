# HƯỚNG DẪN BƯỚC TIẾP THEO
## Game: Đảo Hoang - Cuộc Sinh Tồn

---

## ✅ ĐÃ HOÀN THÀNH

1. ✅ Kịch bản đầy đủ (4 chapters)
2. ✅ Storyboard và Dialogue
3. ✅ Game Design Document
4. ✅ Technical Design Document
5. ✅ Core Systems code (GameManager, EventManager, etc.)
6. ✅ Managers code (Resource, Building, NPC, Quest, Time, Weather, Save/Load)
7. ✅ Player Systems code
8. ✅ Đã sửa các lỗi compilation

---

## 🎯 BƯỚC TIẾP THEO - SETUP TRONG UNITY

### BƯỚC 1: Setup GameManager và Scene (Ưu tiên cao)

#### 1.1. Tạo GameManager GameObject
1. Mở Unity Editor
2. Trong Hierarchy, tạo GameObject mới: **GameManager**
3. Add Component các script sau:
   - `GameManager`
   - `ResourceManager`
   - `BuildingManager`
   - `NPCManager`
   - `QuestManager`
   - `TimeManager`
   - `WeatherManager`
   - `SaveLoadManager`
   - `EventManager` (sẽ tự tạo vì là Singleton)

#### 1.2. Tạo GameSettings ScriptableObject
1. Right-click trong Project window
2. Create > Game > Settings > GameSettings
3. Đặt tên: `GameSettings`
4. Điều chỉnh các settings:
   - Day Duration: 1200 (20 phút)
   - Days Per Season: 30
   - Hunger Decay Rate: 0.2
   - Thirst Decay Rate: 0.33
   - Fatigue Decay Rate: 0.5
   - Auto Save Interval: 300 (5 phút)
5. Kéo GameSettings vào GameManager component (field Settings)

#### 1.3. Setup Scene
1. Mở scene `SampleScene` hoặc tạo scene mới
2. Đảm bảo có:
   - Main Camera
   - Directional Light
   - GameManager GameObject (đã setup ở trên)

---

### BƯỚC 2: Setup Player (Ưu tiên cao)

#### 2.1. Tạo Player GameObject
1. Tạo GameObject mới: **Player**
2. Add Component:
   - `CharacterController`
   - `PlayerController`
3. Setup CharacterController:
   - Center: (0, 1, 0)
   - Radius: 0.5
   - Height: 2
   - Step Offset: 0.3
   - Slope Limit: 45

#### 2.2. Setup Camera
1. Chọn Main Camera
2. Đặt vị trí phù hợp (ví dụ: x=0, y=5, z=-10)
3. Rotate để nhìn xuống Player
4. (Tùy chọn) Tạo script CameraFollow để camera theo Player

#### 2.3. Test Player Movement
1. Play scene
2. Test di chuyển bằng WASD hoặc Arrow Keys
3. Test Sprint bằng Left Shift
4. Kiểm tra Console để xem các Manager đã khởi tạo chưa

---

### BƯỚC 3: Tạo UI Cơ Bản (Ưu tiên trung bình)

#### 3.1. Tạo Canvas
1. Right-click trong Hierarchy > UI > Canvas
2. Setup Canvas:
   - Render Mode: Screen Space - Overlay
   - Canvas Scaler: Scale With Screen Size

#### 3.2. Tạo HUD (Heads-Up Display)
1. Tạo Panel: **HUD**
2. Tạo các Text/Image cho:
   - **Hunger Bar** (Slider hoặc Image fill)
   - **Thirst Bar**
   - **Fatigue Bar**
   - **Health Bar**
   - **Morale Bar**
   - **Time Display** (Text)
   - **Day Display** (Text)

#### 3.3. Tạo Script UI Manager
1. Tạo script: `UIManager.cs`
2. Kết nối với SurvivalStats để hiển thị
3. Update UI mỗi frame hoặc khi stats thay đổi

#### 3.4. Tạo Menu System
1. Tạo Panel: **MainMenu**
2. Tạo các Button:
   - New Game
   - Load Game
   - Settings
   - Quit
3. Tạo script: `MenuManager.cs` để xử lý

---

### BƯỚC 4: Test Các Hệ Thống (Ưu tiên cao)

#### 4.1. Test Resource System
```csharp
// Trong một script test hoặc trong GameManager Start()
// Test add resource
GameManager.Instance.ResourceManager.AddResource(ResourceType.Wood, 10);
GameManager.Instance.ResourceManager.AddResource(ResourceType.Stone, 5);

// Test remove resource
bool success = GameManager.Instance.ResourceManager.RemoveResource(ResourceType.Wood, 3);
Debug.Log($"Remove wood: {success}, Remaining: {GameManager.Instance.ResourceManager.GetResource(ResourceType.Wood)}");
```

#### 4.2. Test Time System
- Play scene và quan sát Console
- Kiểm tra TimeManager có chạy không
- Xem Day có tăng không sau mỗi 20 phút

#### 4.3. Test Weather System
- Kiểm tra WeatherManager có thay đổi weather không
- Xem Console log khi weather thay đổi

#### 4.4. Test Survival Stats
- Play scene và quan sát stats giảm dần
- Test ăn uống (nếu có UI button)
- Kiểm tra events có trigger không

---

### BƯỚC 5: Tạo Assets Cơ Bản hoặc Placeholder (Ưu tiên trung bình)

#### 5.1. Player Model
- Sử dụng Unity Primitive (Capsule) làm placeholder
- Hoặc import model từ Asset Store (miễn phí)

#### 5.2. Ground/Environment
- Tạo Plane làm ground
- Thêm texture hoặc material cơ bản
- Tạo một số trees/rocks làm placeholder

#### 5.3. Building Prefabs
- Tạo các GameObject đơn giản cho buildings
- Sử dụng Cube, Cylinder làm placeholder
- Tạo Prefab cho từng loại building

---

### BƯỚC 6: Hoàn Thiện Các Hệ Thống Còn Thiếu (Ưu tiên trung bình)

#### 6.1. NPC System
- [ ] Tạo NPC prefabs
- [ ] Implement NPC AI behavior
- [ ] Tạo Task system hoàn chỉnh
- [ ] Tạo Dialogue system

#### 6.2. Quest System
- [ ] Tạo QuestDatabase ScriptableObject
- [ ] Tạo một số quest mẫu
- [ ] Tạo Quest UI
- [ ] Implement quest tracking

#### 6.3. Building System
- [ ] Tạo BuildingDatabase ScriptableObject
- [ ] Tạo building data cho các loại building
- [ ] Tạo Building Placement UI
- [ ] Implement building preview

#### 6.4. Resource System
- [ ] Tạo Resource Spawners
- [ ] Implement resource gathering
- [ ] Tạo Storage system
- [ ] Tạo Resource UI

#### 6.5. Save/Load System
- [ ] Hoàn thiện save data structures
- [ ] Implement load all game data
- [ ] Tạo Save/Load UI
- [ ] Test save/load

---

### BƯỚC 7: Tạo Gameplay Loop Cơ Bản (Ưu tiên cao)

#### 7.1. Resource Gathering
- Tạo các GameObject có thể thu thập (trees, rocks)
- Implement interaction system
- Khi player nhấn E, thu thập resource

#### 7.2. Basic Building
- Tạo UI để chọn building type
- Implement building placement
- Test xây dựng một building đơn giản

#### 7.3. Survival Loop
- Player cần ăn uống để sống
- Tạo cách để player kiếm thức ăn
- Test survival mechanics

---

## 📋 CHECKLIST THEO THỨ TỰ ƯU TIÊN

### Phase 1: Core Setup (Làm ngay)
- [ ] Setup GameManager và tất cả Managers
- [ ] Tạo GameSettings ScriptableObject
- [ ] Setup Player với CharacterController
- [ ] Test các hệ thống cơ bản hoạt động
- [ ] Tạo HUD cơ bản (hiển thị stats)

### Phase 2: Basic Gameplay (Sau Phase 1)
- [ ] Tạo resource gathering cơ bản
- [ ] Tạo building placement cơ bản
- [ ] Test survival loop
- [ ] Tạo menu system

### Phase 3: Content (Sau Phase 2)
- [ ] Tạo NPCs và AI cơ bản
- [ ] Tạo quests đầu tiên
- [ ] Tạo buildings database
- [ ] Tạo resources spawners

### Phase 4: Polish (Sau Phase 3)
- [ ] Hoàn thiện UI
- [ ] Thêm sound effects
- [ ] Thêm visual effects
- [ ] Balancing gameplay

---

## 🛠️ SCRIPTS CẦN TẠO THÊM

### 1. UIManager.cs
```csharp
// Quản lý tất cả UI elements
// Update HUD, Menu, etc.
```

### 2. MenuManager.cs
```csharp
// Quản lý Main Menu
// New Game, Load Game, Settings
```

### 3. CameraFollow.cs
```csharp
// Camera theo Player
// Smooth follow, rotation
```

### 4. ResourceSpawner.cs
```csharp
// Spawn resources trên map
// Respawn sau một thời gian
```

### 5. Interactable.cs
```csharp
// Base class cho objects có thể tương tác
// Trees, Rocks, NPCs, etc.
```

---

## 🎮 TESTING CHECKLIST

### Test Core Systems
- [ ] GameManager khởi tạo đúng
- [ ] Tất cả Managers khởi tạo không lỗi
- [ ] EventManager hoạt động
- [ ] ResourceManager add/remove resource đúng
- [ ] TimeManager chạy và tăng day
- [ ] WeatherManager thay đổi weather

### Test Player
- [ ] Player di chuyển được
- [ ] Player có thể sprint
- [ ] Survival stats giảm dần
- [ ] Player có thể tương tác (nếu có)

### Test UI
- [ ] HUD hiển thị đúng stats
- [ ] Menu hoạt động
- [ ] Buttons click được

---

## 📝 GHI CHÚ QUAN TRỌNG

1. **Luôn test sau mỗi bước** - Đừng làm quá nhiều thứ cùng lúc
2. **Sử dụng Debug.Log** - Để kiểm tra code chạy đúng không
3. **Tạo Prefabs** - Cho các objects sẽ dùng lại nhiều lần
4. **Organize Hierarchy** - Giữ scene gọn gàng, dễ quản lý
5. **Commit thường xuyên** - Nếu dùng Git, commit sau mỗi feature hoàn thành

---

## 🚀 BẮT ĐẦU NGAY

**Bước đầu tiên bạn nên làm:**
1. Mở Unity Editor
2. Tạo GameManager GameObject
3. Add tất cả Manager components
4. Tạo GameSettings ScriptableObject
5. Play scene và kiểm tra Console

Sau đó tiếp tục với các bước tiếp theo!

---

**Chúc bạn thành công! 🎮**

