using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data tarif layanan klinik (administrasi, konsultasi umum/spesialis, penunjang)
    /// </summary>
    [Table("tarif_layanan")]
    public class TarifLayanan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nama_layanan")]
        public string NamaLayanan { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [Column("jenis_layanan")]
        public string JenisLayanan { get; set; } = "Konsultasi"; // Konsultasi, Administrasi, Penunjang, dsb.

        [Required]
        [Column("tarif", TypeName = "decimal(18,2)")]
        public decimal Tarif { get; set; }

        [MaxLength(250)]
        [Column("keterangan")]
        public string? Keterangan { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;
    }
}
