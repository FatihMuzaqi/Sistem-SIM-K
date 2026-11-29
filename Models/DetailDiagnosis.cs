using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Detail diagnosis pada rekam medis pasien (Primer / Sekunder)
    /// </summary>
    [Table("detail_diagnosis")]
    public class DetailDiagnosis
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("rekam_medis_id")]
        public long RekamMedisId { get; set; }

        [Required]
        [Column("diagnosis_id")]
        public int DiagnosisId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("jenis_diagnosis")]
        public string JenisDiagnosis { get; set; } = "Primer"; // Primer / Sekunder

        [MaxLength(250)]
        [Column("catatan")]
        public string? Catatan { get; set; }

        // Relasi navigasi
        [ForeignKey("RekamMedisId")]
        public virtual RekamMedis? RekamMedis { get; set; }

        [ForeignKey("DiagnosisId")]
        public virtual Diagnosis? Diagnosis { get; set; }
    }
}
