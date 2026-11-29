using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data dokter klinik
    /// </summary>
    [Table("dokter")]
    public class Dokter
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [MaxLength(450)]
        [Column("pengguna_id")]
        public string? PenggunaId { get; set; }

        [Column("poli_id")]
        public int? PoliId { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("nama_dokter")]
        public string NamaDokter { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("nomor_sip")]
        public string? NomorSIP { get; set; }

        [MaxLength(100)]
        [Column("spesialisasi")]
        public string? Spesialisasi { get; set; }

        [MaxLength(20)]
        [Column("nomor_telepon")]
        public string? NomorTelepon { get; set; }

        [MaxLength(100)]
        [Column("email")]
        public string? Email { get; set; }

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        // Relasi navigasi
        [ForeignKey("PenggunaId")]
        public virtual Pengguna? Pengguna { get; set; }

        [ForeignKey("PoliId")]
        public virtual Poli? Poli { get; set; }

        public virtual ICollection<JadwalDokter> DaftarJadwal { get; set; } = new List<JadwalDokter>();
        public virtual ICollection<Pendaftaran> DaftarPendaftaran { get; set; } = new List<Pendaftaran>();
        public virtual ICollection<RekamMedis> DaftarRekamMedis { get; set; } = new List<RekamMedis>();
    }
}
