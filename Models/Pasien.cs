using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data pasien klinik
    /// </summary>
    [Table("pasien")]
    public class Pasien
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("nomor_rekam_medis")]
        public string NomorRekamMedis { get; set; } = string.Empty; // Format: RM-TAHUN-NOMOR

        [Required]
        [MaxLength(20)]
        [Column("nik")]
        public string NIK { get; set; } = string.Empty; // Nomor Induk Kependudukan

        [Required]
        [MaxLength(150)]
        [Column("nama_pasien")]
        public string NamaPasien { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        [Column("jenis_kelamin")]
        public string JenisKelamin { get; set; } = "Laki-laki"; // Laki-laki / Perempuan

        [Required]
        [Column("tanggal_lahir")]
        public DateTime TanggalLahir { get; set; }

        [MaxLength(100)]
        [Column("tempat_lahir")]
        public string? TempatLahir { get; set; }

        [Column("alamat", TypeName = "text")]
        public string? Alamat { get; set; }

        [MaxLength(20)]
        [Column("nomor_telepon")]
        public string? NomorTelepon { get; set; }

        [MaxLength(5)]
        [Column("golongan_darah")]
        public string? GolonganDarah { get; set; } // A, B, AB, O

        [MaxLength(100)]
        [Column("nama_kontak_darurat")]
        public string? NamaKontakDarurat { get; set; }

        [MaxLength(20)]
        [Column("nomor_kontak_darurat")]
        public string? NomorKontakDarurat { get; set; }

        [MaxLength(50)]
        [Column("hubungan_kontak_darurat")]
        public string? HubunganKontakDarurat { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("jenis_penjamin_default")]
        public string JenisPenjaminDefault { get; set; } = "Umum"; // Umum / BPJS

        [MaxLength(50)]
        [Column("nomor_kartu_bpjs")]
        public string? NomorKartuBPJS { get; set; }

        [Column("waktu_daftar")]
        public DateTime WaktuDaftar { get; set; } = DateTime.Now;

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        [Column("apakah_dihapus")]
        public bool ApakahDihapus { get; set; } = false; // Soft delete

        // Relasi navigasi
        public virtual ICollection<Pendaftaran> DaftarPendaftaran { get; set; } = new List<Pendaftaran>();
        public virtual ICollection<Tagihan> DaftarTagihan { get; set; } = new List<Tagihan>();
    }
}
