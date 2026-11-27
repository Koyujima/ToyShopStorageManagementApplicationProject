using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ToyShop.Data.Models.Entity
{
    public class NhanVien : ConNguoi
    {
        [Required]
        [MaxLength(30)]
        public string HoNV { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string TenNV { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string? MaPB { get; set; } = string.Empty;
        [ForeignKey(nameof(MaPB))]
        public PhongBan? PhongBan { get; set; } = null;
    }
}
