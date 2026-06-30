using blog.Application.Posts.Dtos;

namespace blog.Application.Posts;

public interface IPostService
{
    Task<List<PostDto>> GetAllAsync();
    Task<PostDto> GetByIdAsync(int id);
    Task<PostDto> CreateAsync(CreatePostDto dto);
    Task<PostDto> UpdateAsync(int id, UpdatePostDto dto);
    Task DeleteAsync(int id);
}