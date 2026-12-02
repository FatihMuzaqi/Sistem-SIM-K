using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SimKlinik.Data;
using SimKlinik.Models;
using SimKlinik.ViewModels;

namespace SimKlinik.Controllers
{
    /// <summary>
    /// Pengontrol proses pendaftaran kunjungan pasien baru dan pasien lama beserta penerbitan antrean poli
    /// </summary>
    [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran,Perawat,Dokter")]
    public class PendaftaranController : Controller
    {
        private readonly KlinikDbContext _konteks;
        private readonly UserManager<Pengguna> _pengelolaPengguna;

        public PendaftaranController(KlinikDbContext konteks, UserManager<Pengguna> pengelolaPengguna)
        {
            _konteks = konteks;
            _pengelolaPengguna = pengelolaPengguna;
        }

        // GET: Pendaftaran
        public async Task<IActionResult> Index(
            string? cari,
            DateTime? tanggal,
            int? poliId,
            string? status,
            string? jenisPasien,
            int halaman = 1,
            int ukuran = 10)
        {
            var tanggalFilter = tanggal ?? DateTime.Today;

            var kueri = _konteks.Pendaftaran
                .Include(p => p.Pasien)
                .Include(p => p.Poli)
                .Include(p => p.Dokter)
                .Include(p => p.JadwalDokter)
                .Include(p => p.Antrean)
                .AsNoTracking();

            kueri = kueri.Where(p => p.TanggalKunjungan.Date == tanggalFilter.Date);

            if (!string.IsNullOrWhiteSpace(cari))
            {
                var kataKunci = cari.Trim();
                kueri = kueri.Where(p =>
                    p.NomorKunjungan.Contains(kataKunci) ||
                    (p.Pasien != null && (
                        p.Pasien.NamaPasien.Contains(kataKunci) ||
                        p.Pasien.NomorRekamMedis.Contains(kataKunci) ||
                        p.Pasien.NIK.Contains(kataKunci))) ||
                    (p.Antrean != null && p.Antrean.NomorAntrean.Contains(kataKunci)));
            }

            if (poliId.HasValue && poliId.Value > 0)
            {
                kueri = kueri.Where(p => p.PoliId == poliId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                kueri = kueri.Where(p => p.StatusPendaftaran == status);
            }

            if (!string.IsNullOrWhiteSpace(jenisPasien))
            {
                kueri = kueri.Where(p => p.JenisPasien == jenisPasien);
            }

            kueri = kueri.OrderByDescending(p => p.WaktuDibuat);

            var halamanPaginasi = await HalamanPaginasi<Pendaftaran>.BuatAsync(kueri, halaman, ukuran, cari);

            // Statistik ringkas tanggal terpilih
            var kueriRingkas = _konteks.Pendaftaran.Where(p => p.TanggalKunjungan.Date == tanggalFilter.Date);
            var model = new DaftarPendaftaranViewModel
            {
                HalamanPendaftaran = halamanPaginasi,
                TanggalFilter = tanggalFilter,
                PoliIdFilter = poliId,
                StatusFilter = status,
                JenisPasienFilter = jenisPasien,
                KataKunci = cari,
                TotalHariIni = await kueriRingkas.CountAsync(),
                TotalUmumHariIni = await kueriRingkas.CountAsync(p => p.JenisPasien == "Umum" && p.StatusPendaftaran != "Batal" && p.StatusPendaftaran != "TidakHadir"),
                TotalBpjsHariIni = await kueriRingkas.CountAsync(p => p.JenisPasien == "BPJS" && p.StatusPendaftaran != "Batal" && p.StatusPendaftaran != "TidakHadir"),
                TotalBatalHariIni = await kueriRingkas.CountAsync(p => p.StatusPendaftaran == "Batal" || p.StatusPendaftaran == "TidakHadir")
            };

            ViewBag.DaftarPoli = new SelectList(await _konteks.Poli.Where(p => p.ApakahAktif).OrderBy(p => p.NamaPoli).ToListAsync(), "Id", "NamaPoli", poliId);
            return View(model);
        }

        // GET: Pendaftaran/Detail/5
        public async Task<IActionResult> Detail(long id)
        {
            var pendaftaran = await _konteks.Pendaftaran
                .Include(p => p.Pasien)
                .Include(p => p.Poli)
                .Include(p => p.Dokter)
                .Include(p => p.JadwalDokter)
                .Include(p => p.Antrean)
                .Include(p => p.DibuatOlehPengguna)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pendaftaran == null)
            {
                TempData["PesanGalat"] = "Data pendaftaran kunjungan tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            return View(pendaftaran);
        }

        // GET: Pendaftaran/Daftar
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        public async Task<IActionResult> Daftar(long? pasienId, string? mode)
        {
            var tanggalHariIni = DateTime.Today;
            var model = new PendaftaranViewModel
            {
                ModePasien = mode == "Baru" ? "Baru" : "Lama",
                PasienId = pasienId,
                TanggalKunjungan = tanggalHariIni,
                NomorKunjunganPratinjau = await BuatNomorKunjunganOtomatis(tanggalHariIni)
            };

            if (pasienId.HasValue)
            {
                var pasienTerpilih = await _konteks.Pasien.FirstOrDefaultAsync(p => p.Id == pasienId.Value && !p.ApakahDihapus);
                if (pasienTerpilih != null)
                {
                    model.ModePasien = "Lama";
                    model.JenisPasien = pasienTerpilih.JenisPenjaminDefault;
                    model.NomorKartuBPJS = pasienTerpilih.NomorKartuBPJS;
                    ViewBag.PasienTerpilih = pasienTerpilih;
                }
            }

            await MuatDataPilihanForm(model);
            return View(model);
        }

        // POST: Pendaftaran/Daftar
        [HttpPost]
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Daftar(PendaftaranViewModel model)
        {
            // Validasi spesifik mode pasien
            if (model.ModePasien == "Baru")
            {
                if (string.IsNullOrWhiteSpace(model.NIKBaru))
                {
                    ModelState.AddModelError(nameof(model.NIKBaru), "NIK pasien baru wajib diisi.");
                }
                else if (await _konteks.Pasien.AnyAsync(p => p.NIK == model.NIKBaru.Trim() && !p.ApakahDihapus))
                {
                    ModelState.AddModelError(nameof(model.NIKBaru), "NIK ini sudah terdaftar sebagai pasien lama. Silakan gunakan tab Pasien Lama.");
                }

                if (string.IsNullOrWhiteSpace(model.NamaPasienBaru))
                {
                    ModelState.AddModelError(nameof(model.NamaPasienBaru), "Nama lengkap pasien baru wajib diisi.");
                }

                if (!model.TanggalLahirBaru.HasValue)
                {
                    ModelState.AddModelError(nameof(model.TanggalLahirBaru), "Tanggal lahir pasien baru wajib diisi.");
                }
            }
            else
            {
                if (!model.PasienId.HasValue || model.PasienId.Value <= 0)
                {
                    ModelState.AddModelError(nameof(model.PasienId), "Silakan cari dan pilih pasien lama terlebih dahulu.");
                }
                else
                {
                    var pasienAda = await _konteks.Pasien.AnyAsync(p => p.Id == model.PasienId.Value && !p.ApakahDihapus && p.ApakahAktif);
                    if (!pasienAda)
                    {
                        ModelState.AddModelError(nameof(model.PasienId), "Data pasien tidak ditemukan atau berstatus nonaktif.");
                    }
                }
            }

            // Validasi penjamin BPJS
            if (model.JenisPasien == "BPJS" && string.IsNullOrWhiteSpace(model.NomorKartuBPJS))
            {
                ModelState.AddModelError(nameof(model.NomorKartuBPJS), "Nomor kartu BPJS wajib diisi untuk pasien penjamin BPJS.");
            }

            // Validasi Poli & Dokter
            var poli = await _konteks.Poli.FirstOrDefaultAsync(p => p.Id == model.PoliId && p.ApakahAktif);
            if (poli == null)
            {
                ModelState.AddModelError(nameof(model.PoliId), "Poliklinik yang dipilih tidak ditemukan atau sedang nonaktif.");
            }

            var dokter = await _konteks.Dokter.FirstOrDefaultAsync(d => d.Id == model.DokterId && d.ApakahAktif);
            if (dokter == null)
            {
                ModelState.AddModelError(nameof(model.DokterId), "Dokter yang dipilih tidak ditemukan atau sedang nonaktif.");
            }
            else if (poli != null && dokter.PoliId.HasValue && dokter.PoliId.Value != poli.Id)
            {
                ModelState.AddModelError(nameof(model.DokterId), "Dokter yang dipilih tidak bertugas di poliklinik tersebut.");
            }

            // Validasi & Keterhubungan Jadwal Dokter
            JadwalDokter? jadwalTerpilih = null;
            if (model.JadwalDokterId.HasValue && model.JadwalDokterId.Value > 0)
            {
                jadwalTerpilih = await _konteks.JadwalDokter
                    .FirstOrDefaultAsync(j => j.Id == model.JadwalDokterId.Value && j.DokterId == model.DokterId && j.ApakahAktif);

                if (jadwalTerpilih == null)
                {
                    ModelState.AddModelError(nameof(model.JadwalDokterId), "Jadwal praktik dokter tidak valid atau sudah nonaktif.");
                }
            }
            else if (dokter != null)
            {
                var namaHari = DapatkanNamaHariIndonesia(model.TanggalKunjungan.DayOfWeek);
                jadwalTerpilih = await _konteks.JadwalDokter
                    .Where(j => j.DokterId == dokter.Id && j.Hari == namaHari && j.ApakahAktif)
                    .OrderBy(j => j.JamMulai)
                    .FirstOrDefaultAsync();
            }

            if (jadwalTerpilih != null)
            {
                var jumlahTerdaftarJadwal = await _konteks.Pendaftaran
                    .CountAsync(p => p.TanggalKunjungan.Date == model.TanggalKunjungan.Date
                                     && p.DokterId == model.DokterId
                                     && (p.JadwalDokterId == jadwalTerpilih.Id || p.JadwalDokterId == null)
                                     && p.StatusPendaftaran != "Batal"
                                     && p.StatusPendaftaran != "TidakHadir");

                if (jumlahTerdaftarJadwal >= jadwalTerpilih.KuotaPasien)
                {
                    ModelState.AddModelError(nameof(model.JadwalDokterId),
                        $"Kuota jadwal dokter hari {jadwalTerpilih.Hari} ({jadwalTerpilih.JamMulai:hh\\:mm} - {jadwalTerpilih.JamSelesai:hh\\:mm}) sudah penuh ({jadwalTerpilih.KuotaPasien} pasien).");
                }
            }

            if (!ModelState.IsValid)
            {
                if (model.PasienId.HasValue)
                {
                    ViewBag.PasienTerpilih = await _konteks.Pasien.FindAsync(model.PasienId.Value);
                }
                await MuatDataPilihanForm(model);
                return View(model);
            }

            var penggunaSaatIni = await _pengelolaPengguna.GetUserAsync(User);

            // Jalankan transaksi atomik untuk menjaga konsistensi Pasien, Pendaftaran, dan Antrean
            using var transaksi = await _konteks.Database.BeginTransactionAsync();
            try
            {
                long pasienIdFinal;
                string namaPasienLog;
                string nomorRmLog;

                if (model.ModePasien == "Baru")
                {
                    var nomorRm = await BuatNomorRekamMedisOtomatis();
                    var pasienBaru = new Pasien
                    {
                        NomorRekamMedis = nomorRm,
                        NIK = model.NIKBaru!.Trim(),
                        NamaPasien = model.NamaPasienBaru!.Trim(),
                        JenisKelamin = model.JenisKelaminBaru,
                        TanggalLahir = model.TanggalLahirBaru!.Value,
                        TempatLahir = model.TempatLahirBaru?.Trim(),
                        NomorTelepon = model.NomorTeleponBaru?.Trim(),
                        Alamat = model.AlamatBaru?.Trim(),
                        GolonganDarah = model.GolonganDarahBaru,
                        JenisPenjaminDefault = model.JenisPasien,
                        NomorKartuBPJS = model.JenisPasien == "BPJS" ? model.NomorKartuBPJS?.Trim() : null,
                        WaktuDaftar = DateTime.Now,
                        ApakahAktif = true,
                        ApakahDihapus = false
                    };

                    _konteks.Pasien.Add(pasienBaru);
                    await _konteks.SaveChangesAsync();

                    pasienIdFinal = pasienBaru.Id;
                    namaPasienLog = pasienBaru.NamaPasien;
                    nomorRmLog = pasienBaru.NomorRekamMedis;
                }
                else
                {
                    var pasienLama = await _konteks.Pasien.FirstAsync(p => p.Id == model.PasienId!.Value);
                    if (model.JenisPasien == "BPJS" && !string.IsNullOrWhiteSpace(model.NomorKartuBPJS) && string.IsNullOrWhiteSpace(pasienLama.NomorKartuBPJS))
                    {
                        pasienLama.NomorKartuBPJS = model.NomorKartuBPJS.Trim();
                        _konteks.Pasien.Update(pasienLama);
                    }

                    pasienIdFinal = pasienLama.Id;
                    namaPasienLog = pasienLama.NamaPasien;
                    nomorRmLog = pasienLama.NomorRekamMedis;
                }

                // 1. Buat Nomor Kunjungan Otomatis
                var tanggalKunjungan = model.TanggalKunjungan.Date;
                var nomorKunjungan = await BuatNomorKunjunganOtomatis(tanggalKunjungan);

                // 2. Simpan Pendaftaran
                var pendaftaran = new Pendaftaran
                {
                    NomorKunjungan = nomorKunjungan,
                    PasienId = pasienIdFinal,
                    PoliId = model.PoliId,
                    DokterId = model.DokterId,
                    JadwalDokterId = jadwalTerpilih?.Id,
                    TanggalKunjungan = tanggalKunjungan,
                    JenisPasien = model.JenisPasien,
                    NomorKartuBPJS = model.JenisPasien == "BPJS" ? model.NomorKartuBPJS?.Trim() : null,
                    KeluhanUtama = model.KeluhanUtama?.Trim(),
                    StatusPendaftaran = "Menunggu",
                    WaktuDibuat = DateTime.Now,
                    DibuatOlehPenggunaId = penggunaSaatIni?.Id
                };

                _konteks.Pendaftaran.Add(pendaftaran);
                await _konteks.SaveChangesAsync();

                // 3. Buat Nomor Antrean Unik berdasarkan Tanggal & Poli
                var (nomorAntrean, urutanBerikutnya) = await BuatNomorAntreanOtomatis(tanggalKunjungan, poli!);

                var antrean = new Antrean
                {
                    PendaftaranId = pendaftaran.Id,
                    PoliId = poli!.Id,
                    TanggalAntrean = tanggalKunjungan,
                    NomorAntrean = nomorAntrean,
                    Urutan = urutanBerikutnya,
                    StatusAntrean = "Menunggu"
                };

                _konteks.Antrean.Add(antrean);
                await _konteks.SaveChangesAsync();

                await transaksi.CommitAsync();

                await CatatAudit("Pendaftaran Kunjungan",
                    $"Pendaftaran {nomorKunjungan} | Antrean {nomorAntrean} | Pasien {namaPasienLog} ({nomorRmLog}) | {poli.NamaPoli} - {dokter!.NamaDokter} ({model.JenisPasien})");

                TempData["PesanSukses"] = $"Pendaftaran berhasil! Nomor Kunjungan: {nomorKunjungan} dan Nomor Antrean: {nomorAntrean} ({poli.NamaPoli}).";
                return RedirectToAction(nameof(Detail), new { id = pendaftaran.Id });
            }
            catch (Exception ex)
            {
                await transaksi.RollbackAsync();
                ModelState.AddModelError(string.Empty, $"Terjadi kesalahan saat menyimpan pendaftaran: {ex.Message}");
                if (model.PasienId.HasValue)
                {
                    ViewBag.PasienTerpilih = await _konteks.Pasien.FindAsync(model.PasienId.Value);
                }
                await MuatDataPilihanForm(model);
                return View(model);
            }
        }

        // POST: Pendaftaran/Batalkan/5
        [HttpPost]
        [Authorize(Roles = "Super Admin,Admin Klinik,Pendaftaran")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Batalkan(long id, string? alasan)
        {
            var pendaftaran = await _konteks.Pendaftaran
                .Include(p => p.Antrean)
                .Include(p => p.Pasien)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pendaftaran == null)
            {
                TempData["PesanGalat"] = "Data pendaftaran tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (pendaftaran.StatusPendaftaran == "Selesai")
            {
                TempData["PesanPeringatan"] = "Kunjungan yang sudah selesai diperiksa tidak dapat dibatalkan.";
                return RedirectToAction(nameof(Detail), new { id });
            }

            pendaftaran.StatusPendaftaran = "Batal";
            if (pendaftaran.Antrean != null)
            {
                pendaftaran.Antrean.StatusAntrean = "Batal";
                pendaftaran.Antrean.WaktuSelesai = DateTime.Now;
            }

            await _konteks.SaveChangesAsync();

            var keteranganAlasan = string.IsNullOrWhiteSpace(alasan) ? "Dibatalkan dari loket pendaftaran" : alasan.Trim();
            await CatatAudit("Batal Pendaftaran", $"Kunjungan {pendaftaran.NomorKunjungan} ({pendaftaran.Pasien?.NamaPasien}) dibatalkan: {keteranganAlasan}");

            TempData["PesanSukses"] = $"Pendaftaran {pendaftaran.NomorKunjungan} berhasil dibatalkan.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        // AJAX GET: Pendaftaran/CariPasien?kataKunci=...
        [HttpGet]
        public async Task<IActionResult> CariPasien(string? kataKunci)
        {
            var kueri = _konteks.Pasien
                .AsNoTracking()
                .Where(p => !p.ApakahDihapus && p.ApakahAktif);

            if (!string.IsNullOrWhiteSpace(kataKunci))
            {
                var kunci = kataKunci.Trim();
                kueri = kueri.Where(p =>
                    p.NamaPasien.Contains(kunci) ||
                    p.NomorRekamMedis.Contains(kunci) ||
                    p.NIK.Contains(kunci) ||
                    (p.NomorKartuBPJS != null && p.NomorKartuBPJS.Contains(kunci)));
            }

            var hasil = await kueri
                .OrderByDescending(p => p.WaktuDaftar)
                .Take(15)
                .Select(p => new
                {
                    id = p.Id,
                    nomorRekamMedis = p.NomorRekamMedis,
                    nik = p.NIK,
                    namaPasien = p.NamaPasien,
                    jenisKelamin = p.JenisKelamin,
                    tanggalLahir = p.TanggalLahir.ToString("dd/MM/yyyy"),
                    nomorTelepon = p.NomorTelepon ?? "-",
                    jenisPenjaminDefault = p.JenisPenjaminDefault,
                    nomorKartuBPJS = p.NomorKartuBPJS ?? ""
                })
                .ToListAsync();

            return Json(hasil);
        }

        // AJAX GET: Pendaftaran/DapatkanDokterDanJadwal?poliId=1&tanggalKunjungan=2026-12-02
        [HttpGet]
        public async Task<IActionResult> DapatkanDokterDanJadwal(int poliId, DateTime? tanggalKunjungan)
        {
            var tanggal = (tanggalKunjungan ?? DateTime.Today).Date;
            var hariKunjungan = DapatkanNamaHariIndonesia(tanggal.DayOfWeek);

            var daftarDokter = await _konteks.Dokter
                .Include(d => d.DaftarJadwal.Where(j => j.ApakahAktif))
                .Where(d => d.ApakahAktif && d.PoliId == poliId)
                .OrderBy(d => d.NamaDokter)
                .ToListAsync();

            var pendaftaranTanggalIni = await _konteks.Pendaftaran
                .Where(p => p.TanggalKunjungan.Date == tanggal
                            && p.PoliId == poliId
                            && p.StatusPendaftaran != "Batal"
                            && p.StatusPendaftaran != "TidakHadir")
                .GroupBy(p => new { p.DokterId, p.JadwalDokterId })
                .Select(g => new { g.Key.DokterId, g.Key.JadwalDokterId, Jumlah = g.Count() })
                .ToListAsync();

            var hasil = daftarDokter.Select(d => new
            {
                id = d.Id,
                namaDokter = d.NamaDokter,
                spesialisasi = d.Spesialisasi ?? "Dokter Umum",
                hariKunjungan,
                daftarJadwal = d.DaftarJadwal
                    .OrderByDescending(j => j.Hari == hariKunjungan)
                    .ThenBy(j => j.JamMulai)
                    .Select(j =>
                    {
                        var terpakai = pendaftaranTanggalIni
                            .Where(x => x.DokterId == d.Id && (x.JadwalDokterId == j.Id || x.JadwalDokterId == null))
                            .Sum(x => x.Jumlah);
                        return new
                        {
                            id = j.Id,
                            hari = j.Hari,
                            sesuaiHariKunjungan = j.Hari == hariKunjungan,
                            jamMulai = j.JamMulai.ToString(@"hh\:mm"),
                            jamSelesai = j.JamSelesai.ToString(@"hh\:mm"),
                            kuotaPasien = j.KuotaPasien,
                            terpakai,
                            sisaKuota = Math.Max(0, j.KuotaPasien - terpakai)
                        };
                    })
            });

            return Json(hasil);
        }

        private async Task MuatDataPilihanForm(PendaftaranViewModel model)
        {
            var daftarPoli = await _konteks.Poli
                .Where(p => p.ApakahAktif)
                .OrderBy(p => p.NamaPoli)
                .ToListAsync();

            ViewBag.DaftarPoli = new SelectList(daftarPoli, "Id", "NamaPoli", model.PoliId);

            if (model.PoliId > 0)
            {
                var daftarDokter = await _konteks.Dokter
                    .Where(d => d.ApakahAktif && d.PoliId == model.PoliId)
                    .OrderBy(d => d.NamaDokter)
                    .ToListAsync();
                ViewBag.DaftarDokter = new SelectList(daftarDokter, "Id", "NamaDokter", model.DokterId);
            }
            else
            {
                ViewBag.DaftarDokter = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            ViewBag.DaftarPasienTerbaru = await _konteks.Pasien
                .AsNoTracking()
                .Where(p => !p.ApakahDihapus && p.ApakahAktif)
                .OrderByDescending(p => p.WaktuDaftar)
                .Take(10)
                .ToListAsync();
        }

        private async Task<string> BuatNomorRekamMedisOtomatis()
        {
            var tahunSaatIni = DateTime.Today.Year;
            var awalanTahun = $"RM-{tahunSaatIni}-";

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

        private async Task<string> BuatNomorKunjunganOtomatis(DateTime tanggalKunjungan)
        {
            var awalan = $"KNJ-{tanggalKunjungan:yyyyMMdd}-";
            var terakhir = await _konteks.Pendaftaran
                .Where(p => p.NomorKunjungan.StartsWith(awalan))
                .OrderByDescending(p => p.NomorKunjungan)
                .Select(p => p.NomorKunjungan)
                .FirstOrDefaultAsync();

            int urutanBerikutnya = 1;
            if (!string.IsNullOrEmpty(terakhir))
            {
                var bagianUrutan = terakhir.Substring(awalan.Length);
                if (int.TryParse(bagianUrutan, out int urutanLama))
                {
                    urutanBerikutnya = urutanLama + 1;
                }
            }

            return $"{awalan}{urutanBerikutnya:D4}";
        }

        private async Task<(string NomorAntrean, int Urutan)> BuatNomorAntreanOtomatis(DateTime tanggalAntrean, Poli poli)
        {
            var urutanMaks = await _konteks.Antrean
                .Where(a => a.TanggalAntrean.Date == tanggalAntrean.Date && a.PoliId == poli.Id)
                .MaxAsync(a => (int?)a.Urutan) ?? 0;

            var urutanBerikutnya = urutanMaks + 1;
            var nomorAntrean = $"{poli.KodePoli.ToUpper()}-{urutanBerikutnya:D3}";

            // Pastikan benar-benar unik apabila terjadi penomoran sebelumnya
            while (await _konteks.Antrean.AnyAsync(a =>
                       a.TanggalAntrean.Date == tanggalAntrean.Date &&
                       a.PoliId == poli.Id &&
                       a.NomorAntrean == nomorAntrean))
            {
                urutanBerikutnya++;
                nomorAntrean = $"{poli.KodePoli.ToUpper()}-{urutanBerikutnya:D3}";
            }

            return (nomorAntrean, urutanBerikutnya);
        }

        private static string DapatkanNamaHariIndonesia(DayOfWeek hari)
        {
            return hari switch
            {
                DayOfWeek.Monday => "Senin",
                DayOfWeek.Tuesday => "Selasa",
                DayOfWeek.Wednesday => "Rabu",
                DayOfWeek.Thursday => "Kamis",
                DayOfWeek.Friday => "Jumat",
                DayOfWeek.Saturday => "Sabtu",
                DayOfWeek.Sunday => "Minggu",
                _ => "Senin"
            };
        }

        private async Task CatatAudit(string aktivitas, string keterangan)
        {
            try
            {
                var audit = new LogAudit
                {
                    NamaPengguna = User.Identity?.Name ?? "Sistem",
                    Aktivitas = aktivitas,
                    Modul = "Pendaftaran",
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
