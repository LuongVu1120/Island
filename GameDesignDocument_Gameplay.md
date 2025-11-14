# GAME DESIGN DOCUMENT - GAMEPLAY SYSTEMS
## Game: Đảo Hoang - Cuộc Sinh Tồn

---

## 📋 MỤC LỤC

1. [Hệ thống Sinh tồn (Survival System)](#1-hệ-thống-sinh-tồn-survival-system)
2. [Hệ thống Xây dựng (Building System)](#2-hệ-thống-xây-dựng-building-system)
3. [Hệ thống Chế tạo (Crafting System)](#3-hệ-thống-chế-tạo-crafting-system)
4. [Hệ thống NPC và Quản lý nhân vật](#4-hệ-thống-npc-và-quản-lý-nhân-vật)
5. [Hệ thống Nhiệm vụ (Quest System)](#5-hệ-thống-nhiệm-vụ-quest-system)
6. [Hệ thống Kỹ năng (Skill System)](#6-hệ-thống-kỹ-năng-skill-system)
7. [Hệ thống Tài nguyên (Resource System)](#7-hệ-thống-tài-nguyên-resource-system)
8. [Hệ thống Thời gian và Thời tiết](#8-hệ-thống-thời-gian-và-thời-tiết)
9. [Hệ thống UI/UX](#9-hệ-thống-uiux)

---

## 1. HỆ THỐNG SINH TỒN (SURVIVAL SYSTEM)

### 1.1. Tổng quan
Hệ thống sinh tồn là cốt lõi của gameplay, yêu cầu người chơi quản lý các nhu cầu cơ bản để sống sót.

### 1.2. Các chỉ số sinh tồn

#### **Hunger (Đói)**
- **Giá trị:** 0-100 (100 = no đủ, 0 = chết đói)
- **Giảm dần:** -1 mỗi 5 phút (có thể thay đổi theo hoạt động)
- **Ảnh hưởng:**
  - 80-100: Bình thường
  - 50-79: Giảm 10% sức mạnh và sức bền
  - 20-49: Giảm 25% sức mạnh và sức bền, di chuyển chậm hơn
  - 0-19: Giảm 50% tất cả chỉ số, nguy cơ ngất xỉu
  - 0: Chết
- **Cách tăng:**
  - Ăn thức ăn (tùy loại tăng khác nhau)
  - Bữa ăn nấu chín tăng nhiều hơn thức ăn sống

#### **Thirst (Khát)**
- **Giá trị:** 0-100 (100 = đủ nước, 0 = chết khát)
- **Giảm dần:** -1 mỗi 3 phút (nhanh hơn Hunger)
- **Ảnh hưởng:**
  - 80-100: Bình thường
  - 50-79: Giảm 15% sức bền
  - 20-49: Giảm 30% sức bền, di chuyển chậm hơn
  - 0-19: Giảm 50% tất cả chỉ số, nguy cơ ngất xỉu
  - 0: Chết
- **Cách tăng:**
  - Uống nước (nước sạch tăng nhiều hơn nước bẩn)
  - Nước từ suối, mưa, hoặc nước đã lọc

#### **Fatigue (Mệt mỏi)**
- **Giá trị:** 0-100 (100 = tỉnh táo, 0 = kiệt sức)
- **Giảm dần:** 
  - -1 mỗi 2 phút khi hoạt động
  - -0.5 mỗi 2 phút khi nghỉ ngơi
- **Ảnh hưởng:**
  - 80-100: Bình thường
  - 50-79: Giảm 15% tốc độ và sức mạnh
  - 20-49: Giảm 30% tất cả chỉ số, nguy cơ ngất xỉu
  - 0-19: Không thể hoạt động, phải nghỉ ngơi
  - 0: Ngất xỉu
- **Cách tăng:**
  - Ngủ (trên giường tăng nhanh hơn trên đất)
  - Nghỉ ngơi (ngồi, nằm)

#### **Health (Sức khỏe)**
- **Giá trị:** 0-100 (100 = khỏe mạnh, 0 = chết)
- **Giảm khi:**
  - Bị thương (vật lý, bệnh tật)
  - Hunger/Thirst = 0
  - Ngã từ cao
  - Bị tấn công
- **Ảnh hưởng:**
  - 80-100: Bình thường
  - 50-79: Giảm 10% tất cả chỉ số
  - 20-49: Giảm 25% tất cả chỉ số, di chuyển chậm
  - 0-19: Nguy kịch, cần điều trị ngay
  - 0: Chết
- **Cách tăng:**
  - Tự hồi phục theo thời gian (chậm)
  - Dùng thuốc, băng gạc
  - Được bác sĩ chữa trị

#### **Morale (Tinh thần)**
- **Giá trị:** 0-100 (100 = vui vẻ, 0 = tuyệt vọng)
- **Giảm khi:**
  - Hunger/Thirst/Fatigue thấp
  - Bị thương
  - Mất người thân
  - Xung đột
  - Thời tiết xấu
- **Tăng khi:**
  - Ăn uống đầy đủ
  - Nghỉ ngơi tốt
  - Hoàn thành nhiệm vụ
  - Hoạt động giải trí
  - Tương tác tích cực với NPC
- **Ảnh hưởng:**
  - 80-100: Tăng 10% hiệu quả làm việc
  - 50-79: Bình thường
  - 20-49: Giảm 15% hiệu quả làm việc
  - 0-19: Giảm 30% hiệu quả, có thể từ chối làm việc
  - 0: Tuyệt vọng, có thể tự tử (game over)

### 1.3. Bệnh tật và Thương tích

#### **Các loại bệnh:**
- **Cảm lạnh:** Do ướt, lạnh → Giảm Health, Fatigue
- **Sốt:** Do nhiễm trùng → Giảm Health nhanh
- **Ngộ độc:** Do ăn thức ăn hỏng → Giảm Health, Hunger
- **Kiệt sức:** Do làm việc quá sức → Giảm Fatigue, Health

#### **Các loại thương tích:**
- **Vết cắt:** Do công cụ, vật sắc → Giảm Health
- **Gãy xương:** Do ngã, va chạm → Giảm Health, di chuyển chậm
- **Bỏng:** Do lửa → Giảm Health
- **Vết cắn:** Do động vật → Giảm Health, có thể nhiễm trùng

#### **Điều trị:**
- **Tự điều trị:** Dùng thuốc, băng gạc (hiệu quả thấp)
- **Bác sĩ điều trị:** Hiệu quả cao, nhanh hơn
- **Thảo dược:** Có thể chữa một số bệnh

### 1.4. Cơ chế chết
- **Chết khi:**
  - Health = 0
  - Hunger = 0 trong 24 giờ
  - Thirst = 0 trong 12 giờ
  - Rơi từ độ cao quá lớn
  - Bị tấn công đến chết
- **Khi chết:**
  - Game Over (nếu không có save)
  - Hoặc Load lại từ checkpoint
  - Hoặc NPC khác có thể cứu (nếu gần)

---

## 2. HỆ THỐNG XÂY DỰNG (BUILDING SYSTEM)

### 2.1. Tổng quan
Người chơi có thể xây dựng các công trình để cải thiện cuộc sống và phát triển làng.

### 2.2. Các loại công trình

#### **Nhà ở (Housing)**
- **Lều tạm thời:**
  - Tài nguyên: 10 Gỗ, 5 Dây thừng, 5 Lá cọ
  - Thời gian: 5 phút
  - Chức năng: Trú ẩn cơ bản, giảm Fatigue khi ngủ
  - Sức chứa: 1 người
  
- **Nhà gỗ nhỏ:**
  - Tài nguyên: 50 Gỗ, 20 Dây thừng, 30 Lá cọ, 10 Đá
  - Thời gian: 30 phút
  - Chức năng: Trú ẩn tốt, giảm Fatigue nhiều, có thể lưu trữ
  - Sức chứa: 2-3 người
  
- **Nhà gỗ lớn:**
  - Tài nguyên: 100 Gỗ, 50 Dây thừng, 60 Lá cọ, 30 Đá
  - Thời gian: 60 phút
  - Chức năng: Trú ẩn tốt, giảm Fatigue nhiều, lưu trữ lớn
  - Sức chứa: 4-6 người
  
- **Nhà kiên cố:**
  - Tài nguyên: 150 Gỗ, 80 Dây thừng, 100 Lá cọ, 50 Đá, 20 Kim loại
  - Thời gian: 120 phút
  - Chức năng: Trú ẩn tốt nhất, chống bão, lưu trữ lớn
  - Sức chứa: 6-8 người

#### **Cơ sở hạ tầng (Infrastructure)**
- **Nhà bếp:**
  - Tài nguyên: 30 Gỗ, 15 Đá, 5 Kim loại
  - Thời gian: 20 phút
  - Chức năng: Nấu ăn, tăng hiệu quả thức ăn
  
- **Kho chứa:**
  - Tài nguyên: 40 Gỗ, 20 Đá
  - Thời gian: 25 phút
  - Chức năng: Lưu trữ tài nguyên, bảo quản thức ăn
  
- **Nhà vệ sinh:**
  - Tài nguyên: 20 Gỗ, 10 Đá
  - Thời gian: 15 phút
  - Chức năng: Cải thiện Morale, vệ sinh
  
- **Nhà tắm:**
  - Tài nguyên: 25 Gỗ, 15 Đá, 5 Kim loại
  - Thời gian: 20 phút
  - Chức năng: Cải thiện Morale, Health

#### **Sản xuất (Production)**
- **Xưởng rèn:**
  - Tài nguyên: 50 Gỗ, 30 Đá, 20 Kim loại, 10 Than
  - Thời gian: 60 phút
  - Chức năng: Chế tạo công cụ kim loại
  
- **Xưởng mộc:**
  - Tài nguyên: 40 Gỗ, 20 Đá
  - Thời gian: 30 phút
  - Chức năng: Chế tạo đồ gỗ
  
- **Vườn rau:**
  - Tài nguyên: 20 Gỗ (hàng rào), 10 Hạt giống
  - Thời gian: 15 phút
  - Chức năng: Trồng rau, cung cấp thức ăn
  
- **Chuồng trại:**
  - Tài nguyên: 50 Gỗ, 30 Dây thừng
  - Thời gian: 40 phút
  - Chức năng: Nuôi động vật (cừu, chó)

#### **Phòng thủ (Defense)**
- **Hàng rào:**
  - Tài nguyên: 30 Gỗ, 10 Dây thừng
  - Thời gian: 20 phút
  - Chức năng: Bảo vệ khỏi động vật
  
- **Tháp canh:**
  - Tài nguyên: 80 Gỗ, 40 Đá
  - Thời gian: 90 phút
  - Chức năng: Quan sát, cảnh báo sớm

#### **Đặc biệt (Special)**
- **Nhà họp:**
  - Tài nguyên: 60 Gỗ, 30 Đá
  - Thời gian: 45 phút
  - Chức năng: Tổ chức họp, cải thiện Morale
  
- **Khu vực giải trí:**
  - Tài nguyên: 40 Gỗ, 20 Đá
  - Thời gian: 30 phút
  - Chức năng: Cải thiện Morale, giải trí

### 2.3. Quy trình xây dựng

1. **Chọn vị trí:**
   - Người chơi chọn vị trí trên bản đồ
   - Hệ thống kiểm tra xem vị trí có hợp lệ không
   - Hiển thị preview của công trình

2. **Kiểm tra tài nguyên:**
   - Kiểm tra xem có đủ tài nguyên không
   - Nếu không đủ, hiển thị thiếu gì

3. **Bắt đầu xây dựng:**
   - Người chơi hoặc NPC bắt đầu xây
   - Hiển thị thanh tiến trình
   - Có thể hủy bỏ (mất một phần tài nguyên)

4. **Hoàn thành:**
   - Công trình được hoàn thành
   - Có thể sử dụng ngay
   - Có thể nâng cấp sau

### 2.4. Nâng cấp công trình
- Mỗi công trình có thể nâng cấp 1-2 lần
- Nâng cấp tăng chức năng và hiệu quả
- Cần tài nguyên và thời gian

### 2.5. Sửa chữa
- Công trình có thể bị hư hại (bão, thời gian)
- Cần sửa chữa để tiếp tục sử dụng
- Sửa chữa tốn ít tài nguyên hơn xây mới

---

## 3. HỆ THỐNG CHẾ TẠO (CRAFTING SYSTEM)

### 3.1. Tổng quan
Người chơi có thể chế tạo công cụ, vũ khí, đồ dùng từ tài nguyên thu thập được.

### 3.2. Cây kỹ năng chế tạo

#### **Công cụ cơ bản (Basic Tools)**
- **Dao đá:**
  - Tài nguyên: 2 Đá, 1 Dây thừng
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Cắt, chặt cơ bản
  
- **Rìu đá:**
  - Tài nguyên: 3 Đá, 1 Gỗ, 1 Dây thừng
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Chặt gỗ
  
- **Cuốc đá:**
  - Tài nguyên: 2 Đá, 1 Gỗ, 1 Dây thừng
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Đào đất, trồng trọt

#### **Công cụ nâng cao (Advanced Tools)**
- **Dao kim loại:**
  - Tài nguyên: 1 Kim loại, 1 Gỗ
  - Kỹ năng: Chế tạo trung bình, Xưởng rèn
  - Chức năng: Cắt tốt hơn
  
- **Rìu kim loại:**
  - Tài nguyên: 2 Kim loại, 1 Gỗ
  - Kỹ năng: Chế tạo trung bình, Xưởng rèn
  - Chức năng: Chặt gỗ nhanh hơn
  
- **Xẻng:**
  - Tài nguyên: 1 Kim loại, 1 Gỗ
  - Kỹ năng: Chế tạo trung bình, Xưởng rèn
  - Chức năng: Đào đất tốt hơn

#### **Vũ khí (Weapons)**
- **Gậy:**
  - Tài nguyên: 1 Gỗ dài
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Vũ khí cơ bản
  
- **Cung tên:**
  - Tài nguyên: 1 Gỗ dẻo, 1 Dây thừng, 5 Mũi tên (đá)
  - Kỹ năng: Chế tạo trung bình
  - Chức năng: Săn bắt từ xa
  
- **Giáo:**
  - Tài nguyên: 1 Gỗ dài, 1 Kim loại
  - Kỹ năng: Chế tạo trung bình, Xưởng rèn
  - Chức năng: Vũ khí tấn công

#### **Đồ dùng (Items)**
- **Băng gạc:**
  - Tài nguyên: 2 Vải
  - Kỹ năng: Y tế cơ bản
  - Chức năng: Chữa vết thương
  
- **Thuốc:**
  - Tài nguyên: 3 Thảo dược
  - Kỹ năng: Y tế trung bình
  - Chức năng: Chữa bệnh
  
- **Rổ:**
  - Tài nguyên: 10 Dây thừng
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Thu thập, mang vác

#### **Đồ dùng đặc biệt (Special Items)**
- **Đuốc:**
  - Tài nguyên: 1 Gỗ, 1 Vải, 1 Dầu (từ động vật)
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Chiếu sáng
  
- **La bàn:**
  - Tài nguyên: 1 Kim loại, 1 Khoáng sản đặc biệt
  - Kỹ năng: Chế tạo nâng cao
  - Chức năng: Định hướng
  
- **Bản đồ:**
  - Tài nguyên: 1 Giấy (từ vỏ cây), 1 Than
  - Kỹ năng: Chế tạo cơ bản
  - Chức năng: Ghi chép bản đồ

### 3.3. Quy trình chế tạo

1. **Chọn công thức:**
   - Người chơi mở menu chế tạo
   - Chọn công thức muốn chế tạo
   - Xem yêu cầu tài nguyên và kỹ năng

2. **Kiểm tra điều kiện:**
   - Kiểm tra tài nguyên
   - Kiểm tra kỹ năng
   - Kiểm tra công cụ/cơ sở cần thiết (nếu có)

3. **Bắt đầu chế tạo:**
   - Người chơi hoặc NPC bắt đầu chế tạo
   - Hiển thị thanh tiến trình
   - Có thể hủy bỏ (mất tài nguyên)

4. **Hoàn thành:**
   - Item được tạo ra
   - Tự động vào inventory
   - Có thể sử dụng ngay

### 3.4. Recipe System
- **Recipe cơ bản:** Mở sẵn
- **Recipe nâng cao:** Cần học từ sách, NPC, hoặc khám phá
- **Recipe đặc biệt:** Cần khám phá hoặc hoàn thành nhiệm vụ

### 3.5. Quality System
- **Chất lượng:** Thô → Trung bình → Tốt → Xuất sắc
- **Ảnh hưởng:**
  - Độ bền
  - Hiệu quả sử dụng
  - Giá trị (nếu có trade)
- **Yếu tố:**
  - Kỹ năng của người chế tạo
  - Chất lượng tài nguyên
  - Công cụ sử dụng

---

## 4. HỆ THỐNG NPC VÀ QUẢN LÝ NHÂN VẬT

### 4.1. Tổng quan
Người chơi quản lý các NPC trong nhóm, phân công nhiệm vụ và phát triển mối quan hệ.

### 4.2. AI Behavior

#### **Trạng thái NPC:**
- **Idle:** Nghỉ ngơi, không làm gì
- **Working:** Đang làm việc
- **Eating:** Đang ăn
- **Sleeping:** Đang ngủ
- **Socializing:** Đang tương tác với NPC khác
- **Exploring:** Đang khám phá

#### **Nhu cầu NPC:**
- NPC cũng có Hunger, Thirst, Fatigue, Health, Morale
- Tự động ăn, uống, nghỉ ngơi khi cần
- Có thể bị bệnh, thương tích

#### **Hành vi tự động:**
- Tự động làm việc khi được phân công
- Tự động nghỉ ngơi khi mệt
- Tự động tìm thức ăn khi đói
- Tự động tương tác với NPC khác

### 4.3. Task Assignment System

#### **Phân công nhiệm vụ:**
- **Thu thập:**
  - Thu thập gỗ, đá, tài nguyên
  - Đánh bắt cá
  - Săn bắt
  
- **Xây dựng:**
  - Xây dựng công trình
  - Sửa chữa công trình
  
- **Sản xuất:**
  - Trồng trọt
  - Chế tạo
  - Nấu ăn
  
- **Chăm sóc:**
  - Chăm sóc người bệnh
  - Chăm sóc động vật
  - Dạy học

#### **Ưu tiên nhiệm vụ:**
- Người chơi có thể đặt ưu tiên
- NPC sẽ làm nhiệm vụ ưu tiên trước
- Có thể đặt nhiều nhiệm vụ cho một NPC

### 4.4. Relationship System

#### **Mối quan hệ:**
- **Với người chơi:** 0-100
  - Tăng khi: Hoàn thành nhiệm vụ, giúp đỡ, tương tác tích cực
  - Giảm khi: Bỏ bê, xung đột, quyết định sai
  
- **Giữa các NPC:** 0-100
  - Tăng khi: Làm việc cùng nhau, tương tác tích cực
  - Giảm khi: Xung đột, cạnh tranh

#### **Ảnh hưởng:**
- Mối quan hệ cao: NPC làm việc hiệu quả hơn, tự nguyện giúp đỡ
- Mối quan hệ thấp: NPC có thể từ chối làm việc, gây xung đột

### 4.5. Skill Progression cho NPC
- NPC cũng có kỹ năng
- Kỹ năng tăng khi làm việc
- NPC có kỹ năng cao làm việc hiệu quả hơn

### 4.6. Dialogue System
- NPC có dialogue tùy theo:
  - Mối quan hệ
  - Tình huống
  - Thời gian trong ngày
  - Sự kiện đang xảy ra

---

## 5. HỆ THỐNG NHIỆM VỤ (QUEST SYSTEM)

### 5.1. Tổng quan
Hệ thống nhiệm vụ hướng dẫn người chơi và phát triển cốt truyện.

### 5.2. Các loại nhiệm vụ

#### **Main Quest (Nhiệm vụ chính):**
- Bắt buộc để tiến cốt truyện
- Có thể có nhiều bước
- Phần thưởng lớn

#### **Side Quest (Nhiệm vụ phụ):**
- Tùy chọn
- Thường liên quan đến NPC
- Phần thưởng nhỏ hơn

#### **Daily Quest (Nhiệm vụ hàng ngày):**
- Lặp lại mỗi ngày
- Phần thưởng nhỏ
- Giúp duy trì gameplay

### 5.3. Cấu trúc nhiệm vụ

#### **Quest Structure:**
```
Quest {
  ID: Unique identifier
  Name: Tên nhiệm vụ
  Description: Mô tả
  Type: Main/Side/Daily
  Objectives: [
    {
      Description: "Mô tả mục tiêu"
      Type: Collect/Build/Kill/Talk/GoTo
      Target: Object/NPC/Location
      Quantity: Số lượng
      Status: Incomplete/Complete
    }
  ]
  Rewards: {
    Experience: Số EXP
    Items: Danh sách items
    Reputation: Điểm danh tiếng
  }
  Status: NotStarted/InProgress/Completed/Failed
}
```

### 5.4. Quest Tracking
- Hiển thị trong UI
- Có thể xem chi tiết
- Có thể đánh dấu hoàn thành tự động hoặc thủ công

### 5.5. Quest Rewards
- **Experience:** Tăng level, kỹ năng
- **Items:** Vật phẩm hữu ích
- **Reputation:** Tăng mối quan hệ
- **Unlock:** Mở khóa nội dung mới

---

## 6. HỆ THỐNG KỸ NĂNG (SKILL SYSTEM)

### 6.1. Tổng quan
Người chơi phát triển kỹ năng thông qua thực hành và học hỏi.

### 6.2. Các nhóm kỹ năng

#### **Survival Skills (Kỹ năng sinh tồn):**
- **Thu thập (Gathering):**
  - Cấp độ: 1-10
  - Tăng khi: Thu thập tài nguyên
  - Hiệu quả: Tăng tốc độ và số lượng thu thập
  
- **Săn bắt (Hunting):**
  - Cấp độ: 1-10
  - Tăng khi: Săn bắt động vật
  - Hiệu quả: Tăng tỷ lệ thành công, giảm thời gian
  
- **Đánh bắt (Fishing):**
  - Cấp độ: 1-10
  - Tăng khi: Đánh bắt cá
  - Hiệu quả: Tăng số lượng cá, giảm thời gian

#### **Crafting Skills (Kỹ năng chế tạo):**
- **Chế tạo cơ bản (Basic Crafting):**
  - Cấp độ: 1-10
  - Tăng khi: Chế tạo đồ vật
  - Hiệu quả: Tăng chất lượng, giảm thời gian
  
- **Rèn (Smithing):**
  - Cấp độ: 1-10
  - Tăng khi: Rèn kim loại
  - Hiệu quả: Tăng chất lượng, mở khóa recipe mới
  
- **Mộc (Carpentry):**
  - Cấp độ: 1-10
  - Tăng khi: Làm đồ gỗ
  - Hiệu quả: Tăng chất lượng, mở khóa recipe mới

#### **Building Skills (Kỹ năng xây dựng):**
- **Xây dựng (Construction):**
  - Cấp độ: 1-10
  - Tăng khi: Xây dựng công trình
  - Hiệu quả: Giảm thời gian, tăng độ bền

#### **Combat Skills (Kỹ năng chiến đấu):**
- **Vũ khí cận chiến (Melee):**
  - Cấp độ: 1-10
  - Tăng khi: Chiến đấu
  - Hiệu quả: Tăng sát thương, giảm thời gian tấn công
  
- **Vũ khí tầm xa (Ranged):**
  - Cấp độ: 1-10
  - Tăng khi: Sử dụng cung tên
  - Hiệu quả: Tăng độ chính xác, sát thương

#### **Social Skills (Kỹ năng xã hội):**
- **Lãnh đạo (Leadership):**
  - Cấp độ: 1-10
  - Tăng khi: Ra quyết định, quản lý nhóm
  - Hiệu quả: Tăng hiệu quả làm việc của NPC
  
- **Giao tiếp (Communication):**
  - Cấp độ: 1-10
  - Tăng khi: Tương tác với NPC
  - Hiệu quả: Tăng mối quan hệ, giảm xung đột

#### **Special Skills (Kỹ năng đặc biệt):**
- **Y tế (Medicine):**
  - Cấp độ: 1-10
  - Tăng khi: Chữa trị, học từ bác sĩ
  - Hiệu quả: Tăng hiệu quả chữa trị
  
- **Nông nghiệp (Farming):**
  - Cấp độ: 1-10
  - Tăng khi: Trồng trọt
  - Hiệu quả: Tăng sản lượng, giảm thời gian

### 6.3. Experience và Leveling
- **Experience (EXP):**
  - Kiếm được khi: Làm việc, hoàn thành nhiệm vụ, học hỏi
  - Tăng kỹ năng tương ứng
  
- **Level:**
  - Tổng level = trung bình tất cả kỹ năng
  - Level cao mở khóa nội dung mới

### 6.4. Skill Unlock
- **Tự động:** Khi đạt level nhất định
- **Học từ NPC:** NPC dạy kỹ năng
- **Học từ sách:** Đọc sách hướng dẫn
- **Khám phá:** Phát hiện trong game

### 6.5. Skill Effects
- Mỗi level tăng hiệu quả 5-10%
- Một số kỹ năng có bonus đặc biệt ở level cao
- Kỹ năng cao có thể mở khóa recipe/công trình mới

---

## 7. HỆ THỐNG TÀI NGUYÊN (RESOURCE SYSTEM)

### 7.1. Tổng quan
Quản lý tài nguyên thu thập, lưu trữ và sử dụng.

### 7.2. Các loại tài nguyên

#### **Tài nguyên cơ bản:**
- **Gỗ (Wood):**
  - Thu thập: Chặt cây
  - Sử dụng: Xây dựng, chế tạo, nhiên liệu
  - Lưu trữ: Có thể xếp chồng
  
- **Đá (Stone):**
  - Thu thập: Đào đá, nhặt đá
  - Sử dụng: Xây dựng, chế tạo
  - Lưu trữ: Có thể xếp chồng
  
- **Kim loại (Metal):**
  - Thu thập: Khai thác, tìm trong tàu đắm
  - Sử dụng: Chế tạo công cụ, vũ khí
  - Lưu trữ: Có thể xếp chồng

#### **Tài nguyên thực phẩm:**
- **Thịt (Meat):**
  - Thu thập: Săn bắt động vật
  - Sử dụng: Ăn, nấu ăn
  - Bảo quản: Có thể phơi khô, muối
  
- **Cá (Fish):**
  - Thu thập: Đánh bắt
  - Sử dụng: Ăn, nấu ăn
  - Bảo quản: Có thể phơi khô, muối
  
- **Rau (Vegetables):**
  - Thu thập: Trồng trọt, hái
  - Sử dụng: Ăn, nấu ăn
  - Bảo quản: Có thể bảo quản lạnh

#### **Tài nguyên đặc biệt:**
- **Thảo dược (Herbs):**
  - Thu thập: Tìm trong rừng
  - Sử dụng: Chữa bệnh, chế tạo thuốc
  - Lưu trữ: Cần bảo quản đặc biệt
  
- **Hạt giống (Seeds):**
  - Thu thập: Tìm, thu hoạch
  - Sử dụng: Trồng trọt
  - Lưu trữ: Có thể xếp chồng

### 7.3. Inventory System
- **Giới hạn:**
  - Số lượng slot
  - Trọng lượng
  - Kích thước
  
- **Tổ chức:**
  - Phân loại tự động
  - Có thể sắp xếp thủ công
  - Tìm kiếm

### 7.4. Storage System
- **Kho chứa:**
  - Lưu trữ tài nguyên
  - Bảo quản thức ăn
  - Có thể truy cập từ nhiều nơi (nếu có hệ thống)
  
- **Bảo quản:**
  - Thức ăn có thể hỏng
  - Cần bảo quản đúng cách
  - Có thể phơi khô, muối, lạnh

### 7.5. Resource Gathering
- **Spawn:**
  - Tài nguyên spawn ở các vị trí cố định
  - Respawn sau một thời gian
  - Có thể cạn kiệt nếu khai thác quá mức
  
- **Thu thập:**
  - Cần công cụ phù hợp
  - Tốn thời gian
  - Tốn sức lực

---

## 8. HỆ THỐNG THỜI GIAN VÀ THỜI TIẾT

### 8.1. Thời gian
- **Chu kỳ ngày/đêm:**
  - 1 ngày game = 20 phút thực (có thể điều chỉnh)
  - Ban ngày: 12 giờ (10 phút)
  - Ban đêm: 12 giờ (10 phút)
  
- **Ảnh hưởng:**
  - Ban ngày: Dễ nhìn, dễ làm việc
  - Ban đêm: Tối, cần đuốc, nguy hiểm hơn

### 8.2. Thời tiết
- **Nắng:**
  - Bình thường
  - Tăng Thirst nhanh hơn
  
- **Mưa:**
  - Có thể thu thập nước
  - Giảm tầm nhìn
  - Có thể bị cảm lạnh
  
- **Bão:**
  - Rất nguy hiểm
  - Khó di chuyển
  - Có thể phá hủy công trình
  - Xảy ra trong mùa bão (Chapter 3)

### 8.3. Mùa (nếu có)
- **Mùa khô:**
  - Dễ thu thập
  - Ít mưa
  
- **Mùa mưa:**
  - Nhiều mưa
  - Khó khăn hơn
  
- **Mùa bão:**
  - Bão lớn
  - Rất nguy hiểm

---

## 9. HỆ THỐNG UI/UX

### 9.1. HUD (Heads-Up Display)
- **Thanh sinh tồn:**
  - Hunger
  - Thirst
  - Fatigue
  - Health
  - Morale
  
- **Mini map:**
  - Hiển thị vị trí
  - Điểm quan trọng
  
- **Thông tin nhanh:**
  - Thời gian
  - Thời tiết
  - Nhiệm vụ hiện tại

### 9.2. Menu chính
- **Inventory:**
  - Xem đồ vật
  - Sắp xếp
  - Sử dụng
  
- **Crafting:**
  - Xem recipe
  - Chế tạo
  
- **Building:**
  - Xem công trình
  - Xây dựng
  
- **Skills:**
  - Xem kỹ năng
  - Xem progress
  
- **Quest:**
  - Xem nhiệm vụ
  - Theo dõi tiến trình
  
- **NPC Management:**
  - Xem NPC
  - Phân công nhiệm vụ
  - Xem mối quan hệ

### 9.3. Dialogue UI
- **Hộp thoại:**
  - Hiển thị dialogue
  - Lựa chọn (nếu có)
  - Tên nhân vật
  - Avatar (nếu có)

### 9.4. Notification System
- **Thông báo:**
  - Hoàn thành nhiệm vụ
  - Cảnh báo (Hunger/Thirst thấp)
  - Sự kiện quan trọng

---

## 📊 BALANCING NOTES

### Tài nguyên
- Không quá dễ hoặc quá khó thu thập
- Cần cân bằng giữa nhu cầu và cung cấp

### Thời gian
- Không quá nhanh hoặc quá chậm
- Đủ thời gian để làm việc và nghỉ ngơi

### Độ khó
- Tăng dần theo chapter
- Có thể điều chỉnh trong settings

---

**Kết thúc Game Design Document - Gameplay Systems**

