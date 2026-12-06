# Catatan Kepatuhan Aset 10 Kartu Marker AR (MKR-01 s/d MKR-10)

Seluruh 10 kartu marker Image Target di folder `UnityProject_ARMenu/Assets/Markers/` dirancang **100% secara mandiri** tanpa mengambil foto, ikon, atau ilustrasi berhak cipta dari internet (0% aset eksternal pada kartu marker).

## Daftar File Final & Sinkronisasi Kode Aplikasi

| Kode | Nama Menu (Sama Persis dengan Aplikasi) | Kategori | File PNG (300 DPI) | Status Lisensi |
| :--- | :--- | :--- | :--- | :--- |
| `MKR-01` | Gourmet Beef Burger + Fries | Main Course | `Marker_01_Burger.png` | 100% Karya Mandiri Tim |
| `MKR-02` | Pepperoni Pizza Slice | Main Course | `Marker_02_Pizza.png` | 100% Karya Mandiri Tim |
| `MKR-03` | Sirloin Steak with Herb Butter | Main Course | `Marker_03_Steak.png` | 100% Karya Mandiri Tim |
| `MKR-04` | Spaghetti Creamy Carbonara | Main Course | `Marker_04_Carbonara.png` | 100% Karya Mandiri Tim |
| `MKR-05` | Crispy Chicken Tenders Basket | Main Course | `Marker_05_Tenders.png` | 100% Karya Mandiri Tim |
| `MKR-06` | Golden Butter Croissant | Pastry & Dessert | `Marker_06_Croissant.png` | 100% Karya Mandiri Tim |
| `MKR-07` | Chocolate Lava Cake + Ice Cream | Pastry & Dessert | `Marker_07_LavaCake.png` | 100% Karya Mandiri Tim |
| `MKR-08` | Belgian Waffle with Berry Topping | Pastry & Dessert | `Marker_08_Waffle.png` | 100% Karya Mandiri Tim |
| `MKR-09` | Iced Caramel Macchiato | Beverage | `Marker_09_Macchiato.png` | 100% Karya Mandiri Tim |
| `MKR-10` | Strawberry Freakshake Jumbo | Beverage | `Marker_10_Freakshake.png` | 100% Karya Mandiri Tim |

## Versi PDF Siap Cetak & Lampiran Laporan

1. `AR_Menu_Markers_PrintSheet_A4.pdf` (6 halaman A4, 300 DPI):
   - Halaman 1: Halaman sampul, tabel daftar 10 marker, catatan kepatuhan lisensi 80/20, dan panduan cetak.
   - Halaman 2 s/d 6: Lembar cetak 2 kartu per halaman A4 lengkap dengan garis potong sudut (*crop marks*) dan garis panduan potong tengah.
2. `AR_Menu_Markers_Cards_Individual.pdf` (10 halaman, 300 DPI):
   - 1 kartu penuh per halaman, cocok untuk demo langsung via layar tablet atau pencetakan satuan ukuran A6.

## Standar Teknis Pelacakan AR

- Setiap kartu memiliki 4 blok fiducial sudut 7x7 yang unik dan asimetris (mengodekan nomor menu dan indeks sudut) serta penanda orientasi segitiga di sudut kiri atas agar model 3D tidak terbalik.
- Cincin registrasi geometris, tanda batas samping asimetris, ilustrasi kuliner vektor berkontras tinggi, dan strip biner bawah memaksimalkan kerapatan titik fitur (*corner feature points*) untuk Vuforia/AR Image Target.
- Disarankan mencetak pada kertas matte/doff 210-260 gsm dengan skala cetak 100% agar tidak memantulkan cahaya.
