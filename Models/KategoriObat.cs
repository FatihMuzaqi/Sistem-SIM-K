using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master kategori obat (misal: Antibiotik, Analgesik, Vitamin, dll.)
    /// </summary>
    [Table("kategori_obat")]
    public class KategoriObat
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nama_kategori")]
        public string NamaKategori { get; set; } = string.Empty;

        [MaxLength(250)]
        [Column("keterangan")]
        public string? Keterangan { get; set; }

        public virtual ICollection<Obat> DaftarObat { get; set; } = new List<Obat>();
    }
}
