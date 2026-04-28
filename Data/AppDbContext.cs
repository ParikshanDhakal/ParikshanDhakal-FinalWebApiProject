using Microsoft.EntityFrameworkCore;
using FinalWebApi.Models;

namespace FinalWebApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<StudentInfo> StudentInfos { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
    }
}