using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Pencatatan batch produksi dan tanggal kedaluwarsa (kadaluwarsa) obat
    /// </summary>
    [Table("batch_obat")]
    public class BatchObat
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("obat_id")]
        public int ObatId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nomor_batch")]
        public string NomorBatch { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("nomor_lot")]
        public string? NomorLot { get; set; }

        [Required]
        [Column("tanggal_kedaluwarsa")]
        public DateTime TanggalKedaluwarsa { get; set; }

        [Column("jumlah_masuk")]
        public int JumlahMasuk { get; set; }

        [Column("sisa_stok")]
        public int SisaStok { get; set; }

        [Column("waktu_masuk")]
        public DateTime WaktuMasuk { get; set; } = DateTime.Now;

        // Relasi navigasi
        [ForeignKey("ObatId")]
        public virtual Obat? Obat { get; set; }

        public virtual ICollection<MutasiObat> DaftarMutasi { get; set; } = new List<MutasiObat>();
        public virtual ICollection<DetailResep> DaftarDetailResep { get; set; } = new List<DetailResep>();
    }
}
