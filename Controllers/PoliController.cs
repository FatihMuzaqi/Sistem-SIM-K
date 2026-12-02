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
    /// Pengontrol manajemen master poliklinik / unit pelayanan
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik")]
    public class PoliController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public PoliController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Poli
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.Poli
                .Include(p => p.DaftarDokter)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(p => p.NamaPoli.Contains(kataKunci) || p.KodePoli.Contains(kataKunci));
            }

            kueri = kueri.OrderBy(p => p.KodePoli);
            var modelPaginasi = await HalamanPaginasi<Poli>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: Poli/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var poli = await _konteks.Poli
                .Include(p => p.DaftarDokter)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (poli == null)
            {
                TempData["PesanGalat"] = "Data poli tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(poli);
        }

        // GET: Poli/Tambah
        public IActionResult Tambah()
        {
            return View(new Poli { ApakahAktif = true });
        }

        // POST: Poli/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(Poli model)
        {
            model.KodePoli = model.KodePoli?.Trim().ToUpper() ?? string.Empty;
            model.NamaPoli = model.NamaPoli?.Trim() ?? string.Empty;

            if (await _konteks.Poli.AnyAsync(p => p.KodePoli == model.KodePoli))
            {
                ModelState.AddModelError(nameof(model.KodePoli), "Kode Poli ini sudah terdaftar.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _konteks.Poli.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Poli", $"Poliklinik baru '{model.NamaPoli}' ({model.KodePoli}) ditambahkan");
            TempData["PesanSukses"] = $"Poliklinik '{model.NamaPoli}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Poli/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var poli = await _konteks.Poli.FindAsync(id);
            if (poli == null)
            {
                TempData["PesanGalat"] = "Data poli tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(poli);
        }

        // POST: Poli/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, Poli model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            model.KodePoli = model.KodePoli?.Trim().ToUpper() ?? string.Empty;
            model.NamaPoli = model.NamaPoli?.Trim() ?? string.Empty;

            if (await _konteks.Poli.AnyAsync(p => p.Id != id && p.KodePoli == model.KodePoli))
            {
                ModelState.AddModelError(nameof(model.KodePoli), "Kode Poli ini sudah digunakan oleh unit lain.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var poli = await _konteks.Poli.FindAsync(id);
            if (poli == null)
            {
                TempData["PesanGalat"] = "Data poli tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            poli.KodePoli = model.KodePoli;
            poli.NamaPoli = model.NamaPoli;
            poli.Deskripsi = model.Deskripsi?.Trim();
            poli.ApakahAktif = model.ApakahAktif;

            _konteks.Poli.Update(poli);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Poli", $"Data poliklinik '{poli.NamaPoli}' diperbarui");
            TempData["PesanSukses"] = $"Poliklinik '{poli.NamaPoli}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Poli/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var poli = await _konteks.Poli
                .Include(p => p.DaftarDokter)
                .Include(p => p.DaftarPendaftaran)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (poli == null)
            {
                TempData["PesanGalat"] = "Data poli tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            // Jika ada dokter atau pendaftaran, nonaktifkan saja untuk integritas relasi data
            if (poli.DaftarDokter.Any() || poli.DaftarPendaftaran.Any())
            {
                poli.ApakahAktif = false;
                _konteks.Poli.Update(poli);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Nonaktifkan Poli", $"Poliklinik '{poli.NamaPoli}' dinonaktifkan karena memiliki data terkait");
                TempData["PesanPeringatan"] = $"Poliklinik '{poli.NamaPoli}' memiliki riwayat dokter/kunjungan, sehingga statusnya dinonaktifkan (tidak dihapus permanen).";
            }
            else
            {
                _konteks.Poli.Remove(poli);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Hapus Poli", $"Poliklinik '{poli.NamaPoli}' dihapus permanen");
                TempData["PesanSukses"] = $"Poliklinik '{poli.NamaPoli}' berhasil dihapus.";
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
                    Modul = "Master Poli",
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
