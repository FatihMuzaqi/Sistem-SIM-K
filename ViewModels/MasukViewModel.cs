using System.ComponentModel.DataAnnotations;

namespace SimKlinik.ViewModels
{
    /// <summary>
    /// Model tampilan untuk formulir autentikasi / login pengguna
    /// </summary>
    public class MasukViewModel
    {
        [Required(ErrorMessage = "Nama pengguna atau email wajib diisi.")]
        [Display(Name = "Nama Pengguna / Surel")]
        public string NamaPengguna { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kata sandi wajib diisi.")]
        [DataType(DataType.Password)]
        [Display(Name = "Kata Sandi")]
        public string KataSandi { get; set; } = string.Empty;

        [Display(Name = "Ingat sesi login saya")]
        public bool IngatSaya { get; set; } = false;

        public string? TautanBalik { get; set; }
    }
}
