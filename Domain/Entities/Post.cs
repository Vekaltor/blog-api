namespace blog.Domain.Entities;

public class Post
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}