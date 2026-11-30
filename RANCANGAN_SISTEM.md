# RANCANGAN SISTEM — SIM KLINIK (SISTEM INFORMASI MANAJEMEN KLINIK)

## 1. Pendahuluan
**SIM Klinik (Sistem Informasi Manajemen Klinik)** adalah aplikasi berbasis web yang dirancang untuk mengintegrasikan seluruh alur operasional pada fasilitas pelayanan kesehatan (Klinik Pratama Rawat Jalan). Sistem mencakup administrasi pasien, pendaftaran kunjungan, antrean poli terotomatisasi, pemeriksaan awal (triage vital signs), pemeriksaan dokter & Rekam Medis Elektronik (RME), peresepan obat, manajemen persediaan farmasi, kasir pembayaran (Umum dan BPJS), hingga pelaporan operasional dan eksekutif.

Dokumentasi ini disusun sebagai acuan teknis, arsitektural, dan fungsional implementasi sistem pada **Phase 0**.

---

## 2. Spesifikasi Teknologi
| Komponen | Spesifikasi / Tools | Keterangan |
| :--- | :--- | :--- |
| **Platform / Runtime** | .NET 10 LTS (`net10.0`) | SDK 10.0.404, Runtime 10.0.15 |
| **Framework Web** | ASP.NET Core MVC | Pola Model-View-Controller Modular |
| **Bahasa Pemrograman** | C# (Versi 13/14) | Nullable Reference Types, Top-Level Statements |
| **ORM / Data Access** | Entity Framework Core & Pomelo MySQL | Code-First Migrations, LINQ, Change Tracking |
| **Database Server** | MySQL Server (`db_sim_klinik`) | Port 3306, Karakter utf8mb4 |
| **Frontend UI** | Razor Views (.cshtml), HTML5, CSS3, JS | Tema Dark Navy & Biru Medis |
| **Framework CSS** | Bootstrap 5 & Bootstrap Icons | Desain responsif, clean & profesional |
| **Autentikasi & Otorisasi**| ASP.NET Core Identity & Cookie Auth | Role-Based Access Control (RBAC), Hashing PBKDF2 |
| **Keamanan** | Anti-Forgery Token, XSS Protection | Audit Logging pada tabel `log_audit` |

---

## 3. Hak Akses & Peran Pengguna (RBAC)
Sistem memiliki 8 peran (roles) hierarkis:
1. **Super Admin**: Akses mutlak seluruh modul, manajemen konfigurasi database, kelola user & role, audit log sistem.
2. **Admin Klinik**: Pengelolaan master data klinik, data dokter, perawat, poli, jadwal, tindakan, dan tarif layanan.
3. **Pendaftaran**: Registrasi pasien baru/lama, penerbitan nomor rekam medis, pembuatan nomor kunjungan dan tiket antrean poli.
4. **Perawat**: Input hasil pemeriksaan awal tanda-tanda vital (vital signs), riwayat alergi, dan keluhan awal pasien.
5. **Dokter**: Akses antrean pasien poli, anamnesis, pemeriksaan fisik, diagnosis ICD-10, tindakan medis, e-resep, dan finalisasi RME.
6. **Apoteker**: Penerimaan resep elektronik, peracikan obat, verifikasi penyerahan obat, manajemen batch & mutasi stok farmasi.
7. **Kasir**: Penerbitan invoice/tagihan pelayanan, pemrosesan pembayaran tunai/transfer/QRIS, cetak struk/kuitansi, rekap kas harian.
8. **Pemilik Klinik**: Dasbor eksekutif, analisis pendapatan, tren kunjungan pasien, laporan mutu dan kinerja layanan klinik.

---

## 4. Analisis Modul Fungsional

### 4.1 Modul Autentikasi & Audit Log
- **Fitur**:
  - Halaman masuk (login) terproteksi dengan pembatasan status akun aktif.
  - Sesi cookie aman dengan masa kedaluwarsa 8 jam (sliding expiration).
  - Mekanisme keluar (logout) aman.
  - Pencatatan seluruh jejak aktivitas pengguna ke tabel `log_audit` (Pengguna, Aktivitas, Modul, IP, Waktu, Keterangan).

### 4.2 Modul Dasbor Operasional
- **Fitur**:
  - Kartu Metrik KPI Real-time: Pasien Hari Ini, Pasien Baru, Pasien Lama, Antrean Menunggu, Pemeriksaan Selesai, Pendapatan Hari Ini, Tagihan Belum Lunas, Obat Menipis.
  - Tabel antrean langsung hari ini dengan indikator status pemanggilan.
  - Peringatan dini obat hampir habis di bawah batas stok minimum.
  - Aliran log aktivitas audit terkini.

### 4.3 Modul Manajemen Pasien
- **Aturan Data Pasien**:
  - Generator otomatis Nomor Rekam Medis dengan format: `RM-TAHUN-NOMOR` (contoh: `RM-2026-0001`).
  - Nomor Induk Kependudukan (NIK) 16 digit terindeks.
  - Kelengkapan biodata: Nama Lengkap, Jenis Kelamin, Tanggal Lahir, Tempat Lahir, Alamat, No. HP, Golongan Darah, Kontak Darurat.
  - Penjamin default: Pasien Umum atau Pasien BPJS (disertai No. Kartu BPJS).
  - Penghapusan aman menggunakan pendekatan *Soft Delete* (`apakah_dihapus = true`) guna menjaga integritas riwayat medis.

### 4.4 Modul Pendaftaran & Antrean Poli
- **Alur Pendaftaran**:
  - Pemilihan pasien baru (input cepat) atau pencarian pasien lama (via NIK, No. RM, atau Nama).
  - Pemilihan Poliklinik tujuan dan Dokter yang bertugas.
  - Penetapan penjamin kunjungan (Umum atau BPJS).
  - Pembuatan Nomor Kunjungan unik.
  - Generator Nomor Antrean otomatis harian yang unik berdasarkan tanggal dan poli (contoh: `UMU-001`, `GIG-001`, `KIA-001`).
  - Manajemen status antrean: `Menunggu` -> `Dipanggil` -> `DalamPemeriksaan` -> `Selesai` / `Batal`.

### 4.5 Modul Pemeriksaan Awal (Triage / Vital Signs)
- **Parameter Pemeriksaan**:
  - Tekanan Darah (Sistolik & Diastolik dalam mmHg).
  - Berat Badan (kg) & Tinggi Badan (cm) -> Perhitungan BMI/IMT.
  - Suhu Tubuh (°C), Denyut Nadi (bpm), Frekuensi Pernapasan (x/menit).
  - Keluhan awal dan konfirmasi riwayat alergi obat/makanan.
  - Catatan khusus perawat pengkaji.

### 4.6 Modul Pemeriksaan Dokter & Rekam Medis Elektronik (RME)
- **Alur Pelayanan Dokter**:
  - Daftar tunggu pasien sesuai antrean poli dokter terkait.
  - Riwayat kunjungan masa lalu pasien secara terintegrasi.
  - Pencatatan Anamnesis (keluhan utama, RPS, RPD) dan Pemeriksaan Fisik.
  - Penetapan Diagnosis berbasis standar **ICD-10** (Diagnosis Primer dan Sekunder).
  - Input Tindakan Medis yang diberikan ke pasien.
  - Pembuatan Resep Obat elektronik (e-prescription) lengkap dengan aturan pakai.
  - Rencana tindak lanjut dan rujukan fasilitas kesehatan tingkat lanjut.
  - **Integritas Medis**: Finalisasi rekam medis mengunci data. Koreksi setelah finalisasi wajib menyertakan alasan koreksi, identitas dokter pengoreksi, dan waktu perubahan.

### 4.7 Modul Farmasi & Manajemen Obat
- **Fitur Persediaan & Resep**:
  - Master data obat (Kode, Nama, Kategori, Satuan, Harga Beli, Harga Jual, Stok Minimum).
  - Manajemen Batch Obat, Nomor Lot, dan Tanggal Kedaluwarsa (kadaluwarsa).
  - Antrean resep obat masuk dari ruang pemeriksaan dokter.
  - Konfirmasi penyerahan obat kepada pasien oleh apoteker/petugas farmasi.
  - **Prinsip Validasi Transaksi**: Pengurangan stok fisik obat dan pencatatan kartu mutasi obat **hanya** dieksekusi setelah penyerahan obat dikonfirmasi.
  - Riwayat mutasi stok obat (Masuk, Keluar, Penyesuaian/Opname, Retur).
  - Master supplier dan pencatatan faktur pembelian obat.

### 4.8 Modul Kasir & Pembayaran
- **Komponen Tagihan & Pembayaran**:
  - Kalkulasi tagihan otomatis: Jasa Administrasi + Jasa Konsultasi Dokter + Tindakan Medis + Total Obat/Resep.
  - Pemisahan alur penjamin: Pasien Umum (pembayaran tunai/non-tunai) vs Pasien BPJS (administrasi klaim/bebas bayar sesuai hak kelas).
  - Otorisasi diskon/keringanan biaya.
  - Metode pembayaran: Tunai, Transfer Bank, QRIS.
  - Perhitungan nominal bayar dan uang kembalian.
  - Pencetakan Struk / Kuitansi Pembayaran resmi.
  - Rekapitulasi Kas Harian loket kasir (Saldo Awal, Total Pemasukan, Total Pengeluaran, Saldo Akhir, Buka/Tutup Kas).

### 4.9 Modul Master Data & Laporan
- **Master Data**: Poliklinik, Dokter, Perawat, Jadwal Praktik, Tindakan Medis, Tarif Layanan, Kategori Obat, Satuan Obat, Supplier.
- **Laporan Klinik**: Laporan kunjungan harian/bulanan, laporan demografi pasien baru vs lama, laporan pendapatan kasir, laporan penggunaan dan mutasi obat, laporan obat kedaluwarsa, serta audit trail.

---

## 5. Arsitektur Perangkat Lunak

Aplikasi menggunakan pendekatan **Modular Monolith MVC** yang mengutamakan struktur kode bersih, maintainable, dan berkinerja tinggi:

```
┌─────────────────────────────────────────────────────────────┐
│                    LAPISAN TAMPILAN (VIEW)                  │
│   Razor Views (.cshtml), Layout, Partials, UI Bootstrap 5   │
│   Folder: Views/Akun, Views/Beranda, Views/Shared           │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│                 LAPISAN PENGONTROL (CONTROLLER)             │
│   Validasi Request, Alur Bisnis, Otorisasi RBAC             │
│   Folder: Controllers/AkunController, BerandaController     │
│   Transfer Data: ViewModels (MasukViewModel, DasborVM)      │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│                     LAPISAN AKSES DATA (ORM)                │
│   Entity Framework Core, KlinikDbContext, Pomelo MySql      │
│   Folder: Data/KlinikDbContext.cs, Data/InisialisasiDatabase│
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│                     LAPISAN MODEL ENTITAS                   │
│   32 Entitas Database dalam Bahasa Indonesia                │
│   Tabel & Kolom berformat snake_case                        │
│   Folder: Models/                                           │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│                     DATABASE SERVER MYSQL                   │
│   MySQL 10.4 / 8.0 — Database: db_sim_klinik                │
│   Foreign Keys, Primary Keys, Indexes, Soft Delete          │
└─────────────────────────────────────────────────────────────┘
```

---

## 6. Standar Penamaan Kode (Bahasa Indonesia)

Sesuai ketentuan mutlak sistem:
1. **Nama File & Class**: PascalCase Bahasa Indonesia (`Pasien.cs`, `Pendaftaran.cs`, `RekamMedis.cs`, `KlinikDbContext.cs`).
2. **Nama Method / Function**: PascalCase Bahasa Indonesia (`TambahPasien()`, `BuatNomorRekamMedis()`, `ProsesPembayaran()`).
3. **Nama Variabel & Parameter**: camelCase Bahasa Indonesia (`namaPasien`, `nomorRekamMedis`, `totalBiaya`).
4. **Nama Tabel & Kolom Database**: snake_case Bahasa Indonesia (`pasien`, `nomor_rekam_medis`, `tanggal_kunjungan`, `total_biaya_obat`).
5. **Komentar Kode**: Bahasa Indonesia yang baku dan informatif.
