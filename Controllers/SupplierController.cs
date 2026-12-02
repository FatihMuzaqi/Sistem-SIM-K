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
    /// Pengontrol master data supplier / distributor obat klinik
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik,Apoteker")]
    public class SupplierController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public SupplierController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Supplier
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.Supplier.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(s =>
                    s.NamaSupplier.Contains(kataKunci) ||
                    (s.NamaKontak != null && s.NamaKontak.Contains(kataKunci)) ||
                    (s.NomorTelepon != null && s.NomorTelepon.Contains(kataKunci)) ||
                    (s.Email != null && s.Email.Contains(kataKunci)));
            }

            kueri = kueri.OrderBy(s => s.NamaSupplier);
            var modelPaginasi = await HalamanPaginasi<Supplier>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: Supplier/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var supplier = await _konteks.Supplier
                .Include(s => s.DaftarPembelian)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null)
            {
                TempData["PesanGalat"] = "Data supplier tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(supplier);
        }

        // GET: Supplier/Tambah
        public IActionResult Tambah()
        {
            return View(new Supplier { ApakahAktif = true });
        }

        // POST: Supplier/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(Supplier model)
        {
            model.NamaSupplier = model.NamaSupplier?.Trim() ?? string.Empty;

            if (await _konteks.Supplier.AnyAsync(s => s.NamaSupplier == model.NamaSupplier))
            {
                ModelState.AddModelError(nameof(model.NamaSupplier), "Nama supplier ini sudah terdaftar.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _konteks.Supplier.Add(model);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Supplier", $"Supplier '{model.NamaSupplier}' ditambahkan");
            TempData["PesanSukses"] = $"Supplier '{model.NamaSupplier}' berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Supplier/Ubah/5
        public async Task<IActionResult> Ubah(int id)
        {
            var supplier = await _konteks.Supplier.FindAsync(id);
            if (supplier == null)
            {
                TempData["PesanGalat"] = "Data supplier tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(supplier);
        }

        // POST: Supplier/Ubah/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(int id, Supplier model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            model.NamaSupplier = model.NamaSupplier?.Trim() ?? string.Empty;

            if (await _konteks.Supplier.AnyAsync(s => s.Id != id && s.NamaSupplier == model.NamaSupplier))
            {
                ModelState.AddModelError(nameof(model.NamaSupplier), "Nama supplier sudah digunakan oleh supplier lain.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var supplier = await _konteks.Supplier.FindAsync(id);
            if (supplier == null)
            {
                TempData["PesanGalat"] = "Data supplier tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            supplier.NamaSupplier = model.NamaSupplier;
            supplier.NamaKontak = model.NamaKontak?.Trim();
            supplier.Alamat = model.Alamat?.Trim();
            supplier.NomorTelepon = model.NomorTelepon?.Trim();
            supplier.Email = model.Email?.Trim();
            supplier.ApakahAktif = model.ApakahAktif;

            _konteks.Supplier.Update(supplier);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Supplier", $"Data supplier '{supplier.NamaSupplier}' diperbarui");
            TempData["PesanSukses"] = $"Supplier '{supplier.NamaSupplier}' berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Supplier/Hapus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(int id)
        {
            var supplier = await _konteks.Supplier
                .Include(s => s.DaftarPembelian)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null)
            {
                TempData["PesanGalat"] = "Data supplier tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (supplier.DaftarPembelian.Any())
            {
                supplier.ApakahAktif = false;
                _konteks.Supplier.Update(supplier);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Nonaktifkan Supplier", $"Supplier '{supplier.NamaSupplier}' dinonaktifkan karena memiliki riwayat pembelian");
                TempData["PesanPeringatan"] = $"Supplier '{supplier.NamaSupplier}' memiliki riwayat faktur pembelian, statusnya diubah menjadi nonaktif.";
            }
            else
            {
                _konteks.Supplier.Remove(supplier);
                await _konteks.SaveChangesAsync();
                await CatatAudit("Hapus Supplier", $"Supplier '{supplier.NamaSupplier}' dihapus");
                TempData["PesanSukses"] = $"Supplier '{supplier.NamaSupplier}' berhasil dihapus.";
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
                    Modul = "Master Supplier",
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
