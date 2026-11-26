namespace WebApplication1.Models
{
    public class OrderItem
    {
        public int ID_orderItems { get; set; }
        public int Order_id { get; set; }
        public int Product_id { get; set; }
        public int Quantity { get; set; }
        public decimal Price_per_unit { get; set; }
        public decimal Total_price { get; set; }

        public virtual Order Order { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}