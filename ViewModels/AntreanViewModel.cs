using System;
using System.Collections.Generic;
using SimKlinik.Models;

namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Model tampilan papan antrean harian dan pemanggilan pasien
    /// </summary>
    public class DaftarAntreanViewModel
    {
        public DateTime TanggalAntrean { get; set; } = DateTime.Today;
        public int? PoliIdDipilih { get; set; }
        public string? StatusDipilih { get; set; }
        public string? KataKunci { get; set; }

        public List<Antrean> DaftarAntrean { get; set; } = new List<Antrean>();
        public List<Antrean> AntreanSedangDipanggil { get; set; } = new List<Antrean>();

        // Ringkasan Statistik Harian
        public int JumlahMenunggu { get; set; }
        public int JumlahDipanggil { get; set; }
        public int JumlahDalamPemeriksaan { get; set; }
        public int JumlahSelesai { get; set; }
        public int JumlahBatalTidakHadir { get; set; }
    }
}
