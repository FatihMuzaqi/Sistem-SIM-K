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
    /// Pengontrol manajemen data pasien klinik (CRUD, Pencarian, Paginasi, Rekam Medis Otomatis)
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran,Perawat,Dokter")]
    public class PasienController : Controller
    {
        private readonly KlinikDbContext _konteks;

        public PasienController(KlinikDbContext konteks)
        {
            _konteks = konteks;
        }

        // GET: Pasien
        public async Task<IActionResult> Index(string? cari, int halaman = 1, int ukuran = 10)
        {
            var kueri = _konteks.Pasien
                .AsNoTracking()
                .Where(p => !p.ApakahDihapus);

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(p =>
                    p.NamaPasien.Contains(kataKunci) ||
                    p.NomorRekamMedis.Contains(kataKunci) ||
                    p.NIK.Contains(kataKunci) ||
                    (p.NomorTelepon != null && p.NomorTelepon.Contains(kataKunci)));
            }

            kueri = kueri.OrderByDescending(p => p.WaktuDaftar);

            var modelPaginasi = await HalamanPaginasi<Pasien>.BuatAsync(kueri, halaman, ukuran, cari);
            return View(modelPaginasi);
        }

        // GET: Pasien/Detail/5
        public async Task<IActionResult> Detail(long id)
        {
            var pasien = await _konteks.Pasien
                .Include(p => p.DaftarPendaftaran)
                    .ThenInclude(p => p.Poli)
                .Include(p => p.DaftarPendaftaran)
                    .ThenInclude(p => p.Dokter)
                .FirstOrDefaultAsync(p => p.Id == id && !p.ApakahDihapus);

            if (pasien == null)
            {
                TempData["PesanGalat"] = "Data pasien tidak ditemukan atau telah dihapus.";
                return RedirectToAction(nameof(Index));
            }

            return View(pasien);
        }

        // GET: Pasien/Tambah
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        public async Task<IActionResult> Tambah()
        {
            var nomorRmPratinjau = await BuatNomorRekamMedisOtomatis();
            var model = new PasienViewModel
            {
                NomorRekamMedis = nomorRmPratinjau,
                TanggalLahir = DateTime.Today.AddYears(-20)
            };
            return View(model);
        }

        // POST: Pasien/Tambah
        [HttpPost]
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(PasienViewModel model)
        {
            if (await _konteks.Pasien.AnyAsync(p => p.NIK == model.NIK && !p.ApakahDihapus))
            {
                ModelState.AddModelError(nameof(model.NIK), "NIK ini sudah terdaftar untuk pasien lain dalam sistem.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var nomorRm = await BuatNomorRekamMedisOtomatis();

            var pasien = new Pasien
            {
                NomorRekamMedis = nomorRm,
                NIK = model.NIK.Trim(),
                NamaPasien = model.NamaPasien.Trim(),
                JenisKelamin = model.JenisKelamin,
                TanggalLahir = model.TanggalLahir,
                TempatLahir = model.TempatLahir?.Trim(),
                Alamat = model.Alamat?.Trim(),
                NomorTelepon = model.NomorTelepon?.Trim(),
                GolonganDarah = model.GolonganDarah,
                NamaKontakDarurat = model.NamaKontakDarurat?.Trim(),
                NomorKontakDarurat = model.NomorKontakDarurat?.Trim(),
                HubunganKontakDarurat = model.HubunganKontakDarurat?.Trim(),
                JenisPenjaminDefault = model.JenisPenjaminDefault,
                NomorKartuBPJS = model.NomorKartuBPJS?.Trim(),
                ApakahAktif = model.ApakahAktif,
                WaktuDaftar = DateTime.Now
            };

            _konteks.Pasien.Add(pasien);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Tambah Pasien", $"Pasien {pasien.NamaPasien} (No. RM: {pasien.NomorRekamMedis}) berhasil didaftarkan");

            TempData["PesanSukses"] = $"Pasien baru '{pasien.NamaPasien}' berhasil didaftarkan dengan No. RM {pasien.NomorRekamMedis}.";
            return RedirectToAction(nameof(Detail), new { id = pasien.Id });
        }

        // GET: Pasien/Ubah/5
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        public async Task<IActionResult> Ubah(long id)
        {
            var pasien = await _konteks.Pasien.FirstOrDefaultAsync(p => p.Id == id && !p.ApakahDihapus);
            if (pasien == null)
            {
                TempData["PesanGalat"] = "Data pasien tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            var model = new PasienViewModel
            {
                Id = pasien.Id,
                NomorRekamMedis = pasien.NomorRekamMedis,
                NIK = pasien.NIK,
                NamaPasien = pasien.NamaPasien,
                JenisKelamin = pasien.JenisKelamin,
                TanggalLahir = pasien.TanggalLahir,
                TempatLahir = pasien.TempatLahir,
                Alamat = pasien.Alamat,
                NomorTelepon = pasien.NomorTelepon,
                GolonganDarah = pasien.GolonganDarah,
                NamaKontakDarurat = pasien.NamaKontakDarurat,
                NomorKontakDarurat = pasien.NomorKontakDarurat,
                HubunganKontakDarurat = pasien.HubunganKontakDarurat,
                JenisPenjaminDefault = pasien.JenisPenjaminDefault,
                NomorKartuBPJS = pasien.NomorKartuBPJS,
                ApakahAktif = pasien.ApakahAktif
            };

            return View(model);
        }

        // POST: Pasien/Ubah/5
        [HttpPost]
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ubah(long id, PasienViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (await _konteks.Pasien.AnyAsync(p => p.Id != id && p.NIK == model.NIK && !p.ApakahDihapus))
            {
                ModelState.AddModelError(nameof(model.NIK), "NIK ini sudah digunakan oleh pasien lain.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var pasien = await _konteks.Pasien.FirstOrDefaultAsync(p => p.Id == id && !p.ApakahDihapus);
            if (pasien == null)
            {
                TempData["PesanGalat"] = "Data pasien tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            pasien.NIK = model.NIK.Trim();
            pasien.NamaPasien = model.NamaPasien.Trim();
            pasien.JenisKelamin = model.JenisKelamin;
            pasien.TanggalLahir = model.TanggalLahir;
            pasien.TempatLahir = model.TempatLahir?.Trim();
            pasien.Alamat = model.Alamat?.Trim();
            pasien.NomorTelepon = model.NomorTelepon?.Trim();
            pasien.GolonganDarah = model.GolonganDarah;
            pasien.NamaKontakDarurat = model.NamaKontakDarurat?.Trim();
            pasien.NomorKontakDarurat = model.NomorKontakDarurat?.Trim();
            pasien.HubunganKontakDarurat = model.HubunganKontakDarurat?.Trim();
            pasien.JenisPenjaminDefault = model.JenisPenjaminDefault;
            pasien.NomorKartuBPJS = model.NomorKartuBPJS?.Trim();
            pasien.ApakahAktif = model.ApakahAktif;

            _konteks.Pasien.Update(pasien);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Ubah Pasien", $"Data pasien {pasien.NamaPasien} (No. RM: {pasien.NomorRekamMedis}) diperbarui");

            TempData["PesanSukses"] = $"Data pasien '{pasien.NamaPasien}' berhasil diperbarui.";
            return RedirectToAction(nameof(Detail), new { id = pasien.Id });
        }

        // POST: Pasien/Hapus/5
        [HttpPost]
        [Authorize(Roles = "Super Admin,Admin Klinik")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(long id)
        {
            var pasien = await _konteks.Pasien.FirstOrDefaultAsync(p => p.Id == id && !p.ApakahDihapus);
            if (pasien == null)
            {
                TempData["PesanGalat"] = "Data pasien tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            // Soft delete untuk menjaga integritas rekam medis
            pasien.ApakahDihapus = true;
            pasien.ApakahAktif = false;
            _konteks.Pasien.Update(pasien);
            await _konteks.SaveChangesAsync();

            await CatatAudit("Hapus Pasien", $"Pasien {pasien.NamaPasien} (No. RM: {pasien.NomorRekamMedis}) dinonaktifkan/soft delete");

            TempData["PesanSukses"] = $"Pasien '{pasien.NamaPasien}' (No. RM: {pasien.NomorRekamMedis}) berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> BuatNomorRekamMedisOtomatis()
        {
            var tahunSaatIni = DateTime.Today.Year;
            var awalanTahun = $"RM-{tahunSaatIni}-";

            // Cari pasien terakhir yang terdaftar pada tahun berjalan
            var pasienTerakhir = await _konteks.Pasien
                .Where(p => p.NomorRekamMedis.StartsWith(awalanTahun))
                .OrderByDescending(p => p.NomorRekamMedis)
                .Select(p => p.NomorRekamMedis)
                .FirstOrDefaultAsync();

            int urutanBerikutnya = 1;
            if (!string.IsNullOrEmpty(pasienTerakhir))
            {
                var bagianUrutan = pasienTerakhir.Substring(awalanTahun.Length);
                if (int.TryParse(bagianUrutan, out int urutanLama))
                {
                    urutanBerikutnya = urutanLama + 1;
                }
            }

            return $"{awalanTahun}{urutanBerikutnya:D4}";
        }

        private async Task CatatAudit(string aktivitas, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = User.Identity?.Name ?? "Sistem",
                    Aktivitas = aktivitas,
                    Modul = "Manajemen Pasien",
                    Keterangan = keterangan,
                    WaktuAktivitas = DateTime.Now,
                    AlamatIp = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                _konteks.LogAudit.Add(audit);
                await _konteks.SaveChangesAsync();
            }
            catch
            {
                // Pengabaian kegagalan logging
            }
        }
    }
}
