using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SimKlinik.Models;

namespace SimKlinik.Data
{
    /// <summary>
    /// Database context utama aplikasi SIM Klinik menggunakan MySQL
    /// </summary>
    public class KlinikDbContext : IdentityDbContext<Pengguna, PeranPengguna, string>
    {
        public KlinikDbContext(DbContextOptions<KlinikDbContext> opsi) : base(opsi)
        {
        }

        // Master Data
        public DbSet<LogAudit> LogAudit { get; set; }
        public DbSet<Poli> Poli { get; set; }
        public DbSet<Dokter> Dokter { get; set; }
        public DbSet<Perawat> Perawat { get; set; }
        public DbSet<JadwalDokter> JadwalDokter { get; set; }
        public DbSet<Pasien> Pasien { get; set; }
        public DbSet<Diagnosis> Diagnosis { get; set; }
        public DbSet<Tindakan> Tindakan { get; set; }
        public DbSet<TarifLayanan> TarifLayanan { get; set; }

        // Pelayanan dan Rekam Medis
        public DbSet<Pendaftaran> Pendaftaran { get; set; }
        public DbSet<Antrean> Antrean { get; set; }
        public DbSet<PemeriksaanAwal> PemeriksaanAwal { get; set; }
        public DbSet<RekamMedis> RekamMedis { get; set; }
        public DbSet<DetailDiagnosis> DetailDiagnosis { get; set; }
        public DbSet<TindakanPasien> TindakanPasien { get; set; }

        // Farmasi dan Obat
        public DbSet<KategoriObat> KategoriObat { get; set; }
        public DbSet<SatuanObat> SatuanObat { get; set; }
        public DbSet<Obat> Obat { get; set; }
        public DbSet<BatchObat> BatchObat { get; set; }
        public DbSet<StokObat> StokObat { get; set; }
        public DbSet<MutasiObat> MutasiObat { get; set; }
        public DbSet<Supplier> Supplier { get; set; }
        public DbSet<PembelianObat> PembelianObat { get; set; }
        public DbSet<DetailPembelianObat> DetailPembelianObat { get; set; }
        public DbSet<Resep> Resep { get; set; }
        public DbSet<DetailResep> DetailResep { get; set; }

        // Keuangan dan Kasir
        public DbSet<Tagihan> Tagihan { get; set; }
        public DbSet<DetailTagihan> DetailTagihan { get; set; }
        public DbSet<Pembayaran> Pembayaran { get; set; }
        public DbSet<KasHarian> KasHarian { get; set; }

        protected override void OnModelCreating(ModelBuilder pembangunModel)
        {
            base.OnModelCreating(pembangunModel);

            // Indeks dan batas keunikan data
            pembangunModel.Entity<Pasien>(entitas =>
            {
                entitas.HasIndex(p => p.NomorRekamMedis).IsUnique();
                entitas.HasIndex(p => p.NIK);
            });

            pembangunModel.Entity<Poli>(entitas =>
            {
                entitas.HasIndex(p => p.KodePoli).IsUnique();
            });

            pembangunModel.Entity<Pendaftaran>(entitas =>
            {
                entitas.HasIndex(p => p.NomorKunjungan).IsUnique();
                entitas.HasIndex(p => p.TanggalKunjungan);
            });

            pembangunModel.Entity<Antrean>(entitas =>
            {
                entitas.HasIndex(a => new { a.TanggalAntrean, a.PoliId, a.NomorAntrean }).IsUnique();
            });

            pembangunModel.Entity<Obat>(entitas =>
            {
                entitas.HasIndex(o => o.KodeObat).IsUnique();
            });

            pembangunModel.Entity<Resep>(entitas =>
            {
                entitas.HasIndex(r => r.NomorResep).IsUnique();
            });

            pembangunModel.Entity<Tagihan>(entitas =>
            {
                entitas.HasIndex(t => t.NomorTagihan).IsUnique();
            });

            pembangunModel.Entity<Pembayaran>(entitas =>
            {
                entitas.HasIndex(p => p.NomorKuitansi).IsUnique();
            });

            // Konfigurasi Relasi One-to-One / One-to-Many dan OnDelete Restrict untuk keamanan data
            pembangunModel.Entity<Pendaftaran>()
                .HasOne(p => p.Antrean)
                .WithOne(a => a.Pendaftaran)
                .HasForeignKey<Antrean>(a => a.PendaftaranId)
                .OnDelete(DeleteBehavior.Cascade);

            pembangunModel.Entity<Pendaftaran>()
                .HasOne(p => p.PemeriksaanAwal)
                .WithOne(pa => pa.Pendaftaran)
                .HasForeignKey<PemeriksaanAwal>(pa => pa.PendaftaranId)
                .OnDelete(DeleteBehavior.Cascade);

            pembangunModel.Entity<Pendaftaran>()
                .HasOne(p => p.RekamMedis)
                .WithOne(rm => rm.Pendaftaran)
                .HasForeignKey<RekamMedis>(rm => rm.PendaftaranId)
                .OnDelete(DeleteBehavior.Restrict);

            pembangunModel.Entity<Pendaftaran>()
                .HasOne(p => p.Pasien)
                .WithMany(pas => pas.DaftarPendaftaran)
                .HasForeignKey(p => p.PasienId)
                .OnDelete(DeleteBehavior.Restrict);

            pembangunModel.Entity<Pendaftaran>()
                .HasOne(p => p.JadwalDokter)
                .WithMany(j => j.DaftarPendaftaran)
                .HasForeignKey(p => p.JadwalDokterId)
                .OnDelete(DeleteBehavior.SetNull);

            pembangunModel.Entity<Tagihan>()
                .HasOne(t => t.Pendaftaran)
                .WithMany(p => p.DaftarTagihan)
                .HasForeignKey(t => t.PendaftaranId)
                .OnDelete(DeleteBehavior.Restrict);

            pembangunModel.Entity<Tagihan>()
                .HasOne(t => t.Pasien)
                .WithMany(pas => pas.DaftarTagihan)
                .HasForeignKey(t => t.PasienId)
                .OnDelete(DeleteBehavior.Restrict);

            pembangunModel.Entity<DetailTagihan>()
                .HasOne(dt => dt.Tagihan)
                .WithMany(t => t.DaftarDetailTagihan)
                .HasForeignKey(dt => dt.TagihanId)
                .OnDelete(DeleteBehavior.Cascade);

            pembangunModel.Entity<Pembayaran>()
                .HasOne(p => p.Tagihan)
                .WithMany(t => t.DaftarPembayaran)
                .HasForeignKey(p => p.TagihanId)
                .OnDelete(DeleteBehavior.Restrict);

            pembangunModel.Entity<DetailResep>()
                .HasOne(dr => dr.Resep)
                .WithMany(r => r.DaftarDetailResep)
                .HasForeignKey(dr => dr.ResepId)
                .OnDelete(DeleteBehavior.Cascade);

            pembangunModel.Entity<DetailDiagnosis>()
                .HasOne(dd => dd.RekamMedis)
                .WithMany(rm => rm.DaftarDetailDiagnosis)
                .HasForeignKey(dd => dd.RekamMedisId)
                .OnDelete(DeleteBehavior.Cascade);

            pembangunModel.Entity<TindakanPasien>()
                .HasOne(tp => tp.RekamMedis)
                .WithMany(rm => rm.DaftarTindakanPasien)
                .HasForeignKey(tp => tp.RekamMedisId)
                .OnDelete(DeleteBehavior.Cascade);

            pembangunModel.Entity<DetailPembelianObat>()
                .HasOne(dp => dp.PembelianObat)
                .WithMany(po => po.DaftarDetailPembelian)
                .HasForeignKey(dp => dp.PembelianObatId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
