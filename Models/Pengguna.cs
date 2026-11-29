using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SimKlinik.Models
{
    /// <summary>
    /// Entitas akun pengguna SIM Klinik yang mewarisi IdentityUser
    /// </summary>
    public class Pengguna : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        [Column("nama_lengkap")]
        public string NamaLengkap { get; set; } = string.Empty;

        [MaxLength(30)]
        [Column("nomor_induk_karyawan")]
        public string? NomorIndukKaryawan { get; set; }

        [MaxLength(50)]
        [Column("peran")]
        public string? Peran { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        [Column("waktu_dibuat")]
        public DateTime WaktuDibuat { get; set; } = DateTime.Now;

        [Column("waktu_terakhir_masuk")]
        public DateTime? WaktuTerakhirMasuk { get; set; }
    }
}
