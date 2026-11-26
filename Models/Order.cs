namespace WebApplication1.Models
{
    public class Order
    {
        public int ID_orders { get; set; }
        public int User_ID { get; set; }
        public string Order_number { get; set; } = null!;
        public DateTime? Order_date { get; set; }
        public decimal Total_amount { get; set; }
        public string Shipping_address { get; set; } = null!;
        public string? Contact_phone { get; set; }
        public string? Payment_method { get; set; }
        public string Status { get; set; } = "Created";

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<OrderHistory> History { get; set; } = new List<OrderHistory>();
    }
}