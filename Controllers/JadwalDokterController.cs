using System;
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
    /// Pengontrol manajemen jadwal praktik dokter klinik
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik")]
    public class JadwalDokterController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public JadwalDokterController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: JadwalDokter
        public async Task<IActionResult> Index(string? cari, int? dokterId, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.JadwalDokter
                .Include(j => j.Dokter)
                    .ThenInclude(d => d!.Poli)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(j =>
                    j.Hari.Contains(kataKunci) ||
                    (j.Dokter != null && j.Dokter.NamaDokter.Contains(kataKunci)));
            }

            if (dokterId.HasValue && dokterId.Value > 0)
            {
                kueri = kueri.Where(j => j.DokterId == dokterId.Value);
            }

            kueri = kueri.OrderBy(j => j.DokterId).ThenBy(j => j.Hari);

            ViewBag.DaftarDokter = new SelectList(await _konteks.Dokter.Where(d => d.ApakahAktif).ToListAsync(), "Id", "NamaDokter", dokterId);
            ViewBag.DokterIdDipilih = dokterId;

            var modelPaginasi = await HalamanPaginasi<JadwalDokter>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: JadwalDokter/Tambah
        public async Task<IActionResult> Tambah(int? dokterId)
        {
            ViewBag.DaftarDokter = new SelectList(await _konteks.Dokter.Where(d => d.ApakahAktif).ToListAsync(), "Id", "NamaDokter", dokterId);
            ViewBag.DaftarHari = DapatkanDaftarHari();
            return View(new JadwalDokter
            {
                DokterId = dokterId ?? 0,
                Hari = "Senin",
                JamMulai = new TimeSpan(8, 0, 0),
                JamSelesai = new TimeSpan(12, 0, 0),
                KuotaPasien = 30,
                ApakahAktif = true
            });
        }

        // POST: JadwalDokter/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(JadwalDokter model)
        {
            if (model.JamSelesai <= model.JamMulai)
            {
                ModelState.AddModelError(nameof(model.JamSelesai), "Jam selesai harus lebih akhir dari jam mulai praktik.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DaftarDokter = new SelectList(await _konteks.Dokter.Where(d => d.ApakahAktif).ToListAsync(), "Id", "NamaDokter", model.DokterId);
                ViewBag.DaftarHari = DapatkanDaftarHari();
                return View(model);
            }

            _konteks.JadwalDokter.Add(model);
            await _konteks.SaveChangesAsync();

            var dokter = await _konteks.Dokter.FindAsync(model.DokterId);
            await CatatAudit("Tambah Jadwal", $"Jadwal praktik hari {model.Hari} untuk {dokter?.NamaDokter} ditambahkan");

            TempData["PesanSukses"] = $"Jadwal praktik dokter hari {model.Hari} berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: JadwalDokter/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var jadwal = await _konteks.JadwalDokter.FindAsync(id);
            if (jadwal == null)
            {
                TempData["PesanGalat"] = "Data jadwal tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DaftarDokter = new SelectList(await _konteks.Dokter.Where(d => d.ApakahAktif).ToListAsync(), "Id", "NamaDokter", jadwal.DokterId);
            ViewBag.DaftarHari = DapatkanDaftarHari();
            return View(jadwal);
        }

        // POST: JadwalDokter/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, JadwalDokter model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (model.JamSelesai <= model.JamMulai)
            {
                ModelState.AddModelError(nameof(model.JamSelesai), "Jam selesai harus lebih akhir dari jam mulai praktik.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DaftarDokter = new SelectList(await _konteks.Dokter.Where(d => d.ApakahAktif).ToListAsync(), "Id", "NamaDokter", model.DokterId);
                ViewBag.DaftarHari = DapatkanDaftarHari();
                return View(model);
            }

            var jadwal = await _konteks.JadwalDokter.FindAsync(id);
            if (jadwal == null)
            {
                TempData["PesanGalat"] = "Data jadwal tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            jadwal.DokterId = model.DokterId;
            jadwal.Hari = model.Hari;
            jadwal.JamMulai = model.JamMulai;
            jadwal.JamSelesai = model.JamSelesai;
            jadwal.KuotaPasien = model.KuotaPasien;
            jadwal.ApakahAktif = model.ApakahAktif;

            _konteks.JadwalDokter.Update(jadwal);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Jadwal", $"Jadwal praktik id {jadwal.Id} diperbarui");
            TempData["PesanSukses"] = "Jadwal praktik dokter berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: JadwalDokter/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var jadwal = await _konteks.JadwalDokter.FindAsync(id);
            if (jadwal == null)
            {
                TempData["PesanGalat"] = "Data jadwal tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            _konteks.JadwalDokter.Remove(jadwal);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Hapus Jadwal", $"Jadwal praktik id {id} dihapus");
            TempData["PesanSukses"] = "Jadwal praktik dokter berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }

        private SelectList DapatkanDaftarHari()
        {
            var hari = new[] { "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu", "Minggu" };
            return new SelectList(hari);
        }

        private async Task CatatAudit(string aktivitas, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = User.Identity?.Name ?? "Sistem",
                    Aktivitas = aktivitas,
                    Modul = "Jadwal Dokter",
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
