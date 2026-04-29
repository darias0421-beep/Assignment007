using Microsoft.EntityFrameworkCore;
using Assignment007.Models;
namespace Assignment007.Data
{
    public class UserDbContext: DbContext
    {
        public UserDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<UserModel> Users { get; set; }
        public DbSet<DeletedUser> DeletedUsers { get; set; }

    }
}
