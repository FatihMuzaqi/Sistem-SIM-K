using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Catatan tindakan medis yang diberikan kepada pasien pada sesi pemeriksaan
    /// </summary>
    [Table("tindakan_pasien")]
    public class TindakanPasien
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("rekam_medis_id")]
        public long RekamMedisId { get; set; }

        [Required]
        [Column("tindakan_id")]
        public int TindakanId { get; set; }

        [Required]
        [Column("tarif", TypeName = "decimal(18,2)")]
        public decimal Tarif { get; set; }

        [Column("jumlah")]
        public int Jumlah { get; set; } = 1;

        [Required]
        [Column("total_tarif", TypeName = "decimal(18,2)")]
        public decimal TotalTarif { get; set; }

        [MaxLength(250)]
        [Column("catatan")]
        public string? Catatan { get; set; }

        // Relasi navigasi
        [ForeignKey("RekamMedisId")]
        public virtual RekamMedis? RekamMedis { get; set; }

        [ForeignKey("TindakanId")]
        public virtual Tindakan? Tindakan { get; set; }
    }
}
