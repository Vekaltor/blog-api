using blog.Domain.Entities;

namespace blog.Infrastructure.Persistence.Repositories;

public class PostRepository(BlogDbContext dbContext) : EntityRepository<Post>(dbContext);