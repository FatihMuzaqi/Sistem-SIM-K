using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SimKlinik.Data;
using SimKlinik.Models;

var pembangun = WebApplication.CreateBuilder(args);

// Konfigurasi koneksi database MySQL menggunakan Pomelo EF Core
var stringKoneksi = pembangun.Configuration.GetConnectionString("KoneksiDefault")
    ?? throw new InvalidOperationException("String koneksi 'KoneksiDefault' tidak ditemukan.");

var versiServerMySql = ServerVersion.AutoDetect(stringKoneksi);

pembangun.Services.AddDbContext<KlinikDbContext>(opsi =>
    opsi.UseMySql(stringKoneksi, versiServerMySql));

// Konfigurasi ASP.NET Core Identity dengan model Pengguna dan PeranPengguna
pembangun.Services.AddIdentity<Pengguna, PeranPengguna>(opsi =>
{
    opsi.Password.RequireDigit = true;
    opsi.Password.RequireLowercase = false;
    opsi.Password.RequireNonAlphanumeric = false;
    opsi.Password.RequireUppercase = false;
    opsi.Password.RequiredLength = 6;
    opsi.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<KlinikDbContext>()
.AddDefaultTokenProviders();

// Konfigurasi Cookie Autentikasi
pembangun.Services.ConfigureApplicationCookie(opsi =>
{
    opsi.LoginPath = "/Akun/Masuk";
    opsi.LogoutPath = "/Akun/Keluar";
    opsi.AccessDeniedPath = "/Akun/AksesDitolak";
    opsi.ExpireTimeSpan = TimeSpan.FromHours(8);
    opsi.SlidingExpiration = true;
    opsi.Cookie.HttpOnly = true;
    opsi.Cookie.Name = ".SimKlinik.Sesi";
});

// Registrasi Controller dan Razor Views
pembangun.Services.AddControllersWithViews();

var aplikasi = pembangun.Build();

// Jalankan migrasi database otomatis dan pembenihan data awal (data seeder)
using (var lingkup = aplikasi.Services.CreateScope())
{
    var penyediaLayanan = lingkup.ServiceProvider;
    try
    {
        var konteks = penyediaLayanan.GetRequiredService<KlinikDbContext>();
        await konteks.Database.MigrateAsync();
        await InisialisasiDatabase.BenihkanDataAwal(penyediaLayanan);
    }
    catch (Exception pengecualian)
    {
        var pencatat = penyediaLayanan.GetRequiredService<Microsoft.Extensions.Logging.ILogger<Program>>();
        pencatat.LogError(pengecualian, "Terjadi kesalahan saat migrasi database atau pembenihan data awal.");
    }
}

// Konfigurasi alur kerja HTTP (Pipeline)
if (!aplikasi.Environment.IsDevelopment())
{
    aplikasi.UseExceptionHandler("/Beranda/Galat");
    aplikasi.UseHsts();
}

aplikasi.UseHttpsRedirection();
aplikasi.UseStaticFiles();

aplikasi.UseRouting();

aplikasi.UseAuthentication();
aplikasi.UseAuthorization();

aplikasi.MapControllerRoute(
    name: "default",
    pattern: "{controller=Beranda}/{action=Index}/{id?}");

aplikasi.Run();
