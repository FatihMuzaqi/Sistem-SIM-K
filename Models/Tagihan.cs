using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Tagihan / invoice atas pelayanan klinik yang diterima pasien
    /// </summary>
    [Table("tagihan")]
    public class Tagihan
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("nomor_tagihan")]
        public string NomorTagihan { get; set; } = string.Empty;

        [Required]
        [Column("pendaftaran_id")]
        public long PendaftaranId { get; set; }

        [Required]
        [Column("pasien_id")]
        public long PasienId { get; set; }

        [Column("total_biaya_konsultasi", TypeName = "decimal(18,2)")]
        public decimal TotalBiayaKonsultasi { get; set; } = 0;

        [Column("total_biaya_tindakan", TypeName = "decimal(18,2)")]
        public decimal TotalBiayaTindakan { get; set; } = 0;

        [Column("total_biaya_obat", TypeName = "decimal(18,2)")]
        public decimal TotalBiayaObat { get; set; } = 0;

        [Column("total_biaya_penunjang", TypeName = "decimal(18,2)")]
        public decimal TotalBiayaPenunjang { get; set; } = 0;

        [Column("total_diskon", TypeName = "decimal(18,2)")]
        public decimal TotalDiskon { get; set; } = 0;

        [Required]
        [Column("total_akhir", TypeName = "decimal(18,2)")]
        public decimal TotalAkhir { get; set; } = 0;

        [Required]
        [MaxLength(30)]
        [Column("status_tagihan")]
        public string StatusTagihan { get; set; } = "Belum Lunas"; // Belum Lunas, Lunas, Dibatalkan, Penjamin BPJS

        [Required]
        [MaxLength(20)]
        [Column("jenis_penjamin")]
        public string JenisPenjamin { get; set; } = "Umum"; // Umum / BPJS

        [Column("waktu_dibuat")]
        public DateTime WaktuDibuat { get; set; } = DateTime.Now;

        [MaxLength(450)]
        [Column("dibuat_oleh_pengguna_id")]
        public string? DibuatOlehPenggunaId { get; set; }

        // Relasi navigasi
        [ForeignKey("PendaftaranId")]
        public virtual Pendaftaran? Pendaftaran { get; set; }

        [ForeignKey("PasienId")]
        public virtual Pasien? Pasien { get; set; }

        [ForeignKey("DibuatOlehPenggunaId")]
        public virtual Pengguna? DibuatOlehPengguna { get; set; }

        public virtual ICollection<DetailTagihan> DaftarDetailTagihan { get; set; } = new List<DetailTagihan>();
        public virtual ICollection<Pembayaran> DaftarPembayaran { get; set; } = new List<Pembayaran>();
    }
}
