namespace WebApplication1.Models
{
    public class CartItem
    {
        public int ID_cartItems { get; set; }
        public int Cart_ID { get; set; }
        public int Product_ID { get; set; }
        public int Quantity { get; set; }
    }
}