using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Pemeriksaan awal tanda-tanda vital oleh perawat (Triage / Vital Signs)
    /// </summary>
    [Table("pemeriksaan_awal")]
    public class PemeriksaanAwal
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("pendaftaran_id")]
        public long PendaftaranId { get; set; }

        [Column("perawat_id")]
        public int? PerawatId { get; set; }

        [Column("tekanan_darah_sistolik")]
        public int? TekananDarahSistolik { get; set; }

        [Column("tekanan_darah_diastolik")]
        public int? TekananDarahDiastolik { get; set; }

        [Column("berat_badan", TypeName = "decimal(5,2)")]
        public decimal? BeratBadan { get; set; } // kg

        [Column("tinggi_badan", TypeName = "decimal(5,2)")]
        public decimal? TinggiBadan { get; set; } // cm

        [Column("suhu_tubuh", TypeName = "decimal(4,1)")]
        public decimal? SuhuTubuh { get; set; } // Celcius

        [Column("denyut_nadi")]
        public int? DenyutNadi { get; set; } // bpm

        [Column("frekuensi_pernapasan")]
        public int? FrekuensiPernapasan { get; set; } // x/menit

        [Column("keluhan_awal", TypeName = "text")]
        public string? KeluhanAwal { get; set; }

        [MaxLength(250)]
        [Column("alergi_diketahui")]
        public string? AlergiDiketahui { get; set; }

        [Column("catatan_perawat", TypeName = "text")]
        public string? CatatanPerawat { get; set; }

        [Column("waktu_pemeriksaan")]
        public DateTime WaktuPemeriksaan { get; set; } = DateTime.Now;

        // Relasi navigasi
        [ForeignKey("PendaftaranId")]
        public virtual Pendaftaran? Pendaftaran { get; set; }

        [ForeignKey("PerawatId")]
        public virtual Perawat? Perawat { get; set; }
    }
}
