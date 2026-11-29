using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data diagnosis ICD-10
    /// </summary>
    [Table("diagnosis")]
    public class Diagnosis
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("kode_icd10")]
        public string KodeICD10 { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        [Column("nama_diagnosis")]
        public string NamaDiagnosis { get; set; } = string.Empty;

        [Column("deskripsi", TypeName = "text")]
        public string? Deskripsi { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        public virtual ICollection<DetailDiagnosis> DaftarDetailDiagnosis { get; set; } = new List<DetailDiagnosis>();
    }
}
