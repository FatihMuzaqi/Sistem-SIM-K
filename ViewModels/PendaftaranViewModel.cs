using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimKlinik.Models;

namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Model tampilan untuk formulir pendaftaran kunjungan pasien baru dan pasien lama
    /// </summary>
    public class PendaftaranViewModel
    {
        // Mode pendaftaran: "Lama" atau "Baru"
        [Required(ErrorMessage = "Jenis pendaftaran wajib dipilih.")]
        [Display(Name = "Jenis Pendaftaran")]
        public string ModePasien { get; set; } = "Lama";

        // Data Pasien Lama (dipilih dari pencarian)
        [Display(Name = "Pilih Pasien")]
        public long? PasienId { get; set; }

        // Data Pasien Baru (diisi jika ModePasien == "Baru")
        [StringLength(16, MinimumLength = 16, ErrorMessage = "NIK harus terdiri dari tepat 16 digit angka.")]
        [RegularExpression("^[0-9]{16}$", ErrorMessage = "NIK hanya boleh berisi 16 digit angka.")]
        [Display(Name = "NIK Pasien (16 Digit)")]
        public string? NIKBaru { get; set; }

        [StringLength(150, ErrorMessage = "Nama pasien maksimal 150 karakter.")]
        [Display(Name = "Nama Lengkap Pasien")]
        public string? NamaPasienBaru { get; set; }

        [Display(Name = "Jenis Kelamin")]
        public string JenisKelaminBaru { get; set; } = "Laki-laki";

        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Lahir")]
        public DateTime? TanggalLahirBaru { get; set; } = DateTime.Today.AddYears(-25);

        [MaxLength(100)]
        [Display(Name = "Tempat Lahir")]
        public string? TempatLahirBaru { get; set; }

        [MaxLength(20)]
        [Display(Name = "Nomor Telepon / WhatsApp")]
        public string? NomorTeleponBaru { get; set; }

        [Display(Name = "Alamat Domisili")]
        public string? AlamatBaru { get; set; }

        [Display(Name = "Golongan Darah")]
        public string? GolonganDarahBaru { get; set; }

        // Data Kunjungan / Pendaftaran
        [Display(Name = "Nomor Kunjungan (Pratinjau)")]
        public string? NomorKunjunganPratinjau { get; set; }

        [Required(ErrorMessage = "Tanggal kunjungan wajib diisi.")]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Kunjungan")]
        public DateTime TanggalKunjungan { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Poliklinik tujuan wajib dipilih.")]
        [Range(1, int.MaxValue, ErrorMessage = "Poliklinik tujuan wajib dipilih.")]
        [Display(Name = "Poliklinik Tujuan")]
        public int PoliId { get; set; }

        [Required(ErrorMessage = "Dokter pemeriksa wajib dipilih.")]
        [Range(1, int.MaxValue, ErrorMessage = "Dokter pemeriksa wajib dipilih.")]
        [Display(Name = "Dokter Pemeriksa")]
        public int DokterId { get; set; }

        [Display(Name = "Jadwal Praktik Dokter")]
        public int? JadwalDokterId { get; set; }

        [Required(ErrorMessage = "Jenis penjamin pasien wajib dipilih.")]
        [Display(Name = "Jenis Pasien / Penjamin")]
        public string JenisPasien { get; set; } = "Umum"; // Umum / BPJS

        [MaxLength(50, ErrorMessage = "Nomor kartu BPJS maksimal 50 karakter.")]
        [Display(Name = "Nomor Kartu BPJS")]
        public string? NomorKartuBPJS { get; set; }

        [Display(Name = "Keluhan Awal / Keperluan Kunjungan")]
        public string? KeluhanUtama { get; set; }
    }

    /// <summary>
    /// Model tampilan daftar pendaftaran kunjungan dengan filter lengkap
    /// </summary>
    public class DaftarPendaftaranViewModel
    {
        public HalamanPaginasi<Pendaftaran> HalamanPendaftaran { get; set; } = default!;
        public DateTime? TanggalFilter { get; set; }
        public int? PoliIdFilter { get; set; }
        public string? StatusFilter { get; set; }
        public string? JenisPasienFilter { get; set; }
        public string? KataKunci { get; set; }

        public int TotalHariIni { get; set; }
        public int TotalUmumHariIni { get; set; }
        public int TotalBpjsHariIni { get; set; }
        public int TotalBatalHariIni { get; set; }
    }
}
