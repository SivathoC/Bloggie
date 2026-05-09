using Bloggie.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bloggie.Web.Data
{
    public class BloggieDBContext : DbContext
    {
        public BloggieDBContext(DbContextOptions<BloggieDBContext> options) : base(options)
        {

        }

        protected BloggieDBContext()
        {
        }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Tag> Tags { get; set; }
    }
}
