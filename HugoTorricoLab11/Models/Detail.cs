namespace HugoTorricoLab11.Models
{
    public class Detail
    {
        public int DetailId { get; set; }        // idDetails
        public int ProductId { get; set; }       // FK -> Product
        public int InvoiceId { get; set; }       // FK -> Invoice

        public int Amount { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal { get; set; }

        // Relaciones
        public Product Product { get; set; }
        public Invoice Invoice { get; set; }
    }
}
