using blog.Domain.Entities;

namespace blog.Infrastructure.Persistence.Repositories;

public class CommentRepository(BlogDbContext dbContext) : EntityRepository<Comment>(dbContext);