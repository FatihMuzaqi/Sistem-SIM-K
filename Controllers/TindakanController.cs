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
    /// Pengontrol master data tindakan medis klinik
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik")]
    public class TindakanController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public TindakanController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Tindakan
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.Tindakan.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(t => t.NamaTindakan.Contains(kataKunci) || t.KodeTindakan.Contains(kataKunci));
            }

            kueri = kueri.OrderBy(t => t.KodeTindakan);
            var modelPaginasi = await HalamanPaginasi<Tindakan>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: Tindakan/Tambah
        public IActionResult Tambah()
        {
            return View(new Tindakan { ApakahAktif = true, Tarif = 0 });
        }

        // POST: Tindakan/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(Tindakan model)
        {
            model.KodeTindakan = model.KodeTindakan?.Trim().ToUpper() ?? string.Empty;
            model.NamaTindakan = model.NamaTindakan?.Trim() ?? string.Empty;

            if (await _konteks.Tindakan.AnyAsync(t => t.KodeTindakan == model.KodeTindakan))
            {
                ModelState.AddModelError(nameof(model.KodeTindakan), "Kode tindakan ini sudah terdaftar.");
            }

            if (model.Tarif < 0)
            {
                ModelState.AddModelError(nameof(model.Tarif), "Tarif tindakan tidak boleh bernilai negatif.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _konteks.Tindakan.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Tindakan", $"Tindakan '{model.NamaTindakan}' ({model.KodeTindakan}) ditambahkan");
            TempData["PesanSukses"] = $"Tindakan '{model.NamaTindakan}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Tindakan/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var tindakan = await _konteks.Tindakan.FindAsync(id);
            if (tindakan == null)
            {
                TempData["PesanGalat"] = "Data tindakan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(tindakan);
        }

        // POST: Tindakan/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, Tindakan model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            model.KodeTindakan = model.KodeTindakan?.Trim().ToUpper() ?? string.Empty;
            model.NamaTindakan = model.NamaTindakan?.Trim() ?? string.Empty;

            if (await _konteks.Tindakan.AnyAsync(t => t.Id != id && t.KodeTindakan == model.KodeTindakan))
            {
                ModelState.AddModelError(nameof(model.KodeTindakan), "Kode tindakan sudah digunakan oleh tindakan lain.");
            }

            if (model.Tarif < 0)
            {
                ModelState.AddModelError(nameof(model.Tarif), "Tarif tidak boleh bernilai negatif.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var tindakan = await _konteks.Tindakan.FindAsync(id);
            if (tindakan == null)
            {
                TempData["PesanGalat"] = "Data tindakan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            tindakan.KodeTindakan = model.KodeTindakan;
            tindakan.NamaTindakan = model.NamaTindakan;
            tindakan.Tarif = model.Tarif;
            tindakan.Deskripsi = model.Deskripsi?.Trim();
            tindakan.ApakahAktif = model.ApakahAktif;

            _konteks.Tindakan.Update(tindakan);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Tindakan", $"Tindakan '{tindakan.NamaTindakan}' diperbarui");
            TempData["PesanSukses"] = $"Tindakan '{tindakan.NamaTindakan}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Tindakan/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var tindakan = await _konteks.Tindakan
                .Include(t => t.DaftarTindakanPasien)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tindakan == null)
            {
                TempData["PesanGalat"] = "Data tindakan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (tindakan.DaftarTindakanPasien.Any())
            {
                tindakan.ApakahAktif = false;
                _konteks.Tindakan.Update(tindakan);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Nonaktifkan Tindakan", $"Tindakan '{tindakan.NamaTindakan}' dinonaktifkan karena memiliki riwayat pelayanan");
                TempData["PesanPeringatan"] = $"Tindakan '{tindakan.NamaTindakan}' memiliki riwayat pelayanan pada rekam medis, statusnya diubah menjadi nonaktif.";
            }
            else
            {
                _konteks.Tindakan.Remove(tindakan);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Hapus Tindakan", $"Tindakan '{tindakan.NamaTindakan}' dihapus");
                TempData["PesanSukses"] = $"Tindakan '{tindakan.NamaTindakan}' berhasil dihapus.";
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
                    Modul = "Master Tindakan",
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
