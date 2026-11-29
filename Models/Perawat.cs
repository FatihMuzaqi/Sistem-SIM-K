using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data perawat klinik
    /// </summary>
    [Table("perawat")]
    public class Perawat
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [MaxLength(450)]
        [Column("pengguna_id")]
        public string? PenggunaId { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("nama_perawat")]
        public string NamaPerawat { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("nomor_str")]
        public string? NomorSTR { get; set; }

        [MaxLength(20)]
        [Column("nomor_telepon")]
        public string? NomorTelepon { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        // Relasi navigasi
        [ForeignKey("PenggunaId")]
        public virtual Pengguna? Pengguna { get; set; }

        public virtual ICollection<PemeriksaanAwal> DaftarPemeriksaanAwal { get; set; } = new List<PemeriksaanAwal>();
    }
}
