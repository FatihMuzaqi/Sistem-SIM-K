using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Rincian item obat yang dibeli dalam faktur pembelian
    /// </summary>
    [Table("detail_pembelian_obat")]
    public class DetailPembelianObat
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("pembelian_obat_id")]
        public long PembelianObatId { get; set; }

        [Required]
        [Column("obat_id")]
        public int ObatId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nomor_batch")]
        public string NomorBatch { get; set; } = string.Empty;

        [Required]
        [Column("tanggal_kedaluwarsa")]
        public DateTime TanggalKedaluwarsa { get; set; }

        [Column("jumlah")]
        public int Jumlah { get; set; }

        [Required]
        [Column("harga_beli", TypeName = "decimal(18,2)")]
        public decimal HargaBeli { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        // Relasi navigasi
        [ForeignKey("PembelianObatId")]
        public virtual PembelianObat? PembelianObat { get; set; }

        [ForeignKey("ObatId")]
        public virtual Obat? Obat { get; set; }
    }
}
