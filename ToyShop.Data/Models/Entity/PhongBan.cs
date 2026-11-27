using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ToyShop.Data.Models.Entity
{
    public class PhongBan
    {
        [Key]
        [MaxLength(20)]
        public string? MaPB { get; set; } = string.Empty;
        public string? TenPB { get; set; } = string.Empty;
    }
}
