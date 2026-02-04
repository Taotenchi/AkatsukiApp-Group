namespace AkatsukiApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; } // Thêm dấu ?
        public string? Password { get; set; } // Thêm dấu ?
        public string? FullName { get; set; } // Thêm dấu ?
        public int Role { get; set; }
    }
}