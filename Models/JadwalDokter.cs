using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Jadwal praktik dokter berdasarkan hari dan jam
    /// </summary>
    [Table("jadwal_dokter")]
    public class JadwalDokter
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("dokter_id")]
        public int DokterId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("hari")]
        public string Hari { get; set; } = string.Empty; // Contoh: Senin, Selasa, dst.

        [Required]
        [Column("jam_mulai")]
        public TimeSpan JamMulai { get; set; }

        [Required]
        [Column("jam_selesai")]
        public TimeSpan JamSelesai { get; set; }

        [Column("kuota_pasien")]
        public int KuotaPasien { get; set; } = 30;

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        // Relasi navigasi
        [ForeignKey("DokterId")]
        public virtual Dokter? Dokter { get; set; }

        public virtual ICollection<Pendaftaran> DaftarPendaftaran { get; set; } = new List<Pendaftaran>();
    }
}
