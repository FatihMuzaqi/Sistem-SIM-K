using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Resep obat dokter untuk pasien
    /// </summary>
    [Table("resep")]
    public class Resep
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("nomor_resep")]
        public string NomorResep { get; set; } = string.Empty;

        [Column("rekam_medis_id")]
        public long? RekamMedisId { get; set; }

        [Required]
        [Column("pendaftaran_id")]
        public long PendaftaranId { get; set; }

        [Column("waktu_resep")]
        public DateTime WaktuResep { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(30)]
        [Column("status_resep")]
        public string StatusResep { get; set; } = "Menunggu"; // Menunggu, Disiapkan, Diserahkan, Batal

        [Column("waktu_penyerahan")]
        public DateTime? WaktuPenyerahan { get; set; }

        [MaxLength(450)]
        [Column("diserahkan_oleh_pengguna_id")]
        public string? DiserahkanOlehPenggunaId { get; set; }

        [Column("catatan_apoteker", TypeName = "text")]
        public string? CatatanApoteker { get; set; }

        // Relasi navigasi
        [ForeignKey("RekamMedisId")]
        public virtual RekamMedis? RekamMedis { get; set; }

        [ForeignKey("PendaftaranId")]
        public virtual Pendaftaran? Pendaftaran { get; set; }

        [ForeignKey("DiserahkanOlehPenggunaId")]
        public virtual Pengguna? DiserahkanOlehPengguna { get; set; }

        public virtual ICollection<DetailResep> DaftarDetailResep { get; set; } = new List<DetailResep>();
    }
}
