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
    /// Pengontrol master data kategori obat dan perbekalan farmasi
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik,Apoteker")]
    public class KategoriObatController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public KategoriObatController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: KategoriObat
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.KategoriObat
                .Include(k => k.DaftarObat)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(k => k.NamaKategori.Contains(kataKunci) || (k.Keterangan != null && k.Keterangan.Contains(kataKunci)));
            }

            kueri = kueri.OrderBy(k => k.NamaKategori);
            var modelPaginasi = await HalamanPaginasi<KategoriObat>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: KategoriObat/Tambah
        public IActionResult Tambah()
        {
            return View(new KategoriObat());
        }

        // POST: KategoriObat/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(KategoriObat model)
        {
            model.NamaKategori = model.NamaKategori?.Trim() ?? string.Empty;

            if (await _konteks.KategoriObat.AnyAsync(k => k.NamaKategori == model.NamaKategori))
            {
                ModelState.AddModelError(nameof(model.NamaKategori), "Nama kategori obat ini sudah terdaftar.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _konteks.KategoriObat.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Kategori Obat", $"Kategori obat '{model.NamaKategori}' ditambahkan");
            TempData["PesanSukses"] = $"Kategori obat '{model.NamaKategori}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: KategoriObat/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var kategori = await _konteks.KategoriObat.FindAsync(id);
            if (kategori == null)
            {
                TempData["PesanGalat"] = "Data kategori obat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(kategori);
        }

        // POST: KategoriObat/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, KategoriObat model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            model.NamaKategori = model.NamaKategori?.Trim() ?? string.Empty;

            if (await _konteks.KategoriObat.AnyAsync(k => k.Id != id && k.NamaKategori == model.NamaKategori))
            {
                ModelState.AddModelError(nameof(model.NamaKategori), "Nama kategori obat sudah digunakan.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kategori = await _konteks.KategoriObat.FindAsync(id);
            if (kategori == null)
            {
                TempData["PesanGalat"] = "Data kategori obat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            kategori.NamaKategori = model.NamaKategori;
            kategori.Keterangan = model.Keterangan?.Trim();

            _konteks.KategoriObat.Update(kategori);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Kategori Obat", $"Kategori obat '{kategori.NamaKategori}' diperbarui");
            TempData["PesanSukses"] = $"Kategori obat '{kategori.NamaKategori}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: KategoriObat/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var kategori = await _konteks.KategoriObat
                .Include(k => k.DaftarObat)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (kategori == null)
            {
                TempData["PesanGalat"] = "Data kategori obat tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (kategori.DaftarObat.Any())
            {
                TempData["PesanPeringatan"] = $"Kategori '{kategori.NamaKategori}' tidak dapat dihapus karena masih digunakan oleh {kategori.DaftarObat.Count} obat.";
                return RedirectToAction(nameof(Index));
            }

            _konteks.KategoriObat.Remove(kategori);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Hapus Kategori Obat", $"Kategori obat '{kategori.NamaKategori}' dihapus");
            TempData["PesanSukses"] = $"Kategori obat '{kategori.NamaKategori}' berhasil dihapus.";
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
                    Modul = "Master Kategori Obat",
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
