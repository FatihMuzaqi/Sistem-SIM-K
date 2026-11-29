using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Master data obat dan perbekalan farmasi klinik
    /// </summary>
    [Table("obat")]
    public class Obat
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("kode_obat")]
        public string KodeObat { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [Column("nama_obat")]
        public string NamaObat { get; set; } = string.Empty;

        [Required]
        [Column("kategori_obat_id")]
        public int KategoriObatId { get; set; }

        [Required]
        [Column("satuan_obat_id")]
        public int SatuanObatId { get; set; }

        [Required]
        [Column("harga_beli", TypeName = "decimal(18,2)")]
        public decimal HargaBeli { get; set; }

        [Required]
        [Column("harga_jual", TypeName = "decimal(18,2)")]
        public decimal HargaJual { get; set; }

        [Column("stok_minimum")]
        public int StokMinimum { get; set; } = 10;

        [Column("stok_saat_ini")]
        public int StokSaatIni { get; set; } = 0;

        [Column("apakah_aktif")]
        public bool ApakahAktif { get; set; } = true;

        [Column("apakah_dihapus")]
        public bool ApakahDihapus { get; set; } = false;

        // Relasi navigasi
        [ForeignKey("KategoriObatId")]
        public virtual KategoriObat? KategoriObat { get; set; }

        [ForeignKey("SatuanObatId")]
        public virtual SatuanObat? SatuanObat { get; set; }

        public virtual ICollection<BatchObat> DaftarBatch { get; set; } = new List<BatchObat>();
        public virtual ICollection<MutasiObat> DaftarMutasi { get; set; } = new List<MutasiObat>();
        public virtual ICollection<DetailResep> DaftarDetailResep { get; set; } = new List<DetailResep>();
    }
}
