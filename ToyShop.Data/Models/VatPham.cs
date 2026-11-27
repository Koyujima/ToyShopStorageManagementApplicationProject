using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ToyShopStorageManagementApplication.Models
{
    public abstract class VatPham
    {
        [Key]
        public int Id { get; set; }
        public string Ten { get; set; } = string.Empty;
    }
}
