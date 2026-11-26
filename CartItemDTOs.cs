namespace WebApplication1.DTOs
{
    public class CartItemDTO
    {
        public int ID_cartItems { get; set; }
        public int Cart_ID { get; set; }
        public int Product_ID { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateCartItemDTO
    {
        public int Cart_ID { get; set; }
        public int Product_ID { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCartItemDTO
    {
        public int Cart_ID { get; set; }
        public int Product_ID { get; set; }
        public int Quantity { get; set; }
    }

    public class PatchCartItemDTO
    {
        public int? Cart_ID { get; set; }
        public int? Product_ID { get; set; }
        public int? Quantity { get; set; }
    }
}