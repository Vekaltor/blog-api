namespace blog.Application.Posts.Dtos;

public record PostDto(int Id, string Title, string Content, DateTime CreatedAt);