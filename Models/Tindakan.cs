using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data tindakan medis
    /// </summary>
    [Table("tindakan")]
    public class Tindakan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("kode_tindakan")]
        public string KodeTindakan { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [Column("nama_tindakan")]
        public string NamaTindakan { get; set; } = string.Empty;

        [Required]
        [Column("tarif", TypeName = "decimal(18,2)")]
        public decimal Tarif { get; set; }

        [Column("deskripsi", TypeName = "text")]
        public string? Deskripsi { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        public virtual ICollection<TindakanPasien> DaftarTindakanPasien { get; set; } = new List<TindakanPasien>();
    }
}
