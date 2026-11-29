using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Rincian item obat dalam resep dokter
    /// </summary>
    [Table("detail_resep")]
    public class DetailResep
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("resep_id")]
        public long ResepId { get; set; }

        [Required]
        [Column("obat_id")]
        public int ObatId { get; set; }

        [Column("batch_obat_id")]
        public long? BatchObatId { get; set; }

        [Column("jumlah")]
        public int Jumlah { get; set; }

        [Required]
        [Column("harga_satuan", TypeName = "decimal(18,2)")]
        public decimal HargaSatuan { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("aturan_pakai")]
        public string AturanPakai { get; set; } = string.Empty; // Misal: 3x1 sehari setelah makan

        [MaxLength(250)]
        [Column("keterangan")]
        public string? Keterangan { get; set; }

        // Relasi navigasi
        [ForeignKey("ResepId")]
        public virtual Resep? Resep { get; set; }

        [ForeignKey("ObatId")]
        public virtual Obat? Obat { get; set; }

        [ForeignKey("BatchObatId")]
        public virtual BatchObat? BatchObat { get; set; }
    }
}
