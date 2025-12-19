using System;
using Microsoft.EntityFrameworkCore;

namespace Monolith.Src.DataAccess.ApplicationContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}