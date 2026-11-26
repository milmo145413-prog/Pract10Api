namespace WebApplication1.Models
{
    public class Category
    {
        public int ID_categories { get; set; }
        public string Title { get; set; } = null!;
        public int? Parent_category_ID { get; set; }
    }
}