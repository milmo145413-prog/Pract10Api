namespace WebApplication1.Models
{
    public class User
    {
        public int ID_users { get; set; }
        public string Usersname { get; set; } = null!;
        public string Password_hash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Role_id { get; set; }
    }
}