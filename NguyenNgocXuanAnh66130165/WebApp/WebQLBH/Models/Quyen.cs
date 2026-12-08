using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace WebQLBH.Models
{
    public class Quyen
    {
        [Key]
        public byte MaQuyen { get; set; }
        public string TenQuyen { get; set; }
        public string? MoTa { get; set; }
    }
}