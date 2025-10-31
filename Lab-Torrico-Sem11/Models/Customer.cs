using System.ComponentModel.DataAnnotations;

namespace Lab_Torrico_Sem11.Models
{
    public class Customer
    {
        [Key]
        public int idCustomers { get; set; }
        [StringLength(45)]
        public string? FirstName { get; set; }
        [StringLength(45)]
        public string? LastName { get; set; }
        [StringLength(45)]
        public string? DocumentNumber { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}