namespace HugoTorricoLab11.Models
{
    public class Product
    {
        public int ProductId { get; set; }   // idProducts
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool Active { get; set; }

        // Relación: un producto puede estar en muchos detalles
        public List<Detail> Details { get; set; }
    }
}
