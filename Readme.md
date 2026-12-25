# 🏥 SIMR Klinik

### Sistem Informasi Manajemen Klinik Berbasis Web

**SIM Klinik** adalah aplikasi berbasis web yang dikembangkan untuk membantu klinik dalam mengelola operasional pelayanan kesehatan secara terintegrasi, mulai dari pendaftaran pasien, pemeriksaan dokter, pengelolaan rekam medis, pelayanan farmasi, hingga transaksi pembayaran.

Aplikasi ini dibangun menggunakan **ASP.NET Core MVC** dengan bahasa pemrograman C# dan database MySQL. Sistem dirancang dengan antarmuka yang modern, responsif, dan mudah digunakan oleh staf administrasi maupun tenaga medis.

---

## 📌 Daftar Isi

- [Tentang Proyek](#-tentang-proyek)
- [Fitur Utama](#-fitur-utama)
- [Teknologi](#-teknologi-yang-digunakan)
- [Role Pengguna](#-role-pengguna)
- [Alur Sistem](#-alur-pelayanan-klinik)
- [Struktur Proyek](#-struktur-proyek)
- [Persyaratan Sistem](#-persyaratan-sistem)
- [Instalasi](#-instalasi-dan-konfigurasi)
- [Menjalankan Aplikasi](#-menjalankan-aplikasi)
- [Pengembangan](#-pengembangan-selanjutnya)

---

## 🎯 Tentang Proyek

SIMRS Klinik merupakan sistem informasi yang bertujuan untuk meningkatkan efektivitas dan efisiensi pengelolaan pelayanan klinik.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

Sistem ini menyediakan satu platform terpusat untuk mengelola data pasien, kunjungan, pemeriksaan, rekam medis, resep obat, stok obat, dan pembayaran.

### Tujuan Pengembangan

1. Digitalisasi proses administrasi klinik.
2. Mempermudah proses pendaftaran dan pengelolaan pasien.
3. Mengintegrasikan data pemeriksaan dan rekam medis.
4. Mempermudah dokter dalam mengakses riwayat kesehatan pasien.
5. Mengelola persediaan obat dan transaksi farmasi.
6. Menyediakan laporan operasional dan keuangan klinik.

---

## 🚀 Fitur Utama

### 1. Dashboard

- Ringkasan jumlah pasien.
- Statistik kunjungan harian dan bulanan.
- Informasi antrean pasien.
- Ringkasan pendapatan klinik.
- Informasi aktivitas pelayanan.

### 2. Manajemen Pasien

- Registrasi pasien baru.
- Pengelolaan identitas pasien.
- Nomor rekam medis otomatis.
- Pencarian data pasien.
- Riwayat kunjungan pasien.

### 3. Pendaftaran dan Antrean

- Pendaftaran kunjungan pasien.
- Pemilihan poli atau layanan.
- Pengelolaan nomor antrean.
- Status antrean pasien.
- Riwayat pendaftaran.

### 4. Pemeriksaan Dokter

- Daftar pasien berdasarkan antrean.
- Pencatatan keluhan pasien.
- Pemeriksaan tanda-tanda vital.
- Pencatatan diagnosis.
- Tindakan medis.
- Catatan dan hasil pemeriksaan.

### 5. Rekam Medis Elektronik

- Riwayat pemeriksaan pasien.
- Riwayat diagnosis.
- Riwayat tindakan medis.
- Riwayat resep obat.
- Dokumentasi pemeriksaan pasien.

### 6. Manajemen Farmasi

- Data master obat.
- Pengelolaan stok obat.
- Kategori obat.
- Pencatatan obat masuk dan keluar.
- Pengelolaan resep dokter.
- Informasi stok minimum dan kedaluwarsa.

### 7. Manajemen Pembayaran

- Tagihan pemeriksaan.
- Biaya tindakan medis.
- Biaya obat.
- Perhitungan total pembayaran.
- Pencatatan transaksi.
- Riwayat pembayaran.
- Cetak bukti pembayaran.

### 8. Laporan

- Laporan data pasien.
- Laporan kunjungan.
- Laporan pemeriksaan.
- Laporan penggunaan obat.
- Laporan stok obat.
- Laporan pendapatan klinik.

### 9. Manajemen Pengguna

- Login dan logout.
- Manajemen akun pengguna.
- Pengaturan hak akses berdasarkan role.
- Pengelolaan profil pengguna.

---

## 🛠 Teknologi yang Digunakan

| Teknologi             | Kegunaan           |
| --------------------- | ------------------ |
| C#                    | Bahasa pemrograman |
| ASP.NET Core MVC      | Framework aplikasi |
| Entity Framework Core | ORM                |
| MySQL                 | Database           |
| HTML5                 | Struktur halaman   |
| CSS3                  | Styling antarmuka  |
| JavaScript            | Interaktivitas     |
| Bootstrap             | Framework UI       |
| Bootstrap Icons       | Ikon antarmuka     |

---

## 👥 Role Pengguna

Sistem memiliki beberapa jenis pengguna dengan hak akses berbeda.

| Role            | Hak Akses                                       |
| --------------- | ----------------------------------------------- |
| Owner           | Mengelola seluruh sistem dan melihat laporan    |
| Admin           | Mengelola administrasi dan data pasien          |
| Dokter          | Melakukan pemeriksaan dan mengelola rekam medis |
| Petugas Farmasi | Mengelola obat, stok, dan resep                 |
| Kasir           | Mengelola tagihan dan pembayaran                |

---

## 🔄 Alur Pelayanan Klinik

Berikut gambaran umum proses pelayanan pasien:

1. **Pendaftaran:** Pasien melakukan registrasi atau memberikan nomor rekam medis.
2. **Antrean:** Petugas mendaftarkan kunjungan dan menentukan layanan.
3. **Pemeriksaan:** Dokter melakukan pemeriksaan terhadap pasien.
4. **Rekam Medis:** Hasil pemeriksaan, diagnosis, dan tindakan disimpan.
5. **Farmasi:** Dokter membuat resep dan petugas farmasi menyiapkan obat.
6. **Pembayaran:** Kasir memproses tagihan pemeriksaan dan obat.
7. **Selesai:** Data kunjungan tersimpan sebagai riwayat pelayanan pasien.

---

## 📂 Struktur Proyek

Struktur direktori utama aplikasi:

```text
SIMRS-KLINIK/
│
├── Controllers/
│   ├── DashboardController.cs
│   ├── PasienController.cs
│   ├── PendaftaranController.cs
│   ├── PemeriksaanController.cs
│   ├── RekamMedisController.cs
│   ├── FarmasiController.cs
│   ├── PembayaranController.cs
│   ├── LaporanController.cs
│   └── PenggunaController.cs
│
├── Models/
│   ├── Pasien.cs
│   ├── Pendaftaran.cs
│   ├── Pemeriksaan.cs
│   ├── RekamMedis.cs
│   ├── Obat.cs
│   ├── Resep.cs
│   ├── Pembayaran.cs
│   └── Pengguna.cs
│
├── Data/
│   └── KlinikDbContext.cs
│
├── Views/
│   ├── Dashboard/
│   ├── Pasien/
│   ├── Pendaftaran/
│   ├── Pemeriksaan/
│   ├── RekamMedis/
│   ├── Farmasi/
│   ├── Pembayaran/
│   ├── Laporan/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── images/
│   └── lib/
│
├── Migrations/
├── appsettings.json
├── Program.cs
└── SIMRS-KLINIK.csproj
```

_Struktur di atas merupakan gambaran struktur yang direncanakan dan dapat disesuaikan dengan implementasi aktual._

---

## 💻 Persyaratan Sistem

Sebelum menjalankan aplikasi, pastikan perangkat telah memiliki:

- .NET SDK sesuai target framework proyek.
- MySQL Server.
- Visual Studio Code atau Visual Studio.
- MySQL Workbench atau phpMyAdmin (opsional).
- Git (opsional).

---

## ⚙️ Instalasi dan Konfigurasi

### 1. Clone Repository

```bash
git clone https://github.com/USERNAME/SIMRS-KLINIK.git
```

### 2. Masuk ke Direktori Proyek

```bash
cd SIMRS-KLINIK
```

### 3. Install Dependencies

```bash
dotnet restore
```

### 4. Konfigurasi Database

Buka file `appsettings.json`, kemudian sesuaikan koneksi database MySQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=simrs_klinik;User=root;Password=;"
  }
}
```

Sesuaikan server, port, username, dan password berdasarkan konfigurasi MySQL lokal.

### 5. Jalankan Migrasi Database

Jika proyek menggunakan Entity Framework Core:

```bash
dotnet ef database update
```

Jika perintah `dotnet ef` belum tersedia:

```bash
dotnet tool install --global dotnet-ef
```

---

## ▶️ Menjalankan Aplikasi

Jalankan perintah berikut dari direktori utama proyek:

```bash
dotnet watch run
```

Atau:

```bash
dotnet run
```

Setelah aplikasi berjalan, buka alamat lokal yang ditampilkan di terminal, misalnya:

```text
https://localhost:7001
```

---

## 🔐 Keamanan Sistem

Beberapa aspek keamanan yang perlu diterapkan:

- Autentikasi pengguna.
- Otorisasi berdasarkan role.
- Password disimpan menggunakan hashing.
- Validasi input pada sisi server.
- Perlindungan terhadap akses data tanpa izin.
- Penggunaan HTTPS.
- Pengelolaan session dan autentikasi secara aman.
- Backup database secara berkala.

**Catatan:** Data rekam medis merupakan data kesehatan yang bersifat sensitif. Implementasi sistem produksi harus memperhatikan perlindungan data pribadi, pembatasan akses, audit aktivitas, dan ketentuan peraturan yang berlaku.

---

## 🔮 Pengembangan Selanjutnya

Beberapa fitur yang berpotensi dikembangkan:

- Integrasi BPJS Kesehatan dan SATUSEHAT sesuai persyaratan integrasi.
- Cetak resep dan surat rujukan.
- Notifikasi jadwal pemeriksaan.
- Pengelolaan jadwal praktik dokter.
- Sistem antrean berbasis display.
- Dashboard analitik operasional klinik.
- Ekspor laporan ke PDF dan Excel.
- Backup dan restore database.

---

## 📌 Status Pengembangan

**Status:** Dalam Pengembangan (Development)

Proyek ini dikembangkan sebagai sistem informasi manajemen klinik yang dapat disesuaikan dengan kebutuhan operasional klinik.

---

## 👨‍💻 Developer

**SIMRS Klinik**  
Developed using ASP.NET Core MVC and MySQL.

---

## 📄 License

This project is currently intended for development and educational purposes. Licensing and distribution terms can be defined by the project owner.

---

<p align="center">
  <b>SIMRS Klinik</b><br>
  Digitalisasi Pelayanan, Efisiensi Operasional, dan Pengelolaan Klinik yang Lebih Baik.
</p>
