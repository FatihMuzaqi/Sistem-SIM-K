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
    /// Pengontrol master data satuan sediaan obat
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik,Apoteker")]
    public class SatuanObatController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public SatuanObatController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: SatuanObat
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.SatuanObat
                .Include(s => s.DaftarObat)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(s => s.NamaSatuan.Contains(kataKunci) || (s.Keterangan != null && s.Keterangan.Contains(kataKunci)));
            }

            kueri = kueri.OrderBy(s => s.NamaSatuan);
            var modelPaginasi = await HalamanPaginasi<SatuanObat>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: SatuanObat/Tambah
        public IActionResult Tambah()
        {
            return View(new SatuanObat());
        }

        // POST: SatuanObat/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(SatuanObat model)
        {
            model.NamaSatuan = model.NamaSatuan?.Trim() ?? string.Empty;

            if (await _konteks.SatuanObat.AnyAsync(s => s.NamaSatuan == model.NamaSatuan))
            {
                ModelState.AddModelError(nameof(model.NamaSatuan), "Nama satuan obat ini sudah terdaftar.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _konteks.SatuanObat.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Satuan Obat", $"Satuan obat '{model.NamaSatuan}' ditambahkan");
            TempData["PesanSukses"] = $"Satuan obat '{model.NamaSatuan}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: SatuanObat/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var satuan = await _konteks.SatuanObat.FindAsync(id);
            if (satuan == null)
            {
                TempData["PesanGalat"] = "Data satuan obat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(satuan);
        }

        // POST: SatuanObat/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, SatuanObat model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            model.NamaSatuan = model.NamaSatuan?.Trim() ?? string.Empty;

            if (await _konteks.SatuanObat.AnyAsync(s => s.Id != id && s.NamaSatuan == model.NamaSatuan))
            {
                ModelState.AddModelError(nameof(model.NamaSatuan), "Nama satuan obat sudah digunakan.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var satuan = await _konteks.SatuanObat.FindAsync(id);
            if (satuan == null)
            {
                TempData["PesanGalat"] = "Data satuan obat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            satuan.NamaSatuan = model.NamaSatuan;
            satuan.Keterangan = model.Keterangan?.Trim();

            _konteks.SatuanObat.Update(satuan);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Satuan Obat", $"Satuan obat '{satuan.NamaSatuan}' diperbarui");
            TempData["PesanSukses"] = $"Satuan obat '{satuan.NamaSatuan}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: SatuanObat/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var satuan = await _konteks.SatuanObat
                .Include(s => s.DaftarObat)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (satuan == null)
            {
                TempData["PesanGalat"] = "Data satuan obat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (satuan.DaftarObat.Any())
            {
                TempData["PesanPeringatan"] = $"Satuan '{satuan.NamaSatuan}' tidak dapat dihapus karena masih digunakan oleh {satuan.DaftarObat.Count} obat.";
                return RedirectToAction(nameof(Index));
            }

            _konteks.SatuanObat.Remove(satuan);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Hapus Satuan Obat", $"Satuan obat '{satuan.NamaSatuan}' dihapus");
            TempData["PesanSukses"] = $"Satuan obat '{satuan.NamaSatuan}' berhasil dihapus.";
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
                    Modul = "Master Satuan Obat",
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
