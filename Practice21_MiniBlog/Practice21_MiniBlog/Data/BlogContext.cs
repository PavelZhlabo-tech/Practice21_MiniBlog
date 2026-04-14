using Microsoft.EntityFrameworkCore;
using Practice21_MiniBlog.Models;

namespace Practice21_MiniBlog.Data
{
    public class BlogContext : DbContext
    {
        public BlogContext(DbContextOptions<BlogContext> options)
            : base(options) { }

        public DbSet<Post> Posts { get; set; }
    }
}
