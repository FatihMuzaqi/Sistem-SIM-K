# ROADMAP PENGEMBANGAN — SIM KLINIK (SISTEM INFORMASI MANAJEMEN KLINIK)

Dokumen ini memetakan tahapan implementasi bertahap (*staged incremental roadmap*) untuk pembangunan aplikasi **SIM Klinik**. Setiap fase dirancang memiliki batasan tugas yang terukur, dapat diuji secara independen, dan tidak merusak modul sebelumnya.

---

## 📌 Phase 0 — Analisis Workspace, Fondasi Proyek, Konfigurasi Database & Dokumentasi
> **Status: SELESAI (DONE)**

- [x] Inisialisasi proyek ASP.NET Core MVC .NET 10 LTS (`net10.0`).
- [x] Instalasi paket Entity Framework Core dan Pomelo MySQL.
- [x] Konfigurasi koneksi MySQL `db_sim_klinik` pada port 3306.
- [x] Pembuatan 32 entitas model dalam Bahasa Indonesia dan penamaan tabel/kolom format snake_case.
- [x] Migrasi database awal (`InisialisasiAwalSimKlinik`) menghasilkan 38 tabel relasional.
- [x] Database seeder otomatis untuk 8 Role, Super Admin, Poliklinik, Satuan/Kategori Obat, Tarif, Tindakan, dan ICD-10.
- [x] Implementasi ASP.NET Core Identity & Cookie Authentication.
- [x] Pembuatan pengontrol autentikasi `AkunController` (Masuk, Keluar, Akses Ditolak, Audit Log).
- [x] Pembuatan layout profesional bernuansa Dark Navy & Biru Medis dengan bilah samping (sidebar) dan bilah atas (topbar).
- [x] Pembuatan `BerandaController` dan tampilan Dasbor awal lengkap dengan 8 kartu KPI real-time.
- [x] Penyusunan dokumentasi: `RANCANGAN_SISTEM.md`, `STRUKTUR_PROJECT.md`, dan `ROADMAP_PENGEMBANGAN.md`.

---

## 📌 Phase 1 — Modul Manajemen Pasien & Rekam Medis Dasar
> **Status: MENUNGGU PERSETUJUAN (PENDING)**

- [ ] Pembuatan `PasienController` untuk operasi CRUD data pasien.
- [ ] Implementasi generator otomatis Nomor Rekam Medis: `RM-TAHUN-NOMOR` (contoh: `RM-2026-0001`).
- [ ] Validasi keunikan Nomor Induk Kependudukan (NIK) 16 digit.
- [ ] Formulir pendaftaran pasien baru lengkap (Biodata, Kontak Darurat, Penjamin Umum/BPJS, No. Kartu BPJS).
- [ ] Formulir pencarian & pengubahan data pasien lama (Pencarian via No. RM, NIK, atau Nama).
- [ ] Halaman profil detail pasien dan rekapitulasi riwayat kunjungan.
- [ ] Implementasi mekanisme penghapusan aman (*Soft Delete*).
- [ ] Pembuatan unit / functional test untuk Modul Pasien.

---

## 📌 Phase 2 — Modul Pendaftaran Kunjungan & Sistem Antrean Poli
> **Status: RENCANA (PENDING)**

- [ ] Pembuatan `PendaftaranController` dan `AntreanController`.
- [ ] Alur pendaftaran kunjungan: Pemilihan pasien, pemilihan poli tujuan, dokter yang bertugas, dan jenis penjamin (Umum / BPJS).
- [ ] Pembuatan Nomor Kunjungan otomatis harian.
- [ ] Generator Nomor Antrean otomatis harian yang unik per tanggal dan per poli (contoh: `UMU-001`, `GIG-001`).
- [ ] Antarmuka antrean harian dan loket pemanggilan pasien (Status: Menunggu, Dipanggil, Dalam Pemeriksaan, Selesai, Batal).
- [ ] Layar panggil antrean visual untuk ruang tunggu pasien.
- [ ] Pengujian fungsional modul pendaftaran dan antrean.

---

## 📌 Phase 3 — Modul Pemeriksaan Awal (Triage) & Rekam Medis Elektronik (RME)
> **Status: RENCANA (PENDING)**

- [ ] Pembuatan `PemeriksaanAwalController` (Antarmuka Triage untuk Perawat):
  - Pencatatan tanda-tanda vital (Tekanan Darah, Berat Badan, Tinggi Badan, Suhu, Denyut Nadi, Pernapasan).
  - Skrining alergi obat/makanan dan keluhan awal.
- [ ] Pembuatan `RekamMedisController` (Antarmuka Pelayanan Dokter):
  - Akses antrean pasien yang telah melewati pemeriksaan awal perawat.
  - Form input Anamnesis dan Pemeriksaan Fisik.
  - Pencarian dan pemilihan diagnosis standar ICD-10 (Diagnosis Primer dan Sekunder).
  - Input Tindakan Medis yang diberikan ke pasien.
  - Pembuatan e-resep obat untuk instalasi farmasi.
  - Mekanisme **Finalisasi Rekam Medis** (penguncian data medis agar tidak dapat diubah sembarangan).
  - Mekanisme koreksi rekam medis berotorisasi (mencatat identitas dokter, alasan koreksi, dan waktu).
- [ ] Pengujian fungsional modul pemeriksaan dan integritas data medis.

---

## 📌 Phase 4 — Modul Farmasi & Manajemen Persediaan Obat
> **Status: RENCANA (PENDING)**

- [ ] Pembuatan `ObatController`, `ResepController`, dan `PengadaanObatController`.
- [ ] Pengelolaan master data obat, kategori obat, satuan obat, dan stok minimum.
- [ ] Pengelolaan Batch Obat, Nomor Lot, dan Tanggal Kedaluwarsa.
- [ ] Antarmuka antrean resep masuk dari ruang pemeriksaan dokter.
- [ ] Verifikasi peracikan dan konfirmasi penyerahan obat ke pasien oleh apoteker.
- [ ] **Validasi Transaksi Kritis**: Pengurangan stok obat fisik dan pencatatan kartu mutasi obat otomatis saat penyerahan obat dikonfirmasi.
- [ ] Manajemen mutasi stok obat (Masuk, Keluar, Penyesuaian/Opname).
- [ ] Master supplier dan pencatatan transaksi pembelian/pengadaan obat.
- [ ] Pengujian transaksi mutasi stok farmasi.

---

## 📌 Phase 5 — Modul Kasir & Pembayaran
> **Status: RENCANA (PENDING)**

- [ ] Pembuatan `KasirController` dan `PembayaranController`.
- [ ] Pembuatan lembar tagihan/invoice otomatis mengagregasi biaya administrasi, konsultasi dokter, tindakan medis, dan biaya obat.
- [ ] Pemisahan alur penjamin:
  - Pasien Umum: Pembayaran via Tunai, Transfer Bank, atau QRIS.
  - Pasien BPJS: Verifikasi administrasi kepesertaan/penjamin (bebas bayar tindakan tercakup).
- [ ] Fitur otorisasi diskon / keringanan biaya.
- [ ] Pencetakan Struk / Kuitansi Pembayaran resmi.
- [ ] Pengelolaan Kas Harian kasir (Buka Kas, Pemasukan, Pengeluaran, Tutup Kas, Rekapitulasi Kasir).
- [ ] Pembatalan transaksi pembayaran dengan otorisasi khusus dan pencatatan alasan.
- [ ] Pengujian alur pembayaran dan kasir.

---

## 📌 Phase 6 — Master Data, Manajemen Pengguna, Laporan & Pengujian Menyeluruh
> **Status: RENCANA (PENDING)**

- [ ] CRUD Master Data: Poliklinik, Dokter, Perawat, Jadwal Dokter, Tarif Layanan, Supplier.
- [ ] Modul Manajemen Pengguna: Tambah user, edit profil, ganti kata sandi, aktivasi/nonaktivasi akun, penugasan 8 peran.
- [ ] Modul Laporan Operasional Klinik:
  - Laporan Kunjungan Pasien (filter periode tanggal dan poli).
  - Laporan Demografi Pasien Baru vs Pasien Lama.
  - Laporan Keuangan & Pendapatan Kasir.
  - Laporan Pelayanan Dokter & Tindakan Medis.
  - Laporan Penggunaan & Persediaan Obat.
  - Laporan Obat Hampir Habis & Kedaluwarsa.
  - Laporan Audit Trail Aktivitas Pengguna.
  - Fitur cetak format cetak ramah printer / ekspor PDF dan Excel.
- [ ] Pengujian menyeluruh (*End-to-End Testing*) dari pendaftaran hingga kasir dan laporan.
- [ ] Dokumentasi panduan operasional pengguna (*User Manual*).
