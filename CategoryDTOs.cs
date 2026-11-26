namespace WebApplication1.DTOs
{
    public class CategoryDTO
    {
        public int ID_categories { get; set; }
        public string Title { get; set; } = null!;
        public int? Parent_category_ID { get; set; }
    }

    public class CreateCategoryDTO
    {
        public string Title { get; set; } = null!;
        public int? Parent_category_ID { get; set; }
    }

    public class UpdateCategoryDTO
    {
        public string Title { get; set; } = null!;
        public int? Parent_category_ID { get; set; }
    }

    public class PatchCategoryDTO
    {
        public string? Title { get; set; }
        public int? Parent_category_ID { get; set; }
    }
}