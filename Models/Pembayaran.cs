using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Transaksi penerimaan pembayaran tagihan di kasir
    /// </summary>
    [Table("pembayaran")]
    public class Pembayaran
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("nomor_kuitansi")]
        public string NomorKuitansi { get; set; } = string.Empty;

        [Required]
        [Column("tagihan_id")]
        public long TagihanId { get; set; }

        [Column("waktu_pembayaran")]
        public DateTime WaktuPembayaran { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(30)]
        [Column("metode_pembayaran")]
        public string MetodePembayaran { get; set; } = "Tunai"; // Tunai, Transfer, QRIS

        [Required]
        [Column("jumlah_dibayar", TypeName = "decimal(18,2)")]
        public decimal JumlahDibayar { get; set; }

        [Column("jumlah_kembalian", TypeName = "decimal(18,2)")]
        public decimal JumlahKembalian { get; set; } = 0;

        [MaxLength(100)]
        [Column("nomor_referensi")]
        public string? NomorReferensi { get; set; } // Nomor ref transfer / transaksi QRIS

        [MaxLength(450)]
        [Column("diterima_oleh_pengguna_id")]
        public string? DiterimaOlehPenggunaId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("status_pembayaran")]
        public string StatusPembayaran { get; set; } = "Berhasil"; // Berhasil, Batal

        [Column("alasan_pembatalan", TypeName = "text")]
        public string? AlasanPembatalan { get; set; }

        [MaxLength(450)]
        [Column("dibatalkan_oleh_pengguna_id")]
        public string? DibatalkanOlehPenggunaId { get; set; }

        // Relasi navigasi
        [ForeignKey("TagihanId")]
        public virtual Tagihan? Tagihan { get; set; }

        [ForeignKey("DiterimaOlehPenggunaId")]
        public virtual Pengguna? DiterimaOlehPengguna { get; set; }

        [ForeignKey("DibatalkanOlehPenggunaId")]
        public virtual Pengguna? DibatalkanOlehPengguna { get; set; }
    }
}
