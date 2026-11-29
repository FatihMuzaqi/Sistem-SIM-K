using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Pencatatan riwayat audit aktivitas pengguna dalam sistem
    /// </summary>
    [Table("log_audit")]
    public class LogAudit
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [MaxLength(450)]
        [Column("pengguna_id")]
        public string? PenggunaId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nama_pengguna")]
        public string NamaPengguna { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("aktivitas")]
        public string Aktivitas { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("modul")]
        public string Modul { get; set; } = string.Empty;

        [Column("waktu_aktivitas")]
        public DateTime WaktuAktivitas { get; set; } = DateTime.Now;

        [MaxLength(50)]
        [Column("alamat_ip")]
        public string? AlamatIp { get; set; }

        [Column("keterangan", TypeName = "text")]
        public string? Keterangan { get; set; }
    }
}
