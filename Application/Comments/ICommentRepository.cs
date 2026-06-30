using blog.Application.Common;
using blog.Domain.Entities;

namespace blog.Application.Comments;

public interface ICommentRepository : IEntityRepository<Comment>
{
    
}