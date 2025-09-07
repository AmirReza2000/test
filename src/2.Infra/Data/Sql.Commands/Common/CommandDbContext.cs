using testi.Core.Domain.Articles.Entities;
using testi.Core.Domain.Carts.Entities;
using testi.Core.Domain.Orders.Entities;
using testi.Core.Domain.Teachers.Entities;
using testi.Core.Domain.Users.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Zamin.Infra.Data.Sql.Commands;

namespace testi.Infra.Data.Sql.Commands.Common
{
    public class CommandDbContext : BaseCommandDbContext
    {
        public CommandDbContext(DbContextOptions<CommandDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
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