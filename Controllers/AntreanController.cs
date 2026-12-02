using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SimKlinik.Data;
using SimKlinik.Models;
using SimKlinik.ViewModels;

namespace SimKlinik.Controllers
{
    /// <summary>
    /// Pengontrol daftar antrean harian, pemanggilan pasien, dan pengelolaan status antrean
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran,Perawat,Dokter")]
    public class AntreanController : Controller
    {
        private readonly KlinikDbContext _konteks;

        private static readonly HashSet<string> StatusValid = new(StringComparer.Ordinal)
        {
            "Menunggu",
            "Dipanggil",
            "DalamPemeriksaan",
            "Selesai",
            "Batal",
            "TidakHadir"
        };

        public AntreanController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Antrean
        public async Task<IActionResult> Index(DateTime? tanggal, int? poliId, string? status, string? cari)
        {
            var tanggalFilter = (tanggal ?? DateTime.Today).Date;

            var kueriDasar = _konteks.Antrean
                .Include(a => a.Poli)
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Pasien)
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Dokter)
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.JadwalDokter)
                .AsNoTracking()
                .Where(a => a.TanggalAntrean.Date == tanggalFilter);

            var semuaHariIni = await kueriDasar
                .OrderBy(a => a.PoliId)
                .ThenBy(a => a.Urutan)
                .ToListAsync();

            // Statistik berdasarkan seluruh data antrean pada tanggal (atau poli jika dipilih)
            var sumberStatistik = poliId.HasValue && poliId.Value > 0
                ? semuaHariIni.Where(a => a.PoliId == poliId.Value).ToList()
                : semuaHariIni;

            var daftarTersaring = sumberStatistik.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                daftarTersaring = daftarTersaring.Where(a => a.StatusAntrean == status);
            }

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                daftarTersaring = daftarTersaring.Where(a =>
                    a.NomorAntrean.Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ||
                    (a.Pendaftaran?.NomorKunjungan.Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.Pendaftaran?.Pasien?.NamaPasien.Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.Pendaftaran?.Pasien?.NomorRekamMedis.Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.Pendaftaran?.Dokter?.NamaDokter.Contains(kataKunci, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            var model = new DaftarAntreanViewModel
            {
                TanggalAntrean = tanggalFilter,
                PoliIdDipilih = poliId,
                StatusDipilih = status,
                KataKunci = cari,
                DaftarAntrean = daftarTersaring.ToList(),
                AntreanSedangDipanggil = sumberStatistik
                    .Where(a => a.StatusAntrean == "Dipanggil" || a.StatusAntrean == "DalamPemeriksaan")
                    .OrderByDescending(a => a.WaktuPanggil ?? DateTime.MinValue)
                    .ToList(),
                JumlahMenunggu = sumberStatistik.Count(a => a.StatusAntrean == "Menunggu"),
                JumlahDipanggil = sumberStatistik.Count(a => a.StatusAntrean == "Dipanggil"),
                JumlahDalamPemeriksaan = sumberStatistik.Count(a => a.StatusAntrean == "DalamPemeriksaan"),
                JumlahSelesai = sumberStatistik.Count(a => a.StatusAntrean == "Selesai"),
                JumlahBatalTidakHadir = sumberStatistik.Count(a => a.StatusAntrean == "Batal" || a.StatusAntrean == "TidakHadir")
            };

            ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).OrderBy(p => p.NamaPoli).ToListAsync(), "Id", "NamaPoli", poliId);
            return View(model);
        }

        // POST: Antrean/Panggil/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Panggil(long id, DateTime? tanggal, int? poliId)
        {
            var antrean = await _konteks.Antrean
                .Include(a => a.Poli)
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Pasien)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (antrean == null)
            {
                TempData["PesanGalat"] = "Data antrean tidak ditemukan.";
                return RedirectToAction(nameof(Index), new { tanggal = tanggal?.ToString("yyyy-MM-dd"), poliId });
            }

            if (antrean.StatusAntrean == "Selesai" || antrean.StatusAntrean == "Batal")
            {
                TempData["PesanPeringatan"] = $"Antrean {antrean.NomorAntrean} sudah berstatus {antrean.StatusAntrean}.";
                return RedirectToAction(nameof(Index), new { tanggal = antrean.TanggalAntrean.ToString("yyyy-MM-dd"), poliId });
            }

            antrean.StatusAntrean = "Dipanggil";
            antrean.WaktuPanggil = DateTime.Now;
            if (antrean.Pendaftaran != null)
            {
                antrean.Pendaftaran.StatusPendaftaran = "Dipanggil";
            }

            await _konteks.SaveChangesAsync();

            var namaPasien = antrean.Pendaftaran?.Pasien?.NamaPasien ?? "Pasien";
            var namaPoli = antrean.Poli?.NamaPoli ?? "Poli";
            await CatatAudit("Panggil Antrean", $"Memanggil antrean {antrean.NomorAntrean} - {namaPasien} ke {namaPoli}");

            TempData["PesanSukses"] = $"Memanggil antrean {antrean.NomorAntrean} atas nama {namaPasien} menuju {namaPoli}.";
            TempData["NomorAntreanDipanggil"] = $"{antrean.NomorAntrean}|{namaPasien}|{namaPoli}";
            return RedirectToAction(nameof(Index), new { tanggal = antrean.TanggalAntrean.ToString("yyyy-MM-dd"), poliId });
        }

        // POST: Antrean/PanggilBerikutnya
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PanggilBerikutnya(int? poliId, DateTime? tanggal)
        {
            var tanggalFilter = (tanggal ?? DateTime.Today).Date;

            var kueri = _konteks.Antrean
                .Include(a => a.Poli)
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Pasien)
                .Where(a => a.TanggalAntrean.Date == tanggalFilter && a.StatusAntrean == "Menunggu");

            if (poliId.HasValue && poliId.Value > 0)
            {
                kueri = kueri.Where(a => a.PoliId == poliId.Value);
            }

            var antreanBerikutnya = await kueri
                .OrderBy(a => a.Urutan)
                .FirstOrDefaultAsync();

            if (antreanBerikutnya == null)
            {
                TempData["PesanPeringatan"] = "Tidak ada antrean dengan status Menunggu saat ini.";
                return RedirectToAction(nameof(Index), new { tanggal = tanggalFilter.ToString("yyyy-MM-dd"), poliId });
            }

            antreanBerikutnya.StatusAntrean = "Dipanggil";
            antreanBerikutnya.WaktuPanggil = DateTime.Now;
            if (antreanBerikutnya.Pendaftaran != null)
            {
                antreanBerikutnya.Pendaftaran.StatusPendaftaran = "Dipanggil";
            }

            await _konteks.SaveChangesAsync();

            var namaPasien = antreanBerikutnya.Pendaftaran?.Pasien?.NamaPasien ?? "Pasien";
            var namaPoli = antreanBerikutnya.Poli?.NamaPoli ?? "Poli";
            await CatatAudit("Panggil Antrean Berikutnya", $"Memanggil antrean {antreanBerikutnya.NomorAntrean} - {namaPasien} ke {namaPoli}");

            TempData["PesanSukses"] = $"Memanggil antrean berikutnya: {antreanBerikutnya.NomorAntrean} - {namaPasien} ({namaPoli}).";
            TempData["NomorAntreanDipanggil"] = $"{antreanBerikutnya.NomorAntrean}|{namaPasien}|{namaPoli}";
            return RedirectToAction(nameof(Index), new { tanggal = tanggalFilter.ToString("yyyy-MM-dd"), poliId });
        }

        // POST: Antrean/UbahStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UbahStatus(long id, string statusBaru, DateTime? tanggal, int? poliId)
        {
            if (string.IsNullOrWhiteSpace(statusBaru) || !StatusValid.Contains(statusBaru))
            {
                TempData["PesanGalat"] = "Status antrean tidak valid.";
                return RedirectToAction(nameof(Index), new { tanggal = tanggal?.ToString("yyyy-MM-dd"), poliId });
            }

            var antrean = await _konteks.Antrean
                .Include(a => a.Pendaftaran)
                    .ThenInclude(p => p!.Pasien)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (antrean == null)
            {
                TempData["PesanGalat"] = "Data antrean tidak ditemukan.";
                return RedirectToAction(nameof(Index), new { tanggal = tanggal?.ToString("yyyy-MM-dd"), poliId });
            }

            antrean.StatusAntrean = statusBaru;
            if (statusBaru == "Dipanggil" && !antrean.WaktuPanggil.HasValue)
            {
                antrean.WaktuPanggil = DateTime.Now;
            }
            else if (statusBaru == "DalamPemeriksaan" && !antrean.WaktuPanggil.HasValue)
            {
                antrean.WaktuPanggil = DateTime.Now;
            }
            else if (statusBaru == "Selesai" || statusBaru == "Batal" || statusBaru == "TidakHadir")
            {
                antrean.WaktuSelesai = DateTime.Now;
            }
            else if (statusBaru == "Menunggu")
            {
                antrean.WaktuSelesai = null;
            }

            if (antrean.Pendaftaran != null)
            {
                antrean.Pendaftaran.StatusPendaftaran = statusBaru;
            }

            await _konteks.SaveChangesAsync();

            var labelStatus = UbahLabelStatus(statusBaru);
            await CatatAudit("Ubah Status Antrean", $"Antrean {antrean.NomorAntrean} ({antrean.Pendaftaran?.Pasien?.NamaPasien}) diubah ke status {labelStatus}");

            TempData["PesanSukses"] = $"Status antrean {antrean.NomorAntrean} berhasil diperbarui menjadi '{labelStatus}'.";
            return RedirectToAction(nameof(Index), new { tanggal = antrean.TanggalAntrean.ToString("yyyy-MM-dd"), poliId });
        }

        private static string UbahLabelStatus(string status)
        {
            return status switch
            {
                "Menunggu" => "Menunggu",
                "Dipanggil" => "Dipanggil",
                "DalamPemeriksaan" => "Dalam Pemeriksaan",
                "Selesai" => "Selesai",
                "Batal" => "Batal",
                "TidakHadir" => "Tidak Hadir",
                _ => status
            };
        }

        private async Task CatatAudit(string aktivitas, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = User.Identity?.Name ?? "Sistem",
                    Aktivitas = aktivitas,
                    Modul = "Antrean Poli",
                    Keterangan = keterangan,
                    WaktuAktivitas = DateTime.Now,
                    AlamatIp = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                _konteks.LogAudit.Add(audit);
                await _konteks.SaveChangesAsync();
            }
            catch { }
        }
    }
}
