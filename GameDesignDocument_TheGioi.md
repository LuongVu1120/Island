# GAME DESIGN DOCUMENT - THIẾT KẾ THẾ GIỚI
## Game: Đảo Hoang - Cuộc Sinh Tồn

---

## 📋 MỤC LỤC

1. [Tổng quan đảo](#1-tổng-quan-đảo)
2. [Bản đồ đảo và các khu vực](#2-bản-đồ-đảo-và-các-khu-vực)
3. [Hệ thống tài nguyên](#3-hệ-thống-tài-nguyên)
4. [Động vật và hệ sinh thái](#4-động-vật-và-hệ-sinh-thái)
5. [Điểm quan trọng và Landmarks](#5-điểm-quan-trọng-và-landmarks)
6. [Địa hình và môi trường](#6-địa-hình-và-môi-trường)
7. [Thời tiết và khí hậu](#7-thời-tiết-và-khí-hậu)

---

## 1. TỔNG QUAN ĐẢO

### 1.1. Thông tin cơ bản
- **Tên:** Đảo Hoang (tạm thời, người chơi có thể đặt tên)
- **Vị trí:** Vùng biển Đông Nam Á (giữa Việt Nam, Brunei, Malaysia, Philippines)
- **Diện tích:** Khoảng 50-70 km²
- **Hình dạng:** Hình bầu dục, kéo dài theo hướng Bắc-Nam
- **Độ cao:** Từ mực nước biển đến 450m (đỉnh núi cao nhất)

### 1.2. Đặc điểm địa lý
- **Bờ biển:** Dài khoảng 25-30 km
- **Rừng:** Chiếm 40% diện tích
- **Đồi núi:** Chiếm 30% diện tích
- **Bãi biển:** Chiếm 10% diện tích
- **Đầm lầy:** Chiếm 5% diện tích
- **Thung lũng:** Chiếm 10% diện tích
- **Sông suối:** 3 con suối chính, nhiều suối nhỏ

### 1.3. Lịch sử
- Từng có cộng đồng người bản địa sinh sống (50-100 năm trước)
- Bỏ hoang do bão lớn và tài nguyên cạn kiệt
- Để lại nhiều dấu tích: nhà cửa, công cụ, sách vở

---

## 2. BẢN ĐỒ ĐẢO VÀ CÁC KHU VỰC

### 2.1. Bản đồ tổng quan

```
                    [ĐỒI NÚI TRUNG TÂM]
                         (450m)
                            |
        [RỪNG RẬM]    [THUNG LŨNG ẨN]    [RỪNG RẬM]
        PHÍA BẮC      (Giữa núi)         PHÍA ĐÔNG
            |                              |
    [BÃI BIỂN]  [LÀNG CŨ]  [ĐẦM LẦY]  [BÃI BIỂN]
    PHÍA BẮC    (Trung tâm)  PHÍA TÂY   PHÍA NAM
            |                              |
        [BÃI BIỂN BẮC]              [BÃI BIỂN NAM]
        (Nơi bắt đầu)                (Tàu đắm)
```

### 2.2. Các khu vực chính

#### **KHU VỰC 1: BÃI BIỂN BẮC (Starting Area)**
- **Vị trí:** Phía Bắc đảo
- **Kích thước:** 200m x 50m
- **Đặc điểm:**
  - Cát trắng, mịn
  - Rừng dừa phía sau
  - Nơi người chơi bắt đầu (lên đảo)
  - Thuyền vỡ trôi dạt vào đây
  
- **Tài nguyên:**
  - Dừa (nhiều)
  - Vật dụng từ thuyền vỡ
  - Cá gần bờ
  - Cát (có thể dùng xây dựng)
  
- **Động vật:**
  - Cua biển
  - Chim biển
  - Có thể có rùa biển (hiếm)
  
- **Điểm quan trọng:**
  - Điểm spawn chính
  - Thuyền vỡ (có thể thu thập vật dụng)
  - Rừng dừa (nước dừa, lá dừa)

#### **KHU VỰC 2: LÀNG CŨ (Old Village)**
- **Vị trí:** Trung tâm đảo, gần bờ biển
- **Kích thước:** 300m x 200m
- **Đặc điểm:**
  - Ngôi làng đổ nát
  - Một số nhà còn khung gỗ
  - Vườn cây ăn quả hoang dại
  - Con đường mòn cũ
  
- **Tài nguyên:**
  - Hạt giống (nhiều loại)
  - Công cụ cũ (có thể sửa)
  - Sách hướng dẫn sinh tồn
  - Lưới đánh cá (rách, có thể sửa)
  - Thuyền nhỏ (hỏng, có thể sửa)
  - Đồ dùng rèn
  - Gỗ từ nhà đổ nát
  
- **Động vật:**
  - Ít (động vật tránh khu vực có người)
  
- **Điểm quan trọng:**
  - Nhà cửa có thể sửa chữa
  - Kho chứa cũ
  - Xưởng rèn cũ
  - Thư viện nhỏ (sách)
  - Bến thuyền cũ

#### **KHU VỰC 3: RỪNG RẬM PHÍA BẮC**
- **Vị trí:** Phía Bắc đảo, sau bãi biển
- **Kích thước:** 2km x 1.5km
- **Đặc điểm:**
  - Rừng nguyên sinh, rậm rạp
  - Cây cao, tối tăm
  - Nhiều tầng thực vật
  - Dễ lạc đường
  
- **Tài nguyên:**
  - Gỗ (nhiều, nhiều loại)
  - Thảo dược (nhiều loại)
  - Nấm (ăn được và độc)
  - Trái cây hoang dại
  - Dây leo (làm dây thừng)
  - Đá (ít)
  
- **Động vật:**
  - Heo rừng (nguy hiểm)
  - Nai (có thể săn)
  - Khỉ (không nguy hiểm)
  - Chim (nhiều loại)
  - Rắn (một số độc)
  - Côn trùng (muỗi, vắt)
  
- **Điểm quan trọng:**
  - Hang động nhỏ (khoáng sản)
  - Cây thuốc quý hiếm
  - Dấu tích người xưa (hiếm)

#### **KHU VỰC 4: ĐỒI NÚI TRUNG TÂM**
- **Vị trí:** Trung tâm đảo
- **Kích thước:** 1.5km x 1.5km
- **Độ cao:** 200m - 450m
- **Đặc điểm:**
  - Đồi núi cao
  - Địa hình hiểm trở
  - Có thể nhìn toàn cảnh đảo
  - Thời tiết thay đổi nhanh
  
- **Tài nguyên:**
  - Đá (nhiều)
  - Khoáng sản (kim loại, đá quý)
  - Nước suối (từ trên núi)
  - Thảo dược núi
  - Gỗ (ít, cây nhỏ)
  
- **Động vật:**
  - Dê núi (có thể săn)
  - Chim săn mồi
  - Rắn (một số độc)
  
- **Điểm quan trọng:**
  - Hang động lớn (bí mật đảo)
  - Điểm quan sát (nhìn toàn cảnh)
  - Bia đá cổ (lịch sử đảo)
  - Suối nước ngọt (từ trên núi)

#### **KHU VỰC 5: BÃI BIỂN PHÍA NAM**
- **Vị trí:** Phía Nam đảo
- **Kích thước:** 300m x 80m
- **Đặc điểm:**
  - Bãi biển rộng, cát mịn
  - Nhiều san hô
  - Sóng lớn hơn phía Bắc
  - Dễ bị sóng cuốn
  
- **Tài nguyên:**
  - Hải sản (nhiều)
  - San hô (có thể dùng)
  - Vật dụng từ tàu đắm
  - Cát (có thể dùng)
  
- **Động vật:**
  - Cá (nhiều loại)
  - Cua biển
  - Tôm
  - Có thể có cá mập (hiếm, nguy hiểm)
  
- **Điểm quan trọng:**
  - Xác tàu đắm (vật dụng quý)
  - Hang động ven biển (trú ẩn)
  - Bãi san hô (nhiều cá)

#### **KHU VỰC 6: ĐẦM LẦY PHÍA TÂY**
- **Vị trí:** Phía Tây đảo
- **Kích thước:** 800m x 600m
- **Đặc điểm:**
  - Đầm lầy nguy hiểm
  - Dễ bị lún
  - Nhiều muỗi, côn trùng
  - Khó di chuyển
  
- **Tài nguyên:**
  - Cây lúa hoang (có thể thuần hóa)
  - Động vật đầm lầy
  - Thảo dược đầm lầy
  - Khoáng sản đặc biệt (hiếm)
  
- **Động vật:**
  - Cá đầm lầy
  - Ếch
  - Có thể có cá sấu (nguy hiểm, hiếm)
  - Rắn nước (một số độc)
  - Muỗi (nhiều, có thể gây bệnh)
  
- **Điểm quan trọng:**
  - Khu vực lúa hoang (quan trọng cho nông nghiệp)
  - Khoáng sản đặc biệt (hiếm)

#### **KHU VỰC 7: THUNG LŨNG ẨN**
- **Vị trí:** Giữa các ngọn núi, khó tìm
- **Kích thước:** 1km x 800m
- **Đặc điểm:**
  - Thung lũng ẩn giữa núi
  - Khí hậu ôn hòa
  - Đất đai màu mỡ
  - Nhiều tài nguyên
  - Có thể có nhóm người khác
  
- **Tài nguyên:**
  - Đất đai màu mỡ (tốt cho nông nghiệp)
  - Nước ngọt dồi dào
  - Gỗ (nhiều)
  - Thảo dược
  - Trái cây hoang dại
  
- **Động vật:**
  - Nai (nhiều)
  - Cừu (có thể thuần hóa)
  - Chim (nhiều loại)
  
- **Điểm quan trọng:**
  - Vườn cây ăn quả hoang dại
  - Nguồn nước ngọt dồi dào
  - Đất đai phù hợp cho nông nghiệp
  - Có thể có nhóm người khác (Chapter 2)

#### **KHU VỰC 8: RỪNG RẬM PHÍA ĐÔNG**
- **Vị trí:** Phía Đông đảo
- **Kích thước:** 1.5km x 1km
- **Đặc điểm:**
  - Tương tự rừng phía Bắc
  - Ít khám phá hơn
  - Có thể có bí mật
  
- **Tài nguyên:**
  - Gỗ
  - Thảo dược
  - Động vật
  
- **Động vật:**
  - Tương tự rừng phía Bắc
  
- **Điểm quan trọng:**
  - Có thể có bí mật (tùy thiết kế)

### 2.3. Sông suối

#### **SUỐI CHÍNH 1: Suối Bắc**
- **Vị trí:** Chảy từ núi xuống phía Bắc
- **Độ dài:** 2km
- **Đặc điểm:**
  - Nước ngọt, sạch
  - Chảy quanh năm
  - Có cá nhỏ
  
- **Tài nguyên:**
  - Nước ngọt
  - Cá nhỏ
  - Đá (ven suối)

#### **SUỐI CHÍNH 2: Suối Trung**
- **Vị trí:** Chảy từ núi xuống trung tâm
- **Độ dài:** 1.5km
- **Đặc điểm:**
  - Nước ngọt, sạch
  - Chảy qua làng cũ
  - Có cá
  
- **Tài nguyên:**
  - Nước ngọt
  - Cá
  - Đá

#### **SUỐI CHÍNH 3: Suối Nam**
- **Vị trí:** Chảy từ núi xuống phía Nam
- **Độ dài:** 2.5km
- **Đặc điểm:**
  - Nước ngọt, sạch
  - Chảy ra biển phía Nam
  - Có cá lớn hơn
  
- **Tài nguyên:**
  - Nước ngọt
  - Cá (lớn hơn)
  - Đá

---

## 3. HỆ THỐNG TÀI NGUYÊN

### 3.1. Tài nguyên cơ bản

#### **Gỗ (Wood)**
- **Loại:**
  - Gỗ thường (nhiều)
  - Gỗ cứng (ít, tốt hơn)
  - Gỗ quý (hiếm, rất tốt)
  
- **Spawn:**
  - Rừng: Nhiều, respawn sau 7 ngày
  - Thung lũng: Nhiều, respawn sau 7 ngày
  - Nơi khác: Ít, respawn sau 14 ngày
  
- **Công dụng:**
  - Xây dựng
  - Chế tạo
  - Nhiên liệu

#### **Đá (Stone)**
- **Loại:**
  - Đá thường (nhiều)
  - Đá cứng (ít, tốt hơn)
  - Đá quý (hiếm, đặc biệt)
  
- **Spawn:**
  - Đồi núi: Nhiều, respawn sau 10 ngày
  - Ven suối: Ít, respawn sau 7 ngày
  - Bãi biển: Ít, respawn sau 5 ngày
  
- **Công dụng:**
  - Xây dựng
  - Chế tạo công cụ
  - Vật liệu

#### **Kim loại (Metal)**
- **Loại:**
  - Sắt (thường)
  - Đồng (ít)
  - Vàng (hiếm, quý)
  
- **Spawn:**
  - Hang động: Nhiều, respawn sau 20 ngày
  - Tàu đắm: Nhiều (một lần)
  - Đồi núi: Ít, respawn sau 30 ngày
  
- **Công dụng:**
  - Chế tạo công cụ kim loại
  - Xây dựng công trình kiên cố

### 3.2. Tài nguyên thực phẩm

#### **Thịt (Meat)**
- **Nguồn:**
  - Heo rừng (nhiều thịt, nguy hiểm)
  - Nai (nhiều thịt, dễ săn)
  - Dê núi (ít thịt, khó săn)
  - Cừu (nhiều thịt, có thể thuần hóa)
  
- **Spawn:**
  - Rừng: Heo rừng, Nai (respawn sau 3 ngày)
  - Đồi núi: Dê núi (respawn sau 5 ngày)
  - Thung lũng: Cừu (respawn sau 4 ngày)

#### **Cá (Fish)**
- **Loại:**
  - Cá nhỏ (nhiều, ít thịt)
  - Cá vừa (nhiều, thịt vừa)
  - Cá lớn (ít, nhiều thịt)
  
- **Spawn:**
  - Biển: Nhiều, respawn sau 1 ngày
  - Suối: Ít, respawn sau 2 ngày
  - Đầm lầy: Ít, respawn sau 2 ngày

#### **Rau (Vegetables)**
- **Nguồn:**
  - Trồng trọt (từ hạt giống)
  - Hái trong rừng (ít)
  - Vườn hoang dại (nhiều ở thung lũng)
  
- **Spawn:**
  - Rừng: Ít, respawn sau 5 ngày
  - Thung lũng: Nhiều, respawn sau 7 ngày
  - Vườn trồng: Theo chu kỳ trồng trọt

### 3.3. Tài nguyên đặc biệt

#### **Thảo dược (Herbs)**
- **Loại:**
  - Thảo dược thường (chữa bệnh nhẹ)
  - Thảo dược quý (chữa bệnh nặng)
  - Thảo dược đặc biệt (hiếm, công dụng đặc biệt)
  
- **Spawn:**
  - Rừng: Nhiều, respawn sau 10 ngày
  - Đồi núi: Ít, respawn sau 15 ngày
  - Đầm lầy: Ít, respawn sau 12 ngày

#### **Hạt giống (Seeds)**
- **Loại:**
  - Hạt rau (nhiều loại)
  - Hạt lúa (hiếm, ở đầm lầy)
  - Hạt cây ăn quả (ít)
  
- **Spawn:**
  - Làng cũ: Nhiều (một lần)
  - Đầm lầy: Hạt lúa (respawn sau 20 ngày)
  - Rừng: Hạt cây ăn quả (respawn sau 30 ngày)

#### **Khoáng sản đặc biệt**
- **Loại:**
  - Than (nhiên liệu)
  - Đá quý (hiếm, giá trị)
  - Khoáng sản đặc biệt (hiếm, công dụng đặc biệt)
  
- **Spawn:**
  - Hang động: Nhiều, respawn sau 30 ngày
  - Đầm lầy: Khoáng sản đặc biệt (respawn sau 60 ngày)

### 3.4. Vật dụng từ tàu đắm
- **Tàu đắm phía Nam:**
  - Kim loại (nhiều)
  - Vải (nhiều)
  - Dây thừng (nhiều)
  - Công cụ (ít)
  - Vật dụng đặc biệt (hiếm)
  
- **Spawn:** Một lần (không respawn)

---

## 4. ĐỘNG VẬT VÀ HỆ SINH THÁI

### 4.1. Động vật có thể săn

#### **Heo rừng (Wild Boar)**
- **Kích thước:** Lớn (100-150kg)
- **Tốc độ:** Nhanh
- **Sức mạnh:** Cao (nguy hiểm)
- **Hành vi:**
  - Tấn công khi bị đe dọa
  - Sống theo đàn nhỏ (3-5 con)
  - Hoạt động ban ngày và đêm
  
- **Spawn:**
  - Rừng: Nhiều, respawn sau 3 ngày
  - Thung lũng: Ít, respawn sau 5 ngày
  
- **Phần thưởng:**
  - Thịt: 15-20 đơn vị
  - Da: 1 đơn vị
  - Xương: 2-3 đơn vị

#### **Nai (Deer)**
- **Kích thước:** Vừa (50-80kg)
- **Tốc độ:** Rất nhanh
- **Sức mạnh:** Thấp (chạy trốn)
- **Hành vi:**
  - Chạy trốn khi bị đe dọa
  - Sống theo đàn (5-10 con)
  - Hoạt động ban ngày
  
- **Spawn:**
  - Rừng: Nhiều, respawn sau 2 ngày
  - Thung lũng: Nhiều, respawn sau 2 ngày
  
- **Phần thưởng:**
  - Thịt: 10-15 đơn vị
  - Da: 1 đơn vị
  - Xương: 1-2 đơn vị

#### **Dê núi (Mountain Goat)**
- **Kích thước:** Vừa (40-60kg)
- **Tốc độ:** Nhanh
- **Sức mạnh:** Trung bình
- **Hành vi:**
  - Chạy trốn, nhưng có thể tấn công
  - Sống theo đàn nhỏ (3-5 con)
  - Hoạt động ban ngày
  
- **Spawn:**
  - Đồi núi: Ít, respawn sau 5 ngày
  
- **Phần thưởng:**
  - Thịt: 8-12 đơn vị
  - Da: 1 đơn vị
  - Sừng: 1 đơn vị (hiếm)

### 4.2. Động vật có thể thuần hóa

#### **Cừu (Sheep)**
- **Kích thước:** Vừa (50-70kg)
- **Tốc độ:** Chậm
- **Sức mạnh:** Thấp
- **Hành vi:**
  - Hiền lành, dễ thuần hóa
  - Sống theo đàn (5-15 con)
  - Hoạt động ban ngày
  
- **Spawn:**
  - Thung lũng: Nhiều, respawn sau 4 ngày
  
- **Phần thưởng:**
  - Thịt: 10-15 đơn vị
  - Lông: 2-3 đơn vị (có thể cắt định kỳ)
  - Sữa: 1 đơn vị/ngày (nếu thuần hóa)

#### **Chó (Dog)**
- **Kích thước:** Nhỏ-Vừa (10-30kg)
- **Tốc độ:** Nhanh
- **Sức mạnh:** Trung bình
- **Hành vi:**
  - Có thể thuần hóa (cho ăn, chăm sóc)
  - Trung thành khi thuần hóa
  - Có thể giúp săn bắt, bảo vệ
  
- **Spawn:**
  - Rừng: Ít, respawn sau 7 ngày
  - Thung lũng: Ít, respawn sau 7 ngày
  
- **Phần thưởng:**
  - Thịt: 5-8 đơn vị (nếu giết)
  - Da: 1 đơn vị
  - Trợ giúp: Săn bắt, bảo vệ (nếu thuần hóa)

### 4.3. Động vật nguy hiểm

#### **Cá sấu (Crocodile)** - Hiếm
- **Kích thước:** Rất lớn (200-300kg)
- **Tốc độ:** Nhanh (trong nước)
- **Sức mạnh:** Rất cao (rất nguy hiểm)
- **Hành vi:**
  - Tấn công khi đến gần
  - Sống trong đầm lầy
  - Hoạt động ban ngày và đêm
  
- **Spawn:**
  - Đầm lầy: Rất hiếm, respawn sau 30 ngày
  
- **Phần thưởng:**
  - Thịt: 30-40 đơn vị
  - Da: 2 đơn vị (quý)
  - Xương: 5 đơn vị

#### **Cá mập (Shark)** - Hiếm
- **Kích thước:** Rất lớn (100-200kg)
- **Tốc độ:** Rất nhanh (trong nước)
- **Sức mạnh:** Rất cao (rất nguy hiểm)
- **Hành vi:**
  - Tấn công khi ở trong nước
  - Sống ở biển sâu
  - Hoạt động ban ngày và đêm
  
- **Spawn:**
  - Biển sâu: Rất hiếm, respawn sau 60 ngày
  
- **Phần thưởng:**
  - Thịt: 25-35 đơn vị
  - Vây: 1 đơn vị (quý)
  - Răng: 3-5 đơn vị

### 4.4. Động vật nhỏ

#### **Cua biển (Crab)**
- **Kích thước:** Nhỏ
- **Spawn:** Bãi biển, nhiều, respawn sau 1 ngày
- **Phần thưởng:** Thịt: 1 đơn vị

#### **Chim (Birds)**
- **Kích thước:** Nhỏ
- **Spawn:** Nhiều nơi, respawn sau 1 ngày
- **Phần thưởng:** Thịt: 1 đơn vị, Lông: 1 đơn vị

#### **Khỉ (Monkey)**
- **Kích thước:** Nhỏ-Vừa
- **Hành vi:** Không nguy hiểm, có thể lấy đồ
- **Spawn:** Rừng, nhiều, respawn sau 3 ngày
- **Phần thưởng:** Thịt: 2-3 đơn vị (nếu săn)

### 4.5. Hệ sinh thái

#### **Chuỗi thức ăn:**
```
Thực vật → Động vật nhỏ → Động vật lớn → Động vật săn mồi
```

#### **Cân bằng:**
- Động vật có thể cạn kiệt nếu săn quá nhiều
- Cần thời gian để phục hồi
- Một số loài có thể tuyệt chủng nếu săn quá mức

---

## 5. ĐIỂM QUAN TRỌNG VÀ LANDMARKS

### 5.1. Điểm spawn và quan trọng

#### **Điểm Spawn Chính:**
- **Vị trí:** Bãi biển phía Bắc
- **Mô tả:** Nơi người chơi bắt đầu
- **Đặc điểm:** Thuyền vỡ, vật dụng

#### **Làng Cũ:**
- **Vị trí:** Trung tâm đảo
- **Mô tả:** Ngôi làng đổ nát
- **Đặc điểm:** Nhiều tài nguyên, có thể sửa chữa nhà

#### **Hang Động Lớn:**
- **Vị trí:** Đồi núi trung tâm
- **Mô tả:** Hang động rộng, chứa bí mật
- **Đặc điểm:** Bí mật đảo, tài liệu cổ, khoáng sản

#### **Xác Tàu Đắm:**
- **Vị trí:** Bãi biển phía Nam
- **Mô tả:** Tàu đắm, có vật dụng
- **Đặc điểm:** Kim loại, vải, công cụ

#### **Thung Lũng Ẩn:**
- **Vị trí:** Giữa các ngọn núi
- **Mô tả:** Thung lũng ẩn, khó tìm
- **Đặc điểm:** Đất đai màu mỡ, có thể có nhóm người khác

### 5.2. Landmarks tự nhiên

#### **Đỉnh Núi Cao Nhất:**
- **Vị trí:** Đồi núi trung tâm
- **Độ cao:** 450m
- **Đặc điểm:** Nhìn toàn cảnh đảo, điểm quan sát

#### **Cây Cổ Thụ:**
- **Vị trí:** Rừng rậm
- **Đặc điểm:** Cây lớn, cổ, có thể có bí mật

#### **Thác Nước:**
- **Vị trí:** Đồi núi
- **Đặc điểm:** Nước ngọt, đẹp, có thể có hang động phía sau

---

## 6. ĐỊA HÌNH VÀ MÔI TRƯỜNG

### 6.1. Địa hình

#### **Bãi biển:**
- **Độ dốc:** Phẳng
- **Địa hình:** Cát, dễ đi
- **Đặc điểm:** Dễ di chuyển, nhưng có thể bị sóng cuốn

#### **Rừng:**
- **Độ dốc:** Nhẹ đến trung bình
- **Địa hình:** Gồ ghề, nhiều cây
- **Đặc điểm:** Khó di chuyển, dễ lạc, nhưng nhiều tài nguyên

#### **Đồi núi:**
- **Độ dốc:** Dốc đến rất dốc
- **Địa hình:** Gồ ghề, đá
- **Đặc điểm:** Khó di chuyển, nguy hiểm, nhưng nhiều khoáng sản

#### **Đầm lầy:**
- **Độ dốc:** Phẳng
- **Địa hình:** Lầy, nước
- **Đặc điểm:** Rất khó di chuyển, dễ lún, nguy hiểm

#### **Thung lũng:**
- **Độ dốc:** Nhẹ
- **Địa hình:** Phẳng, đất đai màu mỡ
- **Đặc điểm:** Dễ di chuyển, tốt cho nông nghiệp

### 6.2. Môi trường

#### **Nhiệt độ:**
- **Ban ngày:** 25-35°C (nóng)
- **Ban đêm:** 20-25°C (mát)
- **Mùa bão:** Thấp hơn, có gió lạnh

#### **Độ ẩm:**
- **Bình thường:** 70-80%
- **Mùa mưa:** 85-95%
- **Mùa khô:** 60-70%

#### **Tầm nhìn:**
- **Ban ngày:** Tốt (trừ mưa, bão)
- **Ban đêm:** Kém (cần đuốc)
- **Trong rừng:** Kém (tối)
- **Trong mưa/bão:** Rất kém

---

## 7. THỜI TIẾT VÀ KHÍ HẬU

### 7.1. Thời tiết thường ngày

#### **Nắng:**
- **Tần suất:** 60%
- **Ảnh hưởng:**
  - Tăng Thirst
  - Tầm nhìn tốt
  - Dễ làm việc

#### **Mưa nhẹ:**
- **Tần suất:** 25%
- **Ảnh hưởng:**
  - Có thể thu thập nước
  - Giảm tầm nhìn
  - Có thể bị cảm lạnh

#### **Mưa lớn:**
- **Tần suất:** 10%
- **Ảnh hưởng:**
  - Nhiều nước
  - Tầm nhìn rất kém
  - Khó di chuyển
  - Nguy cơ cảm lạnh cao

#### **Bão:**
- **Tần suất:** 5% (chủ yếu trong mùa bão)
- **Ảnh hưởng:**
  - Rất nguy hiểm
  - Khó di chuyển
  - Có thể phá hủy công trình
  - Nguy cơ chết

### 7.2. Mùa

#### **Mùa khô (Tháng 1-4, 11-12):**
- **Đặc điểm:**
  - Ít mưa
  - Nắng nhiều
  - Dễ thu thập
  - Tăng Thirst
  
- **Tài nguyên:**
  - Dễ thu thập
  - Động vật nhiều hơn

#### **Mùa mưa (Tháng 5-7):**
- **Đặc điểm:**
  - Nhiều mưa
  - Độ ẩm cao
  - Khó khăn hơn
  
- **Tài nguyên:**
  - Nhiều nước
  - Khó thu thập
  - Động vật ít hơn

#### **Mùa bão (Tháng 8-10):**
- **Đặc điểm:**
  - Bão lớn
  - Rất nguy hiểm
  - Cần chuẩn bị
  
- **Tài nguyên:**
  - Rất khó thu thập
  - Có thể mất tài nguyên
  - Động vật ít

### 7.3. Ảnh hưởng đến gameplay

#### **Thời tiết ảnh hưởng:**
- **Di chuyển:** Mưa/bão làm chậm
- **Thu thập:** Mưa/bão khó thu thập
- **Sức khỏe:** Mưa/bão tăng nguy cơ bệnh
- **Tầm nhìn:** Mưa/bão giảm tầm nhìn
- **Công trình:** Bão có thể phá hủy

---

## 📊 BẢNG TÓM TẮT SPAWN RATES

### Tài nguyên
| Tài nguyên | Khu vực | Spawn Rate | Respawn Time |
|------------|---------|------------|--------------|
| Gỗ | Rừng | Cao | 7 ngày |
| Đá | Đồi núi | Cao | 10 ngày |
| Kim loại | Hang động | Trung bình | 20 ngày |
| Thịt | Rừng | Cao | 3 ngày |
| Cá | Biển | Rất cao | 1 ngày |
| Thảo dược | Rừng | Trung bình | 10 ngày |

### Động vật
| Động vật | Khu vực | Spawn Rate | Respawn Time |
|----------|---------|------------|--------------|
| Heo rừng | Rừng | Trung bình | 3 ngày |
| Nai | Rừng/Thung lũng | Cao | 2 ngày |
| Cừu | Thung lũng | Trung bình | 4 ngày |
| Cá sấu | Đầm lầy | Rất thấp | 30 ngày |
| Cá mập | Biển sâu | Rất thấp | 60 ngày |

---

## 🗺️ BẢN ĐỒ CHI TIẾT (TEXT-BASED)

```
                    [NÚI CAO 450m]
                         |
        [RỪNG BẮC]  [THUNG LŨNG]  [RỪNG ĐÔNG]
            |            |            |
    [BÃI BIỂN BẮC]  [LÀNG CŨ]  [ĐẦM LẦY]  [BÃI BIỂN NAM]
    (Spawn)         (Trung tâm)  (Tây)     (Tàu đắm)
            |            |            |
        [SUỐI BẮC]  [SUỐI TRUNG]  [SUỐI NAM]
```

### Khoảng cách (ước tính):
- Bãi biển Bắc → Làng cũ: 500m
- Làng cũ → Đồi núi: 800m
- Làng cũ → Rừng Bắc: 300m
- Làng cũ → Đầm lầy: 600m
- Làng cũ → Bãi biển Nam: 1km
- Đồi núi → Thung lũng ẩn: 400m (khó tìm)

---

## 📝 GHI CHÚ THIẾT KẾ

### Scaling
- Kích thước đảo có thể điều chỉnh theo gameplay
- Tỷ lệ có thể thay đổi để phù hợp với thời gian di chuyển

### Balancing
- Tài nguyên không quá dễ hoặc quá khó thu thập
- Động vật có thể cạn kiệt nếu săn quá nhiều
- Respawn time cân bằng giữa thực tế và gameplay

### Exploration
- Khuyến khích khám phá bằng cách ẩn tài nguyên quý
- Có thể có bí mật ẩn ở các khu vực khó tìm

---

**Kết thúc Game Design Document - Thiết kế Thế giới**

