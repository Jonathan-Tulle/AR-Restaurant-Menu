# AR Restaurant Menu

Aplikasi **Augmented Reality (AR) Interactive Restaurant Menu** berbasis Unity untuk memvisualisasikan hidangan restoran dalam bentuk 3D berskala nyata (1:1) sebelum pelanggan memesan.

---

## Fitur Utama

1. **Home Dashboard & 3D Showcase**
   - Tampilan awal interaktif dengan pratinjau model 3D hidangan dan akses cepat ke Katalog Menu maupun Mode Scan Marker AR.
2. **Katalog 10 Hidangan & Mode Simulasi Scan AR**
   - Filter menu berdasarkan kategori (*Main Course*, *Pastry & Dessert*, *Beverage*) dan simulasi deteksi 10 marker target.
3. **Kontrol Gestur 3D & Informasi Nutrisi**
   - Putar objek 360 derajat, *zoom*, serta reset skala 1:1.
   - Informasi lengkap tiap hidangan: deskripsi bahan, harga, estimasi kalori, tingkat kepedasan, dan peringatan alergen.
4. **Simulasi Keranjang & Struk Digital**
   - Tambah/kurangi porsi, pilih nomor meja, perhitungan otomatis Pajak PB1 (10%) dan Service Charge (5%), serta ringkasan struk pesanan.
5. **Panduan & Audit Lisensi (80/20)**
   - Modal panduan penggunaan dan halaman kredit/lisensi aset yang tercatat pada skrip `LicenseAuditor.cs`.

---

## Persyaratan & Cara Menjalankan Project

> **Penting:** Pastikan versi Unity Editor yang digunakan **sama persis** agar pengaturan URP, scene, dan file `.meta` tetap konsisten dan tidak menimbulkan error saat dibuka.

### 1. Kebutuhan Software & Package
- **Unity Editor:** `6000.5.10f1` (sesuai konfigurasi pada `UnityProject_ARMenu/ProjectSettings/ProjectVersion.txt`)
- **Render Pipeline:** Universal Render Pipeline (`com.unity.render-pipelines.universal` versi `17.5.0`)
- **UI Packages:** `com.unity.ugui` (`2.0.0`) dan `com.unity.textmeshpro` (`3.0.6`) — otomatis terpasang melalui `UnityProject_ARMenu/Packages/manifest.json`

### 2. Langkah Membuka & Menjalankan
1. Clone repository ini ke komputer lokal.
2. Buka **Unity Hub**, klik **Add -> Add project from disk**, lalu pilih folder `UnityProject_ARMenu`.
3. Buka project menggunakan Unity Editor versi **`6000.5.10f1`**.
4. Di jendela Project Unity, buka file scene:
   `UnityProject_ARMenu/Assets/Scenes/MainARScene.unity`
5. Pada tab **Game View**, gunakan aspek rasio `16:9` (referensi `1600x900`) dan pastikan **`Scale` diatur ke `1x`** agar tata letak UI tampil penuh dan tidak terpotong.
6. Tekan tombol **Play** untuk mencoba alur aplikasi.

---

## Daftar 10 Menu & Target Marker

| ID | Nama Menu | Kategori | Target Marker |
| :--- | :--- | :--- | :--- |
| `MKR-01` | Gourmet Beef Burger + Fries | Main Course | `Marker_01_Burger` |
| `MKR-02` | Pepperoni Pizza Slice | Main Course | `Marker_02_Pizza` |
| `MKR-03` | Sirloin Steak with Herb Butter | Main Course | `Marker_03_Steak` |
| `MKR-04` | Spaghetti Creamy Carbonara | Main Course | `Marker_04_Carbonara` |
| `MKR-05` | Crispy Chicken Tenders Basket | Main Course | `Marker_05_Tenders` |
| `MKR-06` | Golden Butter Croissant | Pastry & Dessert | `Marker_06_Croissant` |
| `MKR-07` | Chocolate Lava Cake + Ice Cream | Pastry & Dessert | `Marker_07_LavaCake` |
| `MKR-08` | Belgian Waffle with Berry Topping | Pastry & Dessert | `Marker_08_Waffle` |
| `MKR-09` | Iced Caramel Macchiato | Beverage | `Marker_09_Macchiato` |
| `MKR-10` | Strawberry Freakshake Jumbo | Beverage | `Marker_10_Freakshake` |

---

## Struktur Folder Project

```text
.
├── .gitignore
├── .gitattributes
├── README.md
├── BlenderSources/                         # File sumber modeling 3D (.blend)
│   ├── Food_01_Burger.blend
│   └── Template_Plate_22cm.blend
└── UnityProject_ARMenu/                    # Folder utama project Unity (6000.5.10f1)
    ├── Assets/
    │   ├── Audio/                          # Slot aset audio SFX
    │   ├── Editor/
    │   │   ├── ARMenuSceneSetup.cs         # Generator scene & layout UI MainARScene
    │   │   └── URPSetupTool.cs             # Utilitas konfigurasi URP
    │   ├── Markers/                        # Slot gambar AR Image Target
    │   ├── Materials/                      # Material meja & permukaan preview
    │   ├── Models/                         # Model 3D hidangan (.fbx)
    │   ├── Prefabs/                        # Slot prefab objek
    │   ├── Scenes/
    │   │   └── MainARScene.unity           # Scene utama aplikasi
    │   ├── Scripts/
    │   │   ├── Core/
    │   │   │   ├── ARMarkerController.cs   # Pengontrol aktivasi model 3D & showcase
    │   │   │   ├── AudioManager.cs         # Pemutar efek suara UI & interaksi
    │   │   │   ├── CartManager.cs          # Pengelola keranjang, PB1 10%, & service 5%
    │   │   │   └── LicenseAuditor.cs       # Registri kepatuhan lisensi aset (80/20)
    │   │   ├── Data/
    │   │   │   ├── MenuDatabase.cs         # Basis data 10 menu & metadata marker
    │   │   │   └── MenuItemData.cs         # Struktur data menu, kalori, & alergen
    │   │   ├── Interaction/
    │   │   │   └── ARTouchGestureController.cs # Gestur putar 360° & zoom objek 3D
    │   │   └── UI/
    │   │       └── UIOverlayManager.cs     # Pengontrol alur UI Dashboard, Katalog, & Cart
    │   ├── Settings/                       # Aset pipeline & renderer URP
    │   ├── Textures/                       # Slot tekstur tambahan
    │   └── UI/                             # Sprite komponen antarmuka (PNG)
    ├── Packages/
    │   ├── manifest.json
    │   └── packages-lock.json
    └── ProjectSettings/                    # Pengaturan build, grafis, & versi Unity
```

---

## Kepatuhan Lisensi & Ketentuan Aset (80/20)

Aplikasi ini mengikuti prinsip komposisi aset legal:
- **Minimal 80% karya mandiri tim:** Model 3D makanan di Blender, tata letak UI/UX, kode C#, serta desain 10 kartu marker.
- **Maksimal 20% aset eksternal gratis & legal:**
  - Ikon navigasi dari **Google Material Symbols** (lisensi Apache 2.0)
  - Efek suara tambahan dari **Freesound.org** (lisensi CC0 1.0 Universal)

Seluruh daftar atribusi dan perhitungan persentase tercatat di dalam `UnityProject_ARMenu/Assets/Scripts/Core/LicenseAuditor.cs`.

---

## Catatan Kolaborasi Repository

- Selalu jalankan `git pull` sebelum mulai bekerja dan sebelum melakukan `git push`.
- Setiap menambah aset baru (`.fbx`, `.png`, `.wav`, dll.) di dalam `UnityProject_ARMenu/Assets/`, pastikan file `.meta` pasangannya ikut di-commit.
- Hindari mengedit `UnityProject_ARMenu/Assets/Scenes/MainARScene.unity` secara bersamaan untuk mencegah konflik pada file scene.
- Pastikan tidak menggunakan `git add -f` agar folder lokal seperti `Library/`, `Logs/`, `Temp/`, dan `UserSettings/` tetap terabaikan oleh `.gitignore`.
