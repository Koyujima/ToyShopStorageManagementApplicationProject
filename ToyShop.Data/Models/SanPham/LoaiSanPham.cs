using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ToyShopStorageManagementApplication.Models.SanPham
{
    public class LoaiSanPham : VatPham
    {
        [Required]
        public int? MaNSP { get; set; }
        [Required]
        [ForeignKey(nameof(MaNSP))]
        public NhomSanPham? NhomSanPham { get; set; } = null;
    }
}
