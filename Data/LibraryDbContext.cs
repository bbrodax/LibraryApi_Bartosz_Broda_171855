using Microsoft.EntityFrameworkCore;
using LibraryApi.Models;
namespace LibraryApi.Data;
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options) {
 public DbSet<Author> Authors => Set<Author>(); public DbSet<Book> Books => Set<Book>(); public DbSet<Copy> Copies => Set<Copy>();
 protected override void OnModelCreating(ModelBuilder modelBuilder) {
  modelBuilder.Entity<Author>().Property(a=>a.FirstName).HasColumnName("first_name"); modelBuilder.Entity<Author>().Property(a=>a.LastName).HasColumnName("last_name");
  modelBuilder.Entity<Book>().HasOne(b=>b.Author).WithMany(a=>a.Books).HasForeignKey(b=>b.AuthorId).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Copy>().HasOne(c=>c.Book).WithMany(b=>b.Copies).HasForeignKey(c=>c.BookId).OnDelete(DeleteBehavior.Cascade);
 }
}
