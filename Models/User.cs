public class User
{
        public int Id { get; set; }
        public string GuestId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public bool IsAnonymous { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<Post> Posts { get; set; } = new List<Post>();
}