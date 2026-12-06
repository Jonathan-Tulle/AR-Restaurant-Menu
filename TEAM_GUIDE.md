# Panduan Kolaborasi Tim — Project AR Restaurant Menu

Panduan teknis ini dibuat untuk memudahkan seluruh anggota tim saat melakukan `clone`, menambahkan aset 3D/Marker/Audio, menjalankan Unity, dan melakukan `push` ke repository tanpa error maupun konflik.

---

## 1. Versi Software Wajib (Harus Sama)

Agar scene, material URP, dan file `.meta` tidak berubah atau rusak saat dibuka di komputer anggota lain:

- **Unity Editor:** **`6000.5.10f1`** (wajib sama persis sesuai `UnityProject_ARMenu/ProjectSettings/ProjectVersion.txt`)
- **Render Pipeline & Package:** Universal Render Pipeline (`17.5.0`), uGUI (`2.0.0`), dan TextMeshPro (`3.0.6`) — otomatis terpasang saat project dibuka melalui `UnityProject_ARMenu/Packages/manifest.json`

---

## 2. Cara Clone & Menjalankan Project di Unity

1. Clone repository project ke komputer masing-masing.
2. Buka **Unity Hub** -> pilih **Add -> Add project from disk** -> arahkan ke folder `UnityProject_ARMenu`.
3. Pastikan Unity Hub membuka project menggunakan versi **`6000.5.10f1`**.
4. Di tab **Project**, buka scene utama:
   `UnityProject_ARMenu/Assets/Scenes/MainARScene.unity`
5. Pada jendela **Game View**, gunakan rasio `16:9` (referensi `1600x900`) dan pastikan **`Scale` diatur ke `1x`** agar tampilan UI tidak terpotong.
6. Tekan tombol **Play** untuk menguji alur Home Dashboard, Katalog 10 Menu, Mode Simulasi Scan AR, dan Keranjang Pesanan.

---

## 3. Pembagian Tugas & Folder Penempatan Aset

Agar tidak saling menimpa file, setiap anggota langsung menaruh hasil pekerjaannya di folder berikut:

| Peran | Tanggung Jawab Aset | Target Folder di Repo |
| :--- | :--- | :--- |
| **Lead / Integrator Unity** | Arsitektur skrip C#, sistem UI/UX, setup `MainARScene.unity`, & integrasi akhir | `UnityProject_ARMenu/Assets/Scripts/` & `Scenes/` |
| **Anggota 1 (3D Modeler - Main Course)** | 5 model 3D makanan utama (`MKR-01` s/d `MKR-05`: Burger, Pepperoni Pizza, Sirloin Steak, Spaghetti Carbonara, Chicken Tenders) | `UnityProject_ARMenu/Assets/Models/` |
| **Anggota 2 (3D Modeler & Audio SFX)** | 5 model 3D dessert & minuman (`MKR-06` s/d `MKR-10`: Butter Croissant, Lava Cake, Belgian Waffle, Iced Caramel Macchiato, Strawberry Freakshake) + 5 audio SFX (`buttonClick`, `markerDetected`, `itemAdded`, `resetView`, `orderSuccess`) | `UnityProject_ARMenu/Assets/Models/` & `UnityProject_ARMenu/Assets/Audio/` |
| **Anggota 3 (UI/UX & 2D Marker)** | 10 desain kartu AR Image Target (`Marker_01_Burger` s/d `Marker_10_Freakshake`) | `UnityProject_ARMenu/Assets/Markers/` |

### Catatan Standar Aset:
- **Acuan Skala 3D:** Gunakan ukuran realistis meja (diameter piring 20–24 cm, tinggi gelas 12–15 cm). Template piring tersedia di `BlenderSources/Template_Plate_22cm.blend` dan contoh model di `UnityProject_ARMenu/Assets/Models/Food_01_Burger.fbx`.
- **Optimasi Model 3D:** Usahakan polycount sekitar 3.000–12.000 triangles per hidangan dan ukuran tekstur maksimal 1024x1024 (PNG/TGA) agar ringan dijalankan di Android.
- **Standar 10 Marker AR:** Buat desain asimetris, kontras tinggi, dan kaya detail sudut (hindari bidang polos) agar mendapatkan rating tracking yang stabil.

---

## 4. Ketentuan Proyek & Lisensi Aset (80/20)

- Proyek wajib memiliki minimal **10 AR Marker**.
- **Minimal 80%** komponen visual 3D, UI/UX, marker, dan audio adalah **karya mandiri anggota tim**.
- **Maksimal 20%** boleh menggunakan aset eksternal yang **gratis dan legal** (misalnya lisensi CC0 atau Apache 2.0), dan wajib menyertakan nama sumber serta jenis lisensinya untuk dicatat pada `UnityProject_ARMenu/Assets/Scripts/Core/LicenseAuditor.cs`.
- Dilarang keras memakai aset berbayar, bajakan, atau tanpa izin penggunaan.

---

## 5. Aturan Git Aman Saat Kerja Tim (`pull` & `push`)

1. **Selalu `git pull` sebelum mulai bekerja dan sebelum `git push`** agar selalu sinkron dengan perubahan terbaru tim.
2. **Jangan edit `MainARScene.unity` secara bersamaan:** File `.unity` mudah mengalami *merge conflict*. Anggota 1–3 cukup menambahkan file aset ke `Models/`, `Audio/`, atau `Markers/`, lalu biarkan Lead/Integrator melakukan penyambungan di scene (atau lakukan secara bergantian).
3. **Wajib sertakan file `.meta` setiap menambah aset baru:** Setelah menaruh `.fbx`, `.png`, atau `.wav` dan membukanya di Unity, pastikan pasangan `.meta`-nya (misal `Food_02_Pizza.fbx` dan `Food_02_Pizza.fbx.meta`) ikut di-`git add` dan di-commit.
4. **Jangan pernah gunakan `git add -f`:** Biarkan `.gitignore` memblokir folder lokal (`Library/`, `Logs/`, `Temp/`, `UserSettings/`) serta file sensitif agar tidak pernah ikut ter-push ke repository publik.
5. **Cek `git status` sebelum `git commit`:** Pastikan hanya file yang memang dikerjakan yang masuk, serta tidak ada file `.log`, `.env`, `.key`, `.keystore`, atau path lokal komputer yang ikut terbawa.
