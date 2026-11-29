using System;
using System.Collections.Generic;

namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Model tampilan untuk menyajikan ringkasan statistik dan metrik pada dasbor SIM Klinik
    /// </summary>
    public class DasborViewModel
    {
        public string NamaPengguna { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string PeranPengguna { get; set; } = string.Empty;
        public DateTime TanggalHariIni { get; set; } = DateTime.Today;

        // Kartu Statistik Utama
        public int TotalPasienHariIni { get; set; }
        public int TotalPasienBaru { get; set; }
        public int TotalPasienLama { get; set; }
        public int JumlahAntreanMenunggu { get; set; }
        public int TotalPemeriksaanSelesai { get; set; }
        public decimal PendapatanHariIni { get; set; }
        public int TransaksiBelumLunas { get; set; }
        public int JumlahObatHampirHabis { get; set; }

        // Data Ringkasan Tabel
        public List<ItemAntreanDasbor> AntreanHariIni { get; set; } = new List<ItemAntreanDasbor>();
        public List<ItemObatMenipisDasbor> DaftarObatMenipis { get; set; } = new List<ItemObatMenipisDasbor>();
        public List<ItemAktivitasTerbaruDasbor> AktivitasTerbaru { get; set; } = new List<ItemAktivitasTerbaruDasbor>();
    }

    public class ItemAntreanDasbor
    {
        public string NomorAntrean { get; set; } = string.Empty;
        public string NomorRekamMedis { get; set; } = string.Empty;
        public string NamaPasien { get; set; } = string.Empty;
        public string NamaPoli { get; set; } = string.Empty;
        public string NamaDokter { get; set; } = string.Empty;
        public string StatusAntrean { get; set; } = string.Empty;
        public string JenisPasien { get; set; } = string.Empty;
    }

    public class ItemObatMenipisDasbor
    {
        public string KodeObat { get; set; } = string.Empty;
        public string NamaObat { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public int StokSaatIni { get; set; }
        public int StokMinimum { get; set; }
        public string Satuan { get; set; } = string.Empty;
    }

    public class ItemAktivitasTerbaruDasbor
    {
        public string Pengguna { get; set; } = string.Empty;
        public string Aktivitas { get; set; } = string.Empty;
        public string Modul { get; set; } = string.Empty;
        public DateTime Waktu { get; set; }
    }
}
