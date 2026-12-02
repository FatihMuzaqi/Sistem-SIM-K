using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimKlinik.Data;
using SimKlinik.Models;
using SimKlinik.ViewModels;

namespace SimKlinik.Controllers
{
    /// <summary>
    /// Pengontrol manajemen data perawat klinik
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik")]
    public class PerawatController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public PerawatController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Perawat
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.Perawat.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(p =>
                    p.NamaPerawat.Contains(kataKunci) ||
                    (p.NomorSTR != null && p.NomorSTR.Contains(kataKunci)) ||
                    (p.NomorTelepon != null && p.NomorTelepon.Contains(kataKunci)));
            }

            kueri = kueri.OrderBy(p => p.NamaPerawat);
            var modelPaginasi = await HalamanPaginasi<Perawat>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: Perawat/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var perawat = await _konteks.Perawat
                .Include(p => p.DaftarPemeriksaanAwal)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (perawat == null)
            {
                TempData["PesanGalat"] = "Data perawat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(perawat);
        }

        // GET: Perawat/Tambah
        public IActionResult Tambah()
        {
            return View(new Perawat { ApakahAktif = true });
        }

        // POST: Perawat/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(Perawat model)
        {
            if (!string.IsNullOrEmpty(model.NomorSTR))
            {
                model.NomorSTR = model.NomorSTR.Trim();
                if (await _konteks.Perawat.AnyAsync(p => p.NomorSTR == model.NomorSTR))
                {
                    ModelState.AddModelError(nameof(model.NomorSTR), "Nomor STR ini sudah terdaftar untuk perawat lain.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.NamaPerawat = model.NamaPerawat.Trim();
            _konteks.Perawat.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Perawat", $"Perawat '{model.NamaPerawat}' ditambahkan");
            TempData["PesanSukses"] = $"Perawat '{model.NamaPerawat}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Perawat/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var perawat = await _konteks.Perawat.FindAsync(id);
            if (perawat == null)
            {
                TempData["PesanGalat"] = "Data perawat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(perawat);
        }

        // POST: Perawat/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, Perawat model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!string.IsNullOrEmpty(model.NomorSTR))
            {
                model.NomorSTR = model.NomorSTR.Trim();
                if (await _konteks.Perawat.AnyAsync(p => p.Id != id && p.NomorSTR == model.NomorSTR))
                {
                    ModelState.AddModelError(nameof(model.NomorSTR), "Nomor STR ini sudah digunakan oleh perawat lain.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var perawat = await _konteks.Perawat.FindAsync(id);
            if (perawat == null)
            {
                TempData["PesanGalat"] = "Data perawat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            perawat.NamaPerawat = model.NamaPerawat.Trim();
            perawat.NomorSTR = model.NomorSTR;
            perawat.NomorTelepon = model.NomorTelepon?.Trim();
            perawat.ApakahAktif = model.ApakahAktif;

            _konteks.Perawat.Update(perawat);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Perawat", $"Data perawat '{perawat.NamaPerawat}' diperbarui");
            TempData["PesanSukses"] = $"Perawat '{perawat.NamaPerawat}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Perawat/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var perawat = await _konteks.Perawat
                .Include(p => p.DaftarPemeriksaanAwal)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (perawat == null)
            {
                TempData["PesanGalat"] = "Data perawat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (perawat.DaftarPemeriksaanAwal.Any())
            {
                perawat.ApakahAktif = false;
                _konteks.Perawat.Update(perawat);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Nonaktifkan Perawat", $"Perawat '{perawat.NamaPerawat}' dinonaktifkan karena memiliki riwayat tindakan");
                TempData["PesanPeringatan"] = $"Perawat '{perawat.NamaPerawat}' memiliki data pemeriksaan terkait, statusnya diubah menjadi nonaktif.";
            }
            else
            {
                _konteks.Perawat.Remove(perawat);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Hapus Perawat", $"Perawat '{perawat.NamaPerawat}' dihapus");
                TempData["PesanSukses"] = $"Perawat '{perawat.NamaPerawat}' berhasil dihapus.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CatatAudit(string aktivitas, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = User.Identity?.Name ?? "Sistem",
                    Aktivitas = aktivitas,
                    Modul = "Master Perawat",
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
