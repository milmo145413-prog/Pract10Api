namespace WebApplication1.DTOs
{
    public class ProductDTO
    {
        public int ID_products { get; set; }
        public string Title { get; set; } = null!;
        public string? Discription { get; set; }
        public decimal Price { get; set; }
        public int ID_category { get; set; }
        public int Stock_quantity { get; set; }
    }

    public class CreateProductDTO
    {
        public string Title { get; set; } = null!;
        public string? Discription { get; set; }
        public decimal Price { get; set; }
        public int ID_category { get; set; }
        public int Stock_quantity { get; set; }
    }

    public class UpdateProductDTO
    {
        public string Title { get; set; } = null!;
        public string? Discription { get; set; }
        public decimal Price { get; set; }
        public int ID_category { get; set; }
        public int Stock_quantity { get; set; }
    }

    public class PatchProductDTO
    {
        public string? Title { get; set; }
        public string? Discription { get; set; }
        public decimal? Price { get; set; }
        public int? ID_category { get; set; }
        public int? Stock_quantity { get; set; }
    }
}