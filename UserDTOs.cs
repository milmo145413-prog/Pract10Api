namespace WebApplication1.DTOs
{
    public class UserDTO
    {
        public int ID_users { get; set; }
        public string Usersname { get; set; } = null!;
        public string Password_hash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Role_id { get; set; }
    }

    public class CreateUserDTO
    {
        public string Usersname { get; set; } = null!;
        public string Password_hash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Role_id { get; set; }
    }

    public class UpdateUserDTO
    {
        public string Usersname { get; set; } = null!;
        public string Password_hash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Role_id { get; set; }
    }

    public class PatchUserDTO
    {
        public string? Usersname { get; set; }
        public string? Password_hash { get; set; }
        public string? Email { get; set; }
        public int? Role_id { get; set; }
    }
}