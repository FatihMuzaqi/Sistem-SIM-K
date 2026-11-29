using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Pencatatan kartu stok dan riwayat mutasi perpindahan obat masuk/keluar
    /// </summary>
    [Table("mutasi_obat")]
    public class MutasiObat
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("obat_id")]
        public int ObatId { get; set; }

        [Column("batch_obat_id")]
        public long? BatchObatId { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("jenis_mutasi")]
        public string JenisMutasi { get; set; } = "Masuk"; // Masuk, Keluar, Penyesuaian, Retur

        [Column("jumlah")]
        public int Jumlah { get; set; }

        [Column("stok_sebelum")]
        public int StokSebelum { get; set; }

        [Column("stok_sesudah")]
        public int StokSesudah { get; set; }

        [MaxLength(250)]
        [Column("keterangan")]
        public string? Keterangan { get; set; }

        [Column("waktu_mutasi")]
        public DateTime WaktuMutasi { get; set; } = DateTime.Now;

        [MaxLength(450)]
        [Column("dilakukan_oleh_pengguna_id")]
        public string? DilakukanOlehPenggunaId { get; set; }

        // Relasi navigasi
        [ForeignKey("ObatId")]
        public virtual Obat? Obat { get; set; }

        [ForeignKey("BatchObatId")]
        public virtual BatchObat? BatchObat { get; set; }

        [ForeignKey("DilakukanOlehPenggunaId")]
        public virtual Pengguna? DilakukanOlehPengguna { get; set; }
    }
}
