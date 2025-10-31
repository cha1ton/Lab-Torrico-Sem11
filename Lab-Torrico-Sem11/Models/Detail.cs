using System.ComponentModel.DataAnnotations;

namespace Lab_Torrico_Sem11.Models
{
    public class Detail
    {
        [Key]
        public int idDetails { get; set; }

        public int Products_idProducts { get; set; }
        public Product? Product { get; set; }

        public int Invoices_idInvoices { get; set; }
        public Invoice? Invoice { get; set; }

        public int Amount { get; set; }
        public float Price { get; set; }
        public float SubTotal { get; set; }
        public bool IsDeleted { get; set; }
    }
}