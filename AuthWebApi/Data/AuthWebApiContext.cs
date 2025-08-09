using AuthWebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthWebApi.Data
{
    public class AuthWebApiContext : DbContext
    {
        public AuthWebApiContext(DbContextOptions<AuthWebApiContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

    }
}
