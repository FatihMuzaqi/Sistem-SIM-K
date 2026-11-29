using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SimKlinik.Models
{
    /// <summary>
    /// Entitas peran/hak akses pengguna yang mewarisi IdentityRole
    /// </summary>
    public class PeranPengguna : IdentityRole
    {
        public PeranPengguna() : base()
        {
        }

        public PeranPengguna(string namaPeran) : base(namaPeran)
        {
        }

        [MaxLength(250)]
        [Column("deskripsi")]
        public string? Deskripsi { get; set; }
    }
}
