namespace WebApplication1.DTOs
{
    public class OrderItemDTO
    {
        public int ID_orderItems { get; set; }
        public int Order_id { get; set; }
        public int Product_id { get; set; }
        public int Quantity { get; set; }
        public decimal Price_per_unit { get; set; }
        public decimal Total_price { get; set; }
    }

    public class CreateOrderItemDTO
    {
        public int Order_id { get; set; }
        public int Product_id { get; set; }
        public int Quantity { get; set; }
        public decimal Price_per_unit { get; set; }
        public decimal Total_price { get; set; }
    }

    public class UpdateOrderItemDTO
    {
        public int Order_id { get; set; }
        public int Product_id { get; set; }
        public int Quantity { get; set; }
        public decimal Price_per_unit { get; set; }
        public decimal Total_price { get; set; }
    }

    public class PatchOrderItemDTO
    {
        public int? Order_id { get; set; }
        public int? Product_id { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price_per_unit { get; set; }
        public decimal? Total_price { get; set; }
    }
}