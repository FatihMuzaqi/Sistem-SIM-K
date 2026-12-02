using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Pendaftaran kunjungan pasien ke klinik
    /// </summary>
    [Table("pendaftaran")]
    public class Pendaftaran
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("nomor_kunjungan")]
        public string NomorKunjungan { get; set; } = string.Empty;

        [Required]
        [Column("pasien_id")]
        public long PasienId { get; set; }

        [Required]
        [Column("poli_id")]
        public int PoliId { get; set; }

        [Required]
        [Column("dokter_id")]
        public int DokterId { get; set; }

        [Column("jadwal_dokter_id")]
        public int? JadwalDokterId { get; set; }

        [Required]
        [Column("tanggal_kunjungan")]
        public DateTime TanggalKunjungan { get; set; } = DateTime.Today;

        [Required]
        [MaxLength(20)]
        [Column("jenis_pasien")]
        public string JenisPasien { get; set; } = "Umum"; // Umum / BPJS

        [MaxLength(50)]
        [Column("nomor_kartu_bpjs")]
        public string? NomorKartuBPJS { get; set; }

        [Column("keluhan_utama", TypeName = "text")]
        public string? KeluhanUtama { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("status_pendaftaran")]
        public string StatusPendaftaran { get; set; } = "Menunggu"; // Menunggu, Dipanggil, DalamPemeriksaan, Selesai, Batal

        [Column("waktu_dibuat")]
        public DateTime WaktuDibuat { get; set; } = DateTime.Now;

        [MaxLength(450)]
        [Column("dibuat_oleh_pengguna_id")]
        public string? DibuatOlehPenggunaId { get; set; }

        // Relasi navigasi
        [ForeignKey("PasienId")]
        public virtual Pasien? Pasien { get; set; }

        [ForeignKey("PoliId")]
        public virtual Poli? Poli { get; set; }

        [ForeignKey("DokterId")]
        public virtual Dokter? Dokter { get; set; }

        [ForeignKey("JadwalDokterId")]
        public virtual JadwalDokter? JadwalDokter { get; set; }

        [ForeignKey("DibuatOlehPenggunaId")]
        public virtual Pengguna? DibuatOlehPengguna { get; set; }

        public virtual Antrean? Antrean { get; set; }
        public virtual PemeriksaanAwal? PemeriksaanAwal { get; set; }
        public virtual RekamMedis? RekamMedis { get; set; }
        public virtual ICollection<Resep> DaftarResep { get; set; } = new List<Resep>();
        public virtual ICollection<Tagihan> DaftarTagihan { get; set; } = new List<Tagihan>();
    }
}
