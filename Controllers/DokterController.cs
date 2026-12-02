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
    /// Pengontrol manajemen data dokter klinik
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik")]
    public class DokterController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public DokterController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Dokter
        public async Task<IActionResult> Index(string? cari, int? poliId, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.Dokter
                .Include(d => d.Poli)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(d =>
                    d.NamaDokter.Contains(kataKunci) ||
                    (d.NomorSIP != null && d.NomorSIP.Contains(kataKunci)) ||
                    (d.Spesialisasi != null && d.Spesialisasi.Contains(kataKunci)));
            }

            if (poliId.HasValue && poliId.Value > 0)
            {
                kueri = kueri.Where(d => d.PoliId == poliId.Value);
            }

            kueri = kueri.OrderBy(d => d.NamaDokter);

            ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).ToListAsync(), "Id", "NamaPoli", poliId);
            ViewBag.PoliIdDipilih = poliId;

            var modelPaginasi = await HalamanPaginasi<Dokter>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: Dokter/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var dokter = await _konteks.Dokter
                .Include(d => d.Poli)
                .Include(d => d.DaftarJadwal)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dokter == null)
            {
                TempData["PesanGalat"] = "Data dokter tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(dokter);
        }

        // GET: Dokter/Tambah
        public async Task<IActionResult> Tambah()
        {
            ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).ToListAsync(), "Id", "NamaPoli");
            return View(new Dokter { ApakahAktif = true });
        }

        // POST: Dokter/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(Dokter model)
        {
            if (!string.IsNullOrEmpty(model.NomorSIP))
            {
                model.NomorSIP = model.NomorSIP.Trim();
                if (await _konteks.Dokter.AnyAsync(d => d.NomorSIP == model.NomorSIP))
                {
                    ModelState.AddModelError(nameof(model.NomorSIP), "Nomor SIP ini sudah terdaftar untuk dokter lain.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).ToListAsync(), "Id", "NamaPoli", model.PoliId);
                return View(model);
            }

            _konteks.Dokter.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Dokter", $"Dokter '{model.NamaDokter}' ditambahkan");
            TempData["PesanSukses"] = $"Dokter '{model.NamaDokter}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Dokter/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var dokter = await _konteks.Dokter.FindAsync(id);
            if (dokter == null)
            {
                TempData["PesanGalat"] = "Data dokter tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).ToListAsync(), "Id", "NamaPoli", dokter.PoliId);
            return View(dokter);
        }

        // POST: Dokter/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, Dokter model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!string.IsNullOrEmpty(model.NomorSIP))
            {
                model.NomorSIP = model.NomorSIP.Trim();
                if (await _konteks.Dokter.AnyAsync(d => d.Id != id && d.NomorSIP == model.NomorSIP))
                {
                    ModelState.AddModelError(nameof(model.NomorSIP), "Nomor SIP ini sudah digunakan oleh dokter lain.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).ToListAsync(), "Id", "NamaPoli", model.PoliId);
                return View(model);
            }

            var dokter = await _konteks.Dokter.FindAsync(id);
            if (dokter == null)
            {
                TempData["PesanGalat"] = "Data dokter tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            dokter.NamaDokter = model.NamaDokter.Trim();
            dokter.PoliId = model.PoliId;
            dokter.NomorSIP = model.NomorSIP;
            dokter.Spesialisasi = model.Spesialisasi?.Trim();
            dokter.NomorTelepon = model.NomorTelepon?.Trim();
            dokter.Email = model.Email?.Trim();
            dokter.ApakahAktif = model.ApakahAktif;

            _konteks.Dokter.Update(dokter);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Dokter", $"Data dokter '{dokter.NamaDokter}' diperbarui");
            TempData["PesanSukses"] = $"Dokter '{dokter.NamaDokter}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Dokter/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var dokter = await _konteks.Dokter
                .Include(d => d.DaftarPendaftaran)
                .Include(d => d.DaftarRekamMedis)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dokter == null)
            {
                TempData["PesanGalat"] = "Data dokter tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (dokter.DaftarPendaftaran.Any() || dokter.DaftarRekamMedis.Any())
            {
                dokter.ApakahAktif = false;
                _konteks.Dokter.Update(dokter);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Nonaktifkan Dokter", $"Dokter '{dokter.NamaDokter}' dinonaktifkan karena memiliki riwayat medis");
                TempData["PesanPeringatan"] = $"Dokter '{dokter.NamaDokter}' memiliki riwayat pelayanan medis, sehingga statusnya dinonaktifkan (tidak dihapus permanen).";
            }
            else
            {
                _konteks.Dokter.Remove(dokter);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Hapus Dokter", $"Dokter '{dokter.NamaDokter}' dihapus");
                TempData["PesanSukses"] = $"Dokter '{dokter.NamaDokter}' berhasil dihapus.";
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
                    Modul = "Master Dokter",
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
