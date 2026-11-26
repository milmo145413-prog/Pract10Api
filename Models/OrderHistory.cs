namespace WebApplication1.Models
{
    public class OrderHistory
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public string ActionType { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}