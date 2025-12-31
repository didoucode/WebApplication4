using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;

namespace WebApplication4.Data
{
    public class WebApplication4Context : DbContext
    {
        public WebApplication4Context (DbContextOptions<WebApplication4Context> options)
            : base(options)
        {
        }

        public DbSet<WebApplication4.Models.Product> Product { get; set; } = default!;
        public DbSet<WebApplication4.Models.Category> Categories { get; set; }

        public DbSet<WebApplication4.Models.Cart> Carts { get; set; }
        public DbSet<WebApplication4.Models.CartItem> CartItems { get; set; }
        public DbSet<WebApplication4.Models.SavedItem> SavedItems { get; set; }

    }
}
