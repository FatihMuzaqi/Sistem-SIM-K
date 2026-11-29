using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Antrean pelayanan pasien di poli klinik
    /// </summary>
    [Table("antrean")]
    public class Antrean
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("pendaftaran_id")]
        public long PendaftaranId { get; set; }

        [Required]
        [Column("poli_id")]
        public int PoliId { get; set; }

        [Required]
        [Column("tanggal_antrean")]
        public DateTime TanggalAntrean { get; set; } = DateTime.Today;

        [Required]
        [MaxLength(20)]
        [Column("nomor_antrean")]
        public string NomorAntrean { get; set; } = string.Empty; // Contoh: UMU-001

        [Column("urutan")]
        public int Urutan { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("status_antrean")]
        public string StatusAntrean { get; set; } = "Menunggu"; // Menunggu, Dipanggil, DalamPemeriksaan, Selesai, Batal

        [Column("waktu_panggil")]
        public DateTime? WaktuPanggil { get; set; }

        [Column("waktu_selesai")]
        public DateTime? WaktuSelesai { get; set; }

        // Relasi navigasi
        [ForeignKey("PendaftaranId")]
        public virtual Pendaftaran? Pendaftaran { get; set; }

        [ForeignKey("PoliId")]
        public virtual Poli? Poli { get; set; }
    }
}
