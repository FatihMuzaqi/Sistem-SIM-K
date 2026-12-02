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
    /// Pengontrol master data tarif layanan klinik (administrasi, konsultasi, penunjang)
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik")]
    public class TarifLayananController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public TarifLayananController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: TarifLayanan
        public async Task<IActionResult> Index(string? cari, string? jenis, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.TarifLayanan.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(t => t.NamaLayanan.Contains(kataKunci) || (t.Keterangan != null && t.Keterangan.Contains(kataKunci)));
            }

            if (!string.IsNullOrWhiteSpace(jenis))
            {
                kueri = kueri.Where(t => t.JenisLayanan == jenis);
            }

            kueri = kueri.OrderBy(t => t.JenisLayanan).ThenBy(t => t.NamaLayanan);

            ViewBag.DaftarJenis = DapatkanDaftarJenisLayanan();
            ViewBag.JenisDipilih = jenis;

            var modelPaginasi = await HalamanPaginasi<TarifLayanan>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: TarifLayanan/Tambah
        public IActionResult Tambah()
        {
            ViewBag.DaftarJenis = DapatkanDaftarJenisLayanan();
            return View(new TarifLayanan { ApakahAktif = true, Tarif = 0, JenisLayanan = "Konsultasi" });
        }

        // POST: TarifLayanan/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(TarifLayanan model)
        {
            if (model.Tarif < 0)
            {
                ModelState.AddModelError(nameof(model.Tarif), "Tarif tidak boleh bernilai negatif.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DaftarJenis = DapatkanDaftarJenisLayanan();
                return View(model);
            }

            model.NamaLayanan = model.NamaLayanan.Trim();
            _konteks.TarifLayanan.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Tarif Layanan", $"Layanan '{model.NamaLayanan}' (Rp {model.Tarif:N0}) ditambahkan");
            TempData["PesanSukses"] = $"Tarif layanan '{model.NamaLayanan}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: TarifLayanan/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var tarif = await _konteks.TarifLayanan.FindAsync(id);
            if (tarif == null)
            {
                TempData["PesanGalat"] = "Data tarif layanan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DaftarJenis = DapatkanDaftarJenisLayanan();
            return View(tarif);
        }

        // POST: TarifLayanan/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, TarifLayanan model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (model.Tarif < 0)
            {
                ModelState.AddModelError(nameof(model.Tarif), "Tarif tidak boleh bernilai negatif.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DaftarJenis = DapatkanDaftarJenisLayanan();
                return View(model);
            }

            var tarif = await _konteks.TarifLayanan.FindAsync(id);
            if (tarif == null)
            {
                TempData["PesanGalat"] = "Data tarif layanan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            tarif.NamaLayanan = model.NamaLayanan.Trim();
            tarif.JenisLayanan = model.JenisLayanan;
            tarif.Tarif = model.Tarif;
            tarif.Keterangan = model.Keterangan?.Trim();
            tarif.ApakahAktif = model.ApakahAktif;

            _konteks.TarifLayanan.Update(tarif);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Tarif Layanan", $"Layanan '{tarif.NamaLayanan}' diperbarui");
            TempData["PesanSukses"] = $"Tarif layanan '{tarif.NamaLayanan}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: TarifLayanan/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var tarif = await _konteks.TarifLayanan.FindAsync(id);
            if (tarif == null)
            {
                TempData["PesanGalat"] = "Data tarif layanan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            _konteks.TarifLayanan.Remove(tarif);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Hapus Tarif Layanan", $"Tarif layanan '{tarif.NamaLayanan}' dihapus");
            TempData["PesanSukses"] = $"Tarif layanan '{tarif.NamaLayanan}' berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }

        private SelectList DapatkanDaftarJenisLayanan()
        {
            var jenis = new[] { "Administrasi", "Konsultasi", "Penunjang", "Lainnya" };
            return new SelectList(jenis);
        }

        private async Task CatatAudit(string aktivitas, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = User.Identity?.Name ?? "Sistem",
                    Aktivitas = aktivitas,
                    Modul = "Tarif Layanan",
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
