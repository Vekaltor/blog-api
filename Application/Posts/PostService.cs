using blog.Application.Posts.Dtos;
using blog.Domain.Entities;

namespace blog.Application.Posts;

public class PostService(IPostRepository postRepository) : IPostService
{
    public async Task<List<PostDto>> GetAllAsync()
    {
        var posts = await postRepository.GetAllAsync();
        return posts.Select(ToDto).ToList();
    }

    public async Task<PostDto> GetByIdAsync(int id)
    {
        var post = await postRepository.GetByIdAsync(id);
        return post is null ? throw new NullReferenceException("Post not found") : ToDto(post);
    }

    public async Task<PostDto> CreateAsync(CreatePostDto dto)
    {
        var post = new Post()
        {
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow
        };
        await postRepository.AddAsync(post);
        return ToDto(post);
    }

    public async Task<PostDto> UpdateAsync(int id, UpdatePostDto dto)
    {
        var post = await postRepository.GetByIdAsync(id);
        if (post is null) throw new NullReferenceException("Post not found");

        post.Title = dto.Title;
        post.Content = dto.Content;

        await postRepository.UpdateAsync(post);
        return ToDto(post);
    }

    public async Task DeleteAsync(int id)
    {
        var post = await postRepository.GetByIdAsync(id);
        if (post is null) throw new NullReferenceException("Post not found");

        await postRepository.DeleteAsync(post);
    }

    private static PostDto ToDto(Post post) => new PostDto(post.Id, post.Title, post.Content, post.CreatedAt);
}