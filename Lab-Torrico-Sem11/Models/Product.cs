using System.ComponentModel.DataAnnotations;

namespace Lab_Torrico_Sem11.Models
{
    public class Product
    {
        [Key]
        public int idProducts { get; set; }
        [StringLength(45)]
        public string? Name { get; set; }
        public float Price { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation
        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}