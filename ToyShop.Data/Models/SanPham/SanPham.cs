using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ToyShopStorageManagementApplication.Models.SanPham
{
    public sealed class SanPham : VatPham
    {
        [Required]
        public int DonGia { get; set; }
        [Required]
        public int? MaLSP { get; set; }
        [ForeignKey(nameof(MaLSP))]
        public LoaiSanPham? LoaiSanPham { get; init; }
    }
}
