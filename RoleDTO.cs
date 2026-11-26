namespace WebApplication1.DTOs
{
    public class RoleDTO
    {
        public int ID_roles { get; set; }
        public string Title { get; set; } = null!;
    }

    public class CreateRoleDTO
    {
        public string Title { get; set; } = null!;
    }

    public class UpdateRoleDTO
    {
        public string Title { get; set; } = null!;
    }

    public class PatchRoleDTO
    {
        public string? Title { get; set; }
    }
}