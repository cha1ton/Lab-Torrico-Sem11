using System.ComponentModel.DataAnnotations;

namespace Lab_Torrico_Sem11.Models
{
    public class Invoice
    {
        [Key]
        public int idInvoices { get; set; }

        // FK to Customers
        public int Customers_idCustomers { get; set; }
        public Customer? Customer { get; set; }

        public DateTime Date { get; set; }
        [StringLength(45)]
        public string? InvoiceNumber { get; set; }
        public float Total { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation
        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}