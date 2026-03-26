namespace SystemAuth.Models
    
{
    public class User {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public User() {
            CreatedAt = DateTime.Now;
            IsActive = true;
        }
    }
}