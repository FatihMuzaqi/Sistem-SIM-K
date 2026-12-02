using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Kelas pembantu untuk paginasi (pagination) data tabel
    /// </summary>
    /// <typeparam name="T">Tipe entitas data</typeparam>
    public class HalamanPaginasi<T>
    {
        public List<T> DaftarItem { get; private set; }
        public int HalamanSaatIni { get; private set; }
        public int TotalHalaman { get; private set; }
        public int TotalItem { get; private set; }
        public int UkuranHalaman { get; private set; }
        public string? KataKunci { get; set; }

        public HalamanPaginasi(List<T> item, int totalData, int indeksHalaman, int ukuranData, string? kataKunci = null)
        {
            DaftarItem = item;
            TotalItem = totalData;
            HalamanSaatIni = indeksHalaman;
            UkuranHalaman = ukuranData;
            TotalHalaman = (int)Math.Ceiling(totalData / (double)ukuranData);
            KataKunci = kataKunci;
        }

        public bool AdaHalamanSebelumnya => HalamanSaatIni > 1;
        public bool AdaHalamanBerikutnya => HalamanSaatIni < TotalHalaman;

        public static async Task<HalamanPaginasi<T>> BuatAsync(IQueryable<T> sumber, int indeksHalaman, int ukuranData, string? kataKunci = null)
        {
            if (indeksHalaman < 1) indeksHalaman = 1;
            if (ukuranData < 1) ukuranData = 10;

            var totalData = await sumber.CountAsync();
            var item = await sumber.Skip((indeksHalaman - 1) * ukuranData).Take(ukuranData).ToListAsync();

            return new HalamanPaginasi<T>(item, totalData, indeksHalaman, ukuranData, kataKunci);
        }
    }
}
