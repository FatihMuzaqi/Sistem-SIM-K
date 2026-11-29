using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimKlinik.Models;

namespace SimKlinik.Data
{
    /// <summary>
    /// Kelas pembenihan data awal (data seeder) untuk hak akses, pengguna super admin, dan master data klinik
    /// </summary>
    public static class InisialisasiDatabase
    {
        public static async Task BenihkanDataAwal(IServiceProvider penyediaLayanan)
        {
            var konteks = penyediaLayanan.GetRequiredService<KlinikDbContext>();
            var pengelolaPeran = penyediaLayanan.GetRequiredService<RoleManager<PeranPengguna>>();
            var pengelolaPengguna = penyediaLayanan.GetRequiredService<UserManager<Pengguna>>();

            // 1. Pembenihan Daftar Peran (Roles)
            string[] daftarPeran = new[]
            {
                "Super Admin",
                "Admin Klinik",
                "Pendaftaran",
                "Perawat",
                "Dokter",
                "Apoteker",
                "Kasir",
                "Pemilik Klinik"
            };

            foreach (var namaPeran in daftarPeran)
            {
                if (!await pengelolaPeran.RoleExistsAsync(namaPeran))
                {
                    var peranBaru = new PeranPengguna(namaPeran)
                    {
                        Deskripsi = $"Hak akses pengguna sebagai {namaPeran}"
                    };
                    await pengelolaPeran.CreateAsync(peranBaru);
                }
            }

            // 2. Pembenihan Akun Super Admin Utama
            string surelSuperAdmin = "superadmin@simklinik.local";
            var superAdmin = await pengelolaPengguna.FindByEmailAsync(surelSuperAdmin);
            if (superAdmin == null)
            {
                superAdmin = new Pengguna
                {
                    UserName = "superadmin",
                    Email = surelSuperAdmin,
                    EmailConfirmed = true,
                    NamaLengkap = "Super Administrator SIM Klinik",
                    NomorIndukKaryawan = "KRY-001",
                    Peran = "Super Admin",
                    ApakahAktif = true,
                    WaktuDibuat = DateTime.Now
                };

                var hasilBuat = await pengelolaPengguna.CreateAsync(superAdmin, "Admin@123");
                if (hasilBuat.Succeeded)
                {
                    await pengelolaPengguna.AddToRoleAsync(superAdmin, "Super Admin");
                }
            }

            // 3. Pembenihan Master Poli
            if (!await konteks.Poli.AnyAsync())
            {
                konteks.Poli.AddRange(
                    new Poli { KodePoli = "UMU", NamaPoli = "Poli Umum", Deskripsi = "Pelayanan medis umum rawat jalan", ApakahAktif = true },
                    new Poli { KodePoli = "GIG", NamaPoli = "Poli Gigi & Mulut", Deskripsi = "Pelayanan kesehatan gigi dan mulut", ApakahAktif = true },
                    new Poli { KodePoli = "KIA", NamaPoli = "Poli KIA / Kebidanan", Deskripsi = "Kesehatan ibu, anak, dan KB", ApakahAktif = true }
                );
                await konteks.SaveChangesAsync();
            }

            // 4. Pembenihan Kategori Obat
            if (!await konteks.KategoriObat.AnyAsync())
            {
                konteks.KategoriObat.AddRange(
                    new KategoriObat { NamaKategori = "Analgesik & Antipiretik", Keterangan = "Pereda nyeri dan penurun panas" },
                    new KategoriObat { NamaKategori = "Antibiotik", Keterangan = "Obat antibakteri" },
                    new KategoriObat { NamaKategori = "Antasida & Saluran Cerna", Keterangan = "Lambung dan pencernaan" },
                    new KategoriObat { NamaKategori = "Vitamin & Suplemen", Keterangan = "Daya tahan tubuh" },
                    new KategoriObat { NamaKategori = "Antihistamin & Alergi", Keterangan = "Pereda gejala alergi" }
                );
                await konteks.SaveChangesAsync();
            }

            // 5. Pembenihan Satuan Obat
            if (!await konteks.SatuanObat.AnyAsync())
            {
                konteks.SatuanObat.AddRange(
                    new SatuanObat { NamaSatuan = "Tablet", Keterangan = "Sediaan tablet oral" },
                    new SatuanObat { NamaSatuan = "Kapsul", Keterangan = "Sediaan kapsul oral" },
                    new SatuanObat { NamaSatuan = "Botol Sirup", Keterangan = "Sediaan cair / sirup botol" },
                    new SatuanObat { NamaSatuan = "Salep Tube", Keterangan = "Sediaan salep topikal" },
                    new SatuanObat { NamaSatuan = "Ampul", Keterangan = "Sediaan injeksi ampul" }
                );
                await konteks.SaveChangesAsync();
            }

            // 6. Pembenihan Tarif Layanan
            if (!await konteks.TarifLayanan.AnyAsync())
            {
                konteks.TarifLayanan.AddRange(
                    new TarifLayanan { NamaLayanan = "Biaya Administrasi Pasien Baru", JenisLayanan = "Administrasi", Tarif = 15000, ApakahAktif = true },
                    new TarifLayanan { NamaLayanan = "Biaya Administrasi Pasien Lama", JenisLayanan = "Administrasi", Tarif = 10000, ApakahAktif = true },
                    new TarifLayanan { NamaLayanan = "Jasa Konsultasi Dokter Umum", JenisLayanan = "Konsultasi", Tarif = 35000, ApakahAktif = true },
                    new TarifLayanan { NamaLayanan = "Jasa Konsultasi Dokter Gigi", JenisLayanan = "Konsultasi", Tarif = 45000, ApakahAktif = true }
                );
                await konteks.SaveChangesAsync();
            }

            // 7. Pembenihan Master Tindakan
            if (!await konteks.Tindakan.AnyAsync())
            {
                konteks.Tindakan.AddRange(
                    new Tindakan { KodeTindakan = "TND-001", NamaTindakan = "Pembersihan Luka Ringan", Tarif = 25000, Deskripsi = "Perawatan dan pembersihan luka lecet/ringan", ApakahAktif = true },
                    new Tindakan { KodeTindakan = "TND-002", NamaTindakan = "Inhalasi Nebulizer", Tarif = 40000, Deskripsi = "Terapi uap nebulizer untuk sesak napas", ApakahAktif = true },
                    new Tindakan { KodeTindakan = "TND-003", NamaTindakan = "Pemberian Injeksi Intramuskular", Tarif = 20000, Deskripsi = "Suntik obat intramuskular", ApakahAktif = true },
                    new Tindakan { KodeTindakan = "TND-004", NamaTindakan = "Pemeriksaan Gula Darah Sewaktu (GDS)", Tarif = 15000, Deskripsi = "Cek rapid glukosa darah", ApakahAktif = true },
                    new Tindakan { KodeTindakan = "TND-005", NamaTindakan = "Pemeriksaan Asam Urat", Tarif = 15000, Deskripsi = "Cek rapid asam urat", ApakahAktif = true },
                    new Tindakan { KodeTindakan = "TND-006", NamaTindakan = "Pemeriksaan Kolesterol Total", Tarif = 20000, Deskripsi = "Cek rapid kolesterol", ApakahAktif = true }
                );
                await konteks.SaveChangesAsync();
            }

            // 8. Pembenihan Master Diagnosis ICD-10
            if (!await konteks.Diagnosis.AnyAsync())
            {
                konteks.Diagnosis.AddRange(
                    new Diagnosis { KodeICD10 = "A09", NamaDiagnosis = "Diare dan Gastroenteritis Infeksius", Deskripsi = "Infeksi saluran pencernaan akut", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "J00", NamaDiagnosis = "Nasofaringitis Akut (Common Cold)", Deskripsi = "Flu / batuk pilek biasa", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "J06.9", NamaDiagnosis = "Infeksi Saluran Pernapasan Akut (ISPA)", Deskripsi = "Infeksi pernapasan akut tidak spesifik", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "I10", NamaDiagnosis = "Hipertensi Esensial (Primer)", Deskripsi = "Tekanan darah tinggi", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "E11", NamaDiagnosis = "Diabetes Melitus Tipe 2", Deskripsi = "Kencing manis tidak bergantung insulin", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "K29.7", NamaDiagnosis = "Gastritis Tidak Spesifik", Deskripsi = "Radang lambung / maag", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "M79.1", NamaDiagnosis = "Mialgia", Deskripsi = "Nyeri pegal otot", ApakahAktif = true },
                    new Diagnosis { KodeICD10 = "R50.9", NamaDiagnosis = "Demam Tidak Spesifik", Deskripsi = "Kondisi febris / panas", ApakahAktif = true }
                );
                await konteks.SaveChangesAsync();
            }
        }
    }
}
