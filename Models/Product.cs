namespace WebApplication1.Models
{
    public class Product
    {
        public int ID_products { get; set; }
        public string Title { get; set; } = null!;
        public string? Discription { get; set; }
        public decimal Price { get; set; }
        public int ID_category { get; set; }
        public int Stock_quantity { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}