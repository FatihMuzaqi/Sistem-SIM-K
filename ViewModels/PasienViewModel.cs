using System;
using System.ComponentModel.DataAnnotations;

namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Model tampilan untuk formulir input dan edit data Pasien
    /// </summary>
    public class PasienViewModel
    {
        public long Id { get; set; }

        [Display(Name = "Nomor Rekam Medis")]
        public string? NomorRekamMedis { get; set; }

        [Required(ErrorMessage = "Nomor Induk Kependudukan (NIK) wajib diisi.")]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "NIK harus terdiri dari tepat 16 digit angka.")]
        [RegularExpression("^[0-9]{16}$", ErrorMessage = "NIK hanya boleh berisi angka (16 digit).")]
        [Display(Name = "NIK (16 Digit)")]
        public string NIK { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama lengkap pasien wajib diisi.")]
        [StringLength(150, ErrorMessage = "Nama pasien maksimal 150 karakter.")]
        [Display(Name = "Nama Lengkap Pasien")]
        public string NamaPasien { get; set; } = string.Empty;

        [Required(ErrorMessage = "Jenis kelamin wajib dipilih.")]
        [Display(Name = "Jenis Kelamin")]
        public string JenisKelamin { get; set; } = "Laki-laki";

        [Required(ErrorMessage = "Tanggal lahir wajib diisi.")]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Lahir")]
        public DateTime TanggalLahir { get; set; } = DateTime.Today.AddYears(-25);

        [MaxLength(100, ErrorMessage = "Tempat lahir maksimal 100 karakter.")]
        [Display(Name = "Tempat Lahir")]
        public string? TempatLahir { get; set; }

        [Display(Name = "Alamat Domisili")]
        public string? Alamat { get; set; }

        [MaxLength(20, ErrorMessage = "Nomor telepon maksimal 20 digit.")]
        [RegularExpression(@"^[0-9+\s-]*$", ErrorMessage = "Format nomor telepon tidak valid.")]
        [Display(Name = "Nomor Telepon / WhatsApp")]
        public string? NomorTelepon { get; set; }

        [Display(Name = "Golongan Darah")]
        public string? GolonganDarah { get; set; }

        [MaxLength(100, ErrorMessage = "Nama kontak darurat maksimal 100 karakter.")]
        [Display(Name = "Nama Kontak Darurat")]
        public string? NamaKontakDarurat { get; set; }

        [MaxLength(20, ErrorMessage = "Nomor kontak darurat maksimal 20 digit.")]
        [Display(Name = "Nomor Telepon Darurat")]
        public string? NomorKontakDarurat { get; set; }

        [MaxLength(50, ErrorMessage = "Hubungan kontak darurat maksimal 50 karakter.")]
        [Display(Name = "Hubungan dengan Pasien")]
        public string? HubunganKontakDarurat { get; set; }

        [Required(ErrorMessage = "Jenis penjamin wajib dipilih.")]
        [Display(Name = "Jenis Penjamin")]
        public string JenisPenjaminDefault { get; set; } = "Umum";

        [MaxLength(50, ErrorMessage = "Nomor kartu BPJS maksimal 50 karakter.")]
        [Display(Name = "Nomor Kartu BPJS")]
        public string? NomorKartuBPJS { get; set; }

        [Display(Name = "Status Aktif")]
        public bool ApakahAktif { get; set; } = true;
    }
}
