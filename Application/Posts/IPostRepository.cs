using blog.Application.Common;
using blog.Domain.Entities;

namespace blog.Application.Posts;

public interface IPostRepository : IEntityRepository<Post>
{
    
}