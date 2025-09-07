using testi.Infra.Data.Sql.Queries.Articles.Entities;
using testi.Infra.Data.Sql.Queries.Carts.Entities;
using testi.Infra.Data.Sql.Queries.Orders.Entities;
using testi.Infra.Data.Sql.Queries.Teachers.Entities;
using testi.Infra.Data.Sql.Queries.Users.Entities;
using Microsoft.EntityFrameworkCore;
using Zamin.Infra.Data.Sql.Queries;

namespace testi.Infra.Data.Sql.Queries.Common
{
    public class QueryDbContext : BaseQueryDbContext
    {
        public QueryDbContext(DbContextOptions<QueryDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            //builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Article> Articles { get; set; }

    }
}