using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data poliklinik / unit pelayanan klinik
    /// </summary>
    [Table("poli")]
    public class Poli
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("kode_poli")]
        public string KodePoli { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("nama_poli")]
        public string NamaPoli { get; set; } = string.Empty;

        [MaxLength(250)]
        [Column("deskripsi")]
        public string? Deskripsi { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        // Relasi navigasi
        public virtual ICollection<Dokter> DaftarDokter { get; set; } = new List<Dokter>();
        public virtual ICollection<Pendaftaran> DaftarPendaftaran { get; set; } = new List<Pendaftaran>();
    }
}
