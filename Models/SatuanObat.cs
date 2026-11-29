using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master satuan sediaan obat (misal: Tablet, Sirup, Kapsul, Ampul, Botol)
    /// </summary>
    [Table("satuan_obat")]
    public class SatuanObat
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nama_satuan")]
        public string NamaSatuan { get; set; } = string.Empty;

        [MaxLength(250)]
        [Column("keterangan")]
        public string? Keterangan { get; set; }

        public virtual ICollection<Obat> DaftarObat { get; set; } = new List<Obat>();
    }
}
