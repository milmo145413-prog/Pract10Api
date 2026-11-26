namespace WebApplication1.DTOs
{
    public class CartDTO
    {
        public int ID_carts { get; set; }
        public int ID_user { get; set; }
    }

    public class CreateCartDTO
    {
        public int ID_user { get; set; }
    }

    public class UpdateCartDTO
    {
        public int ID_user { get; set; }
    }

    public class PatchCartDTO
    {
        public int? ID_user { get; set; }
    }
}