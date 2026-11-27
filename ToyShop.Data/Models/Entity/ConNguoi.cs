using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ToyShop.Data.Models.Entity
{
    public abstract class ConNguoi
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(260)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [MaxLength(150)]
        public string DiaChi { get; set; } = string.Empty;
    }
}
