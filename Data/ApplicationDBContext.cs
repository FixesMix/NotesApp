
using Microsoft.EntityFrameworkCore;
using NotesApp.Model;
using System.Reflection.Metadata;

namespace NotesApp.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) 
        {
        }

        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Journal> Journals => Set<Journal>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new UserConfiguration().Configure(modelBuilder.Entity<User>());
        }

    }
}
