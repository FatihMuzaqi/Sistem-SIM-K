# STRUKTUR PROJECT — SIM KLINIK

Dokumentasi ini menjabarkan arsitektur fisik direktori, pemetaan file kode, konvensi penamaan Bahasa Indonesia, dan dependensi pustaka pada proyek **SIM Klinik**.

---

## 1. Pohon Direktori Proyek

```
c:\Users\ACER\Documents\PEMROGRAMMAN\.NET SIMRS KLINIK/
├── Controllers/                    # Pengontrol HTTP dan orkestrasi proses bisnis
│   ├── AkunController.cs           # Autentikasi: Masuk, Keluar, Akses Ditolak, Audit Log
│   └── BerandaController.cs        # Dasbor utama: Agregasi metrik KPI dan antrean realtime
├── Data/                           # Lapisan akses data EF Core dan Seeder
│   ├── InisialisasiDatabase.cs     # Pembenihan awal: 8 Role, Super Admin, Master Data
│   └── KlinikDbContext.cs          # Konteks database EF Core pemetaan 38 tabel MySQL
├── Migrations/                     # Rekam jejak migrasi skema database EF Core
│   ├── 20261129165149_InisialisasiAwalSimKlinik.cs
│   └── KlinikDbContextModelSnapshot.cs
├── Models/                         # Entitas model database (Bahasa Indonesia & snake_case)
│   ├── Antrean.cs                  # Antrean harian pasien poliklinik
│   ├── BatchObat.cs                # Manajemen batch & kedaluwarsa obat
│   ├── DetailDiagnosis.cs          # Rincian diagnosis pasien (primer/sekunder)
│   ├── DetailPembelianObat.cs      # Rincian item faktur pembelian obat
│   ├── DetailResep.cs              # Rincian obat dalam e-resep dokter
│   ├── DetailTagihan.cs            # Rincian komponen biaya pada invoice
│   ├── Diagnosis.cs                # Master data diagnosis standar ICD-10
│   ├── Dokter.cs                   # Master data dokter & spesialisasi
│   ├── JadwalDokter.cs             # Jadwal praktik mingguan dokter
│   ├── KasHarian.cs                # Rekapitulasi kas harian loket kasir
│   ├── KategoriObat.cs             # Master kategori perbekalan farmasi
│   ├── LogAudit.cs                 # Pencatatan riwayat audit aktivitas sistem
│   ├── MutasiObat.cs               # Kartu stok riwayat mutasi masuk/keluar
│   ├── Obat.cs                     # Master data obat & stok fisik
│   ├── Pasien.cs                   # Master pasien, NIK, No. RM otomatis
│   ├── Pembayaran.cs               # Transaksi penerimaan kasir (Tunai/Transfer/QRIS)
│   ├── PembelianObat.cs            # Transaksi pengadaan obat dari distributor
│   ├── PemeriksaanAwal.cs          # Tanda-tanda vital / triage keperawatan
│   ├── Pendaftaran.cs              # Pendaftaran kunjungan pasien rawat jalan
│   ├── Pengguna.cs                 # Entitas akun pengguna (mewarisi IdentityUser)
│   ├── PeranPengguna.cs            # Entitas peran akses (mewarisi IdentityRole)
│   ├── Perawat.cs                  # Master data perawat klinik
│   ├── Poli.cs                     # Master unit poliklinik klinik
│   ├── RekamMedis.cs               # RME pemeriksaan fisik, anamnesis, finalisasi
│   ├── Resep.cs                    # Lembar e-resep dokter untuk farmasi
│   ├── SatuanObat.cs               # Master satuan sediaan obat
│   ├── StokObat.cs                 # Posisi stok obat per lokasi penyimpanan
│   ├── Supplier.cs                 # Master distributor farmasi
│   ├── Tagihan.cs                  # Lembar tagihan/invoice pasien
│   ├── TarifLayanan.cs             # Master tarif administrasi & konsultasi
│   ├── Tindakan.cs                 # Master tarif tindakan medis klinik
│   └── TindakanPasien.cs           # Tindakan medis yang diberikan ke pasien
├── Properties/
│   └── launchSettings.json         # Konfigurasi profil eksekusi HTTP (5105) & HTTPS (7208)
├── ViewModels/                     # Model data perantara tampilan dan validasi form
│   ├── DasborViewModel.cs          # Data metrik KPI, antrean, dan peringatan obat
│   ├── GalatViewModel.cs           # Penanganan informasi galat/exception
│   └── MasukViewModel.cs           # Validasi formulir login pengguna
├── Views/                          # Tampilan antarmuka Razor (.cshtml)
│   ├── Akun/
│   │   ├── AksesDitolak.cshtml     # Halaman informasi hak akses ditolak
│   │   └── Masuk.cshtml            # Halaman formulir login sistem responsif
│   ├── Beranda/
│   │   └── Index.cshtml            # Dasbor operasional klinik & 8 KPI cards
│   ├── Shared/
│   │   ├── _Layout.cshtml          # Master template: Sidebar + Topbar + Konten
│   │   ├── _NavigasiAtas.cshtml    # Bilah atas: Jam digital realtime & dropdown profil
│   │   ├── _Notifikasi.cshtml      # Alert partial pesan sukses/peringatan/galat
│   │   ├── _Sidebar.cshtml         # Sidebar navigasi vertikal bernuansa Dark Navy
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml            # Halaman penanganan galat sistem
│   ├── _ViewImports.cshtml         # Impor namespace global untuk Razor Views
│   └── _ViewStart.cshtml           # Penetapan default master layout
├── wwwroot/                        # Aset statis client-side
│   ├── css/
│   │   └── site.css                # Palet tema Dark Navy, Biru Medis, kartu KPI, tabel
│   ├── js/
│   │   └── site.js                 # Skrip kustom client-side
│   └── lib/                        # Pustaka frontend bawaan (Bootstrap 5, jQuery)
├── appsettings.json                # Konfigurasi koneksi MySQL db_sim_klinik
├── appsettings.Development.json    # Konfigurasi lingkungan pengembangan
├── Program.cs                      # Entry point, registrasi DI, pipeline middleware
├── RANCANGAN_SISTEM.md             # Dokumen spesifikasi teknis dan modul sistem
├── ROADMAP_PENGEMBANGAN.md         # Dokumen tahapan pengembangan sistem
├── SimKlinik.csproj                # Berkas konfigurasi proyek .NET 10
└── STRUKTUR_PROJECT.md             # Dokumen struktur direktori dan file
```

---

## 2. Rincian Pustaka & Paket NuGet

| Paket NuGet | Versi | Fungsi |
| :--- | :--- | :--- |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | `9.0.2` | Pengelolaan akun pengguna, password hashing, dan peran |
| `Microsoft.EntityFrameworkCore` | `9.0.2` | ORM inti untuk pemetaan objek ke relasional |
| `Microsoft.EntityFrameworkCore.Design` | `9.0.2` | Dukungan perkakas design-time migrasi database |
| `Microsoft.EntityFrameworkCore.Tools` | `9.0.2` | Dukungan perintah CLI `dotnet ef` |
| `Pomelo.EntityFrameworkCore.MySql` | `9.0.0` | Provider database MySQL berperforma tinggi untuk EF Core |
| `MySqlConnector` | `2.4.0` | Driver konektor resmi ADO.NET MySQL |

---

## 3. Konfigurasi Port & Jalur Akses

- **HTTP Endpoint**: `http://localhost:5105`
- **HTTPS Endpoint**: `https://localhost:7208`
- **Target Framework**: .NET 10 LTS (`net10.0`)
- **Database Server**: MySQL `localhost:3306`, Database: `db_sim_klinik`, User: `root`
