using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Rekapitulasi kas harian loket kasir klinik
    /// </summary>
    [Table("kas_harian")]
    public class KasHarian
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("tanggal_kas")]
        public DateTime TanggalKas { get; set; } = DateTime.Today;

        [Required]
        [MaxLength(450)]
        [Column("kasir_pengguna_id")]
        public string KasirPenggunaId { get; set; } = string.Empty;

        [Required]
        [Column("saldo_awal", TypeName = "decimal(18,2)")]
        public decimal SaldoAwal { get; set; } = 0;

        [Column("total_pemasukan", TypeName = "decimal(18,2)")]
        public decimal TotalPemasukan { get; set; } = 0;

        [Column("total_pengeluaran", TypeName = "decimal(18,2)")]
        public decimal TotalPengeluaran { get; set; } = 0;

        [Required]
        [Column("saldo_akhir", TypeName = "decimal(18,2)")]
        public decimal SaldoAkhir { get; set; } = 0;

        [Required]
        [MaxLength(20)]
        [Column("status_kas")]
        public string StatusKas { get; set; } = "Buka"; // Buka, Tutup

        [Column("waktu_buka")]
        public DateTime WaktuBuka { get; set; } = DateTime.Now;

        [Column("waktu_tutup")]
        public DateTime? WaktuTutup { get; set; }

        [Column("catatan", TypeName = "text")]
        public string? Catatan { get; set; }

        // Relasi navigasi
        [ForeignKey("KasirPenggunaId")]
        public virtual Pengguna? KasirPengguna { get; set; }
    }
}
