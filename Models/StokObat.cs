using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Pencatatan posisi stok fisik obat dan lokasinya di apotek/gudang
    /// </summary>
    [Table("stok_obat")]
    public class StokObat
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("obat_id")]
        public int ObatId { get; set; }

        [Column("batch_obat_id")]
        public long? BatchObatId { get; set; }

        [Column("jumlah_stok")]
        public int JumlahStok { get; set; }

        [MaxLength(100)]
        [Column("lokasi_penyimpanan")]
        public string? LokasiPenyimpanan { get; set; } // Rak Apotek, Gudang Utama, Kulkas Farmasi

        [Column("waktu_pembaruan")]
        public DateTime WaktuPembaruan { get; set; } = DateTime.Now;

        // Relasi navigasi
        [ForeignKey("ObatId")]
        public virtual Obat? Obat { get; set; }

        [ForeignKey("BatchObatId")]
        public virtual BatchObat? BatchObat { get; set; }
    }
}
