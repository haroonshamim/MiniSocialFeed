public class Post

{
    public int Id{get;set;}
    public int UserId{get;set;}
    public string Content{get;set;}=string.Empty;
    public int Likes{get;set;}=0;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;

    // Navigation property
    public User User { get; set; } = null!;
}