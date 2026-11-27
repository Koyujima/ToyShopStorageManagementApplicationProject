using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ToyShop.Data.Models.Entity
{
    public class NguoiDung : ConNguoi
    {
        [Required]
        [MaxLength(50)]
        public string TenND { get; set; } = string.Empty;
        [Required]
        [MaxLength(5)]
        public string MaBuuDien { get; set; } = string.Empty;
        [Required]
        public string MatKhau { get; set; } = string.Empty;

    }
}
