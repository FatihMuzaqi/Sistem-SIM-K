using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data distributor / supplier obat dan alat kesehatan
    /// </summary>
    [Table("supplier")]
    public class Supplier
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("nama_supplier")]
        public string NamaSupplier { get; set; } = string.Empty;

        [Column("alamat", TypeName = "text")]
        public string? Alamat { get; set; }

        [MaxLength(20)]
        [Column("nomor_telepon")]
        public string? NomorTelepon { get; set; }

        [MaxLength(100)]
        [Column("email")]
        public string? Email { get; set; }

        [MaxLength(100)]
        [Column("nama_kontak")]
        public string? NamaKontak { get; set; } // Nama PIC

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        public virtual ICollection<PembelianObat> DaftarPembelian { get; set; } = new List<PembelianObat>();
    }
}
