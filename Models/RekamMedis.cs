using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimKlinik.Models
{
    /// <summary>
    /// Rekam Medis Elektronik (RME) hasil pemeriksaan dokter
    /// </summary>
    [Table("rekam_medis")]
    public class RekamMedis
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("pendaftaran_id")]
        public long PendaftaranId { get; set; }

        [Required]
        [Column("dokter_id")]
        public int DokterId { get; set; }

        [Column("waktu_pemeriksaan")]
        public DateTime WaktuPemeriksaan { get; set; } = DateTime.Now;

        [Required]
        [Column("anamnesis", TypeName = "text")]
        public string Anamnesis { get; set; } = string.Empty;

        [Column("pemeriksaan_fisik", TypeName = "text")]
        public string? PemeriksaanFisik { get; set; }

        [Column("catatan_dokter", TypeName = "text")]
        public string? CatatanDokter { get; set; }

        [Column("rencana_tindak_lanjut", TypeName = "text")]
        public string? RencanaTindakLanjut { get; set; }

        [MaxLength(250)]
        [Column("rujukan")]
        public string? Rujukan { get; set; }

        [Column("apakah_final")]
        public bool ApakahFinal { get; set; } = false;

        [Column("waktu_finalisasi")]
        public DateTime? WaktuFinalisasi { get; set; }

        [MaxLength(450)]
        [Column("difinalisasi_oleh")]
        public string? DifinalisasiOleh { get; set; }

        // Mekanisme pencatatan koreksi
        [Column("alasan_koreksi", TypeName = "text")]
        public string? AlasanKoreksi { get; set; }

        [Column("catatan_koreksi", TypeName = "text")]
        public string? CatatanKoreksi { get; set; }

        [Column("waktu_koreksi")]
        public DateTime? WaktuKoreksi { get; set; }

        [MaxLength(450)]
        [Column("dikoreksi_oleh")]
        public string? DikoreksiOleh { get; set; }

        // Relasi navigasi
        [ForeignKey("PendaftaranId")]
        public virtual Pendaftaran? Pendaftaran { get; set; }

        [ForeignKey("DokterId")]
        public virtual Dokter? Dokter { get; set; }

        [ForeignKey("DifinalisasiOleh")]
        public virtual Pengguna? PenggunaFinalisasi { get; set; }

        [ForeignKey("DikoreksiOleh")]
        public virtual Pengguna? PenggunaKoreksi { get; set; }

        public virtual ICollection<DetailDiagnosis> DaftarDetailDiagnosis { get; set; } = new List<DetailDiagnosis>();
        public virtual ICollection<TindakanPasien> DaftarTindakanPasien { get; set; } = new List<TindakanPasien>();
        public virtual ICollection<Resep> DaftarResep { get; set; } = new List<Resep>();
    }
}
