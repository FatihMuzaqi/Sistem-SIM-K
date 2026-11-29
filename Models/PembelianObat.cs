using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Transaksi pengadaan / pembelian obat dari supplier
    /// </summary>
    [Table("pembelian_obat")]
    public class PembelianObat
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nomor_faktur")]
        public string NomorFaktur { get; set; } = string.Empty;

        [Required]
        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Required]
        [Column("tanggal_pembelian")]
        public DateTime TanggalPembelian { get; set; } = DateTime.Today;

        [Required]
        [Column("total_pembelian", TypeName = "decimal(18,2)")]
        public decimal TotalPembelian { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("status_pembelian")]
        public string StatusPembelian { get; set; } = "Selesai"; // Diterima, Selesai, Batal

        [Column("catatan", TypeName = "text")]
        public string? Catatan { get; set; }

        [Column("waktu_dibuat")]
        public DateTime WaktuDibuat { get; set; } = DateTime.Now;

        [MaxLength(450)]
        [Column("dibuat_oleh_pengguna_id")]
        public string? DibuatOlehPenggunaId { get; set; }

        // Relasi navigasi
        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey("DibuatOlehPenggunaId")]
        public virtual Pengguna? DibuatOlehPengguna { get; set; }

        public virtual ICollection<DetailPembelianObat> DaftarDetailPembelian { get; set; } = new List<DetailPembelianObat>();
    }
}
