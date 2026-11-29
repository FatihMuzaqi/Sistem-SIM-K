using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Rincian item komponen biaya pada lembar tagihan pasien
    /// </summary>
    [Table("detail_tagihan")]
    public class DetailTagihan
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("tagihan_id")]
        public long TagihanId { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("jenis_item")]
        public string JenisItem { get; set; } = "Konsultasi"; // Konsultasi, Tindakan, Obat, Penunjang, Administrasi

        [Required]
        [MaxLength(200)]
        [Column("nama_item")]
        public string NamaItem { get; set; } = string.Empty;

        [Column("jumlah")]
        public int Jumlah { get; set; } = 1;

        [Required]
        [Column("harga_satuan", TypeName = "decimal(18,2)")]
        public decimal HargaSatuan { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [MaxLength(250)]
        [Column("keterangan")]
        public string? Keterangan { get; set; }

        // Relasi navigasi
        [ForeignKey("TagihanId")]
        public virtual Tagihan? Tagihan { get; set; }
    }
}
