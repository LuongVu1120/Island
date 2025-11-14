# HƯỚNG DẪN KHẮC PHỤC LỖI "CAN'T ADD SCRIPT"

## 🔴 Lỗi: "Can't add script component 'GameManager' because the script class cannot be found"

---

## ✅ CÁC BƯỚC KHẮC PHỤC

### Bước 1: Kiểm tra Console trong Unity

1. Mở **Console** window (Window > General > Console)
2. Kiểm tra xem có **lỗi compilation** (màu đỏ) nào không
3. Nếu có lỗi, sửa tất cả lỗi trước

### Bước 2: Force Recompile Scripts

1. Trong Unity, nhấn **Ctrl + R** (hoặc Cmd + R trên Mac)
2. Hoặc: **Assets > Refresh** (hoặc **Assets > Reimport All**)
3. Đợi Unity compile lại tất cả scripts

### Bước 3: Kiểm tra tên file và class

Đảm bảo:
- **Tên file:** `GameManager.cs`
- **Tên class:** `GameManager`
- **Namespace:** Không có namespace (hoặc đúng namespace)

### Bước 4: Kiểm tra script có trong đúng folder không

- File phải ở: `Assets/Scripts/Core/GameManager.cs`
- Đảm bảo file `.meta` cũng có (Unity tự tạo)

### Bước 5: Kiểm tra lỗi trong GameManager.cs

Mở file `Assets/Scripts/Core/GameManager.cs` và đảm bảo:
- Không có lỗi syntax
- Tất cả using statements đúng
- Class kế thừa từ `Singleton<GameManager>` (đúng)

### Bước 6: Xóa Library folder (nếu cần)

Nếu vẫn không được:
1. Đóng Unity
2. Xóa folder `Library` trong project
3. Mở lại Unity (sẽ mất thời gian reimport)

### Bước 7: Kiểm tra Script Execution Order

1. Edit > Project Settings > Script Execution Order
2. Đảm bảo không có conflict

---

## 🔧 CÁCH THỬ KHÁC

### Cách 1: Kéo thả trực tiếp
1. Mở Project window
2. Tìm file `GameManager.cs` trong `Assets/Scripts/Core/`
3. **Kéo thả** file vào GameObject "GameManager" trong Hierarchy
4. Hoặc kéo vào Inspector của GameObject

### Cách 2: Add Component bằng tên
1. Chọn GameObject "GameManager"
2. Trong Inspector, click **Add Component**
3. Gõ "GameManager" vào ô tìm kiếm
4. Chọn script từ danh sách

### Cách 3: Tạo script mới và copy code
1. Right-click trong Project > Create > C# Script
2. Đặt tên: `GameManager`
3. Mở file và copy toàn bộ code từ `GameManager.cs` hiện tại
4. Save và đợi Unity compile

---

## ⚠️ LƯU Ý QUAN TRỌNG

1. **Đợi Unity compile xong** - Nhìn vào góc dưới bên phải, đợi spinner biến mất
2. **Không có lỗi compilation** - Tất cả lỗi phải được sửa trước
3. **File .meta phải có** - Unity tự tạo, nhưng nếu thiếu có thể gây vấn đề
4. **Tên class phải khớp tên file** - `GameManager.cs` phải có class `GameManager`

---

## 🐛 DEBUG

Nếu vẫn không được, thử:

1. **Tạo script test đơn giản:**
```csharp
using UnityEngine;

public class TestScript : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Test script works!");
    }
}
```

2. Thêm script test này vào GameObject
3. Nếu script test hoạt động → Vấn đề ở GameManager
4. Nếu script test không hoạt động → Vấn đề ở Unity setup

---

## 📝 CHECKLIST

- [ ] Console không có lỗi compilation (chỉ có warning thì OK)
- [ ] Đã refresh/reimport scripts
- [ ] Tên file = Tên class
- [ ] File ở đúng vị trí
- [ ] Không có namespace conflict
- [ ] Unity đã compile xong (spinner biến mất)

---

**Sau khi làm các bước trên, thử add GameManager lại!**

