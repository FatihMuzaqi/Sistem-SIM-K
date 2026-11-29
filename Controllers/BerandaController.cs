using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimKlinik.Data;
using SimKlinik.Models;
using SimKlinik.ViewModels;

namespace SimKlinik.Controllers
{
    /// <summary>
    /// Pengontrol halaman utama dan dasbor sistem SIM Klinik
    /// </summary>
    [Authorize]
    public class BerandaController : Controller
    {
        private readonly KlinikDbContext _konteks;
        private readonly UserManager<Pengguna> _pengelolaPengguna;

        public BerandaController(KlinikDbContext konteks, UserManager<Pengguna> pengelolaPengguna)
        {
            _konteks = konteks;
            _pengelolaPengguna = pengelolaPengguna;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pengguna = await _pengelolaPengguna.GetUserAsync(User);
            var peran = pengguna?.Peran ?? "Pengguna";

            var hariIni = DateTime.Today;
            var besok = hariIni.AddDays(1);

            // Statistik Kunjungan & Pasien
            var totalPasienHariIni = await _konteks.Pendaftaran
                .CountAsync(p => p.TanggalKunjungan >= hariIni && p.TanggalKunjungan < besok);

            var totalPasienBaru = await _konteks.Pasien
                .CountAsync(p => p.WaktuDaftar >= hariIni && p.WaktuDaftar < besok);

            var totalPasienLama = Math.Max(0, totalPasienHariIni - totalPasienBaru);

            // Statistik Antrean
            var jumlahAntreanMenunggu = await _konteks.Antrean
                .CountAsync(a => a.TanggalAntrean == hariIni && a.StatusAntrean == "Menunggu");

            var totalPemeriksaanSelesai = await _konteks.Antrean
                .CountAsync(a => a.TanggalAntrean == hariIni && a.StatusAntrean == "Selesai");

            // Statistik Keuangan & Kasir
            var pendapatanHariIni = await _konteks.Pembayaran
                .Where(p => p.WaktuPembayaran >= hariIni && p.WaktuPembayaran < besok && p.StatusPembayaran == "Berhasil")
                .SumAsync(p => (decimal?)p.JumlahDibayar) ?? 0;

            var transaksiBelumLunas = await _konteks.Tagihan
                .CountAsync(t => t.StatusTagihan == "Belum Lunas");

            // Statistik Obat Menipis
            var obatHampirHabis = await _konteks.Obat
                .CountAsync(o => o.ApakahAktif && !o.ApakahDihapus && o.StokSaatIni <= o.StokMinimum);

            // Daftar Antrean Terkini Hari Ini
            var daftarAntrean = await _konteks.Antrean
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Pasien)
                .Include(a => a.Poli)
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Dokter)
                .Where(a => a.TanggalAntrean == hariIni)
                .OrderBy(a => a.Urutan)
                .Take(7)
                .Select(a => new ItemAntreanDasbor
                {
                    NomorAntrean = a.NomorAntrean,
                    NomorRekamMedis = a.Pendaftaran != null && a.Pendaftaran.Pasien != null ? a.Pendaftaran.Pasien.NomorRekamMedis : "-",
                    NamaPasien = a.Pendaftaran != null && a.Pendaftaran.Pasien != null ? a.Pendaftaran.Pasien.NamaPasien : "-",
                    NamaPoli = a.Poli != null ? a.Poli.NamaPoli : "-",
                    NamaDokter = a.Pendaftaran != null && a.Pendaftaran.Dokter != null ? a.Pendaftaran.Dokter.NamaDokter : "-",
                    StatusAntrean = a.StatusAntrean,
                    JenisPasien = a.Pendaftaran != null ? a.Pendaftaran.JenisPasien : "Umum"
                })
                .ToListAsync();

            // Daftar Obat Hampir Habis
            var daftarObatMenipis = await _konteks.Obat
                .Include(o => o.KategoriObat)
                .Include(o => o.SatuanObat)
                .Where(o => o.ApakahAktif && !o.ApakahDihapus && o.StokSaatIni <= o.StokMinimum)
                .OrderBy(o => o.StokSaatIni)
                .Take(5)
                .Select(o => new ItemObatMenipisDasbor
                {
                    KodeObat = o.KodeObat,
                    NamaObat = o.NamaObat,
                    Kategori = o.KategoriObat != null ? o.KategoriObat.NamaKategori : "-",
                    StokSaatIni = o.StokSaatIni,
                    StokMinimum = o.StokMinimum,
                    Satuan = o.SatuanObat != null ? o.SatuanObat.NamaSatuan : "Item"
                })
                .ToListAsync();

            // Riwayat Aktivitas Audit Terkini
            var aktivitasTerbaru = await _konteks.LogAudit
                .OrderByDescending(l => l.WaktuAktivitas)
                .Take(6)
                .Select(l => new ItemAktivitasTerbaruDasbor
                {
                    Pengguna = l.NamaPengguna,
                    Aktivitas = l.Aktivitas,
                    Modul = l.Modul,
                    Waktu = l.WaktuAktivitas
                })
                .ToListAsync();

            var dasborModel = new DasborViewModel
            {
                NamaPengguna = pengguna?.UserName ?? "Pengguna",
                NamaLengkap = pengguna?.NamaLengkap ?? "Pengguna SIM Klinik",
                PeranPengguna = peran,
                TanggalHariIni = hariIni,
                TotalPasienHariIni = totalPasienHariIni,
                TotalPasienBaru = totalPasienBaru,
                TotalPasienLama = totalPasienLama,
                JumlahAntreanMenunggu = jumlahAntreanMenunggu,
                TotalPemeriksaanSelesai = totalPemeriksaanSelesai,
                PendapatanHariIni = pendapatanHariIni,
                TransaksiBelumLunas = transaksiBelumLunas,
                JumlahObatHampirHabis = obatHampirHabis,
                AntreanHariIni = daftarAntrean,
                DaftarObatMenipis = daftarObatMenipis,
                AktivitasTerbaru = aktivitasTerbaru
            };

            return View(dasborModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Galat()
        {
            return View(new GalatViewModel { PermintaanId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
