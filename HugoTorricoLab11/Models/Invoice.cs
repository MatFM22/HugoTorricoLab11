namespace HugoTorricoLab11.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }    // idInvoices
        public int CustomerId { get; set; }   // FK -> Customer

        public DateTime Date { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Total { get; set; }

        // Relación con Customer (muchas facturas pertenecen a un cliente)
        public Customer Customer { get; set; }

        // Relación: una factura tiene muchos detalles
        public List<Detail> Details { get; set; }
    }
}
