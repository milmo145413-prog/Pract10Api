namespace WebApplication1.DTOs
{
    public class OrderDTO
    {
        public int ID_orders { get; set; }
        public int User_ID { get; set; }
        public string Order_number { get; set; } = null!;
        public DateTime? Order_date { get; set; }
        public decimal Total_amount { get; set; }
        public string Shipping_address { get; set; } = null!;
        public string? Contact_phone { get; set; }
        public string? Payment_method { get; set; }
        public string Status { get; set; } = null!;
        public List<OrderItemDTO> Items { get; set; } = new();
    }

    public class CreateOrderDTO
    {
        public int User_ID { get; set; }
        public string Order_number { get; set; } = null!;
        public decimal Total_amount { get; set; }
        public string Shipping_address { get; set; } = null!;
        public string? Contact_phone { get; set; }
        public string? Payment_method { get; set; }
    }

    public class UpdateOrderDTO
    {
        public int User_ID { get; set; }
        public string Order_number { get; set; } = null!;
        public DateTime Order_date { get; set; }
        public decimal Total_amount { get; set; }
        public string Shipping_address { get; set; } = null!;
        public string? Contact_phone { get; set; }
        public string? Payment_method { get; set; }
    }

    public class PatchOrderDTO
    {
        public int? User_ID { get; set; }
        public string? Order_number { get; set; }
        public DateTime? Order_date { get; set; }
        public decimal? Total_amount { get; set; }
        public string? Shipping_address { get; set; }
        public string? Contact_phone { get; set; }
        public string? Payment_method { get; set; }
    }
}