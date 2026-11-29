using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SimKlinik.Data;
using SimKlinik.Models;
using SimKlinik.ViewModels;

namespace SimKlinik.Controllers
{
    /// <summary>
    /// Pengontrol autentikasi pengguna (Masuk, Keluar, dan Akses Ditolak)
    /// </summary>
    public class AkunController : Controller
    {
        private readonly SignInManager<Pengguna> _pengelolaMasuk;
        private readonly UserManager<Pengguna> _pengelolaPengguna;
        private readonly KlinikDbContext _konteks;

        public AkunController(
            SignInManager<Pengguna> pengelolaMasuk,
            UserManager<Pengguna> pengelolaPengguna,
            KlinikDbContext konteks)
        {
            _pengelolaMasuk = pengelolaMasuk;
            _pengelolaPengguna = pengelolaPengguna;
            _konteks = konteks;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Masuk(string? tautanBalik = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Beranda");
            }

            var model = new MasukViewModel
            {
                TautanBalik = tautanBalik
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Masuk(MasukViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Cari pengguna berdasarkan UserName atau Email
            var pengguna = await _pengelolaPengguna.FindByNameAsync(model.NamaPengguna)
                           ?? await _pengelolaPengguna.FindByEmailAsync(model.NamaPengguna);

            if (pengguna == null)
            {
                ModelState.AddModelError(string.Empty, "Nama pengguna atau kata sandi tidak valid.");
                await CatatAudit(model.NamaPengguna, "Gagal Masuk", "Autentikasi", "Pengguna tidak ditemukan");
                return View(model);
            }

            if (!pengguna.ApakahAktif)
            {
                ModelState.AddModelError(string.Empty, "Akun Anda telah dinonaktifkan. Silakan hubungi administrator klinik.");
                await CatatAudit(pengguna.UserName ?? model.NamaPengguna, "Percobaan Masuk Akun Nonaktif", "Autentikasi", "Akun status nonaktif");
                return View(model);
            }

            var hasil = await _pengelolaMasuk.PasswordSignInAsync(
                pengguna.UserName!,
                model.KataSandi,
                model.IngatSaya,
                lockoutOnFailure: false);

            if (hasil.Succeeded)
            {
                pengguna.WaktuTerakhirMasuk = DateTime.Now;
                await _pengelolaPengguna.UpdateAsync(pengguna);

                await CatatAudit(pengguna.UserName!, "Berhasil Masuk", "Autentikasi", $"Masuk sebagai {pengguna.Peran}");

                if (!string.IsNullOrEmpty(model.TautanBalik) && Url.IsLocalUrl(model.TautanBalik))
                {
                    return Redirect(model.TautanBalik);
                }

                return RedirectToAction("Index", "Beranda");
            }

            ModelState.AddModelError(string.Empty, "Nama pengguna atau kata sandi tidak cocok.");
            await CatatAudit(pengguna.UserName!, "Gagal Masuk", "Autentikasi", "Kata sandi salah");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Keluar()
        {
            var namaPengguna = User.Identity?.Name ?? "Anonim";
            await _pengelolaMasuk.SignOutAsync();
            await CatatAudit(namaPengguna, "Berhasil Keluar", "Autentikasi", "Sesi login diakhiri");
            return RedirectToAction("Masuk", "Akun");
        }

        [HttpGet]
        public IActionResult AksesDitolak()
        {
            return View();
        }

        private async Task CatatAudit(string namaPengguna, string aktivitas, string modul, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = namaPengguna,
                    Aktivitas = aktivitas,
                    Modul = modul,
                    Keterangan = keterangan,
                    WaktuAktivitas = DateTime.Now,
                    AlamatIp = HttpContext.Connection.RemoteIpAddress?.ToString()
                };

                _konteks.LogAudit.Add(audit);
                await _konteks.SaveChangesAsync();
            }
            catch
            {
                // Pengabaian kegagalan logging agar tidak memutus alur utama autentikasi
            }
        }
    }
}
