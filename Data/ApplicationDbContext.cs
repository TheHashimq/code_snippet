using Microsoft.EntityFrameworkCore;

public class SnippetDbContext : DbContext {
    public SnippetDbContext(DbContextOptions<SnippetDbContext> options)
    : base(options) {

    }
    public DbSet<Snippet> Snippets {get;set;}
     protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Snippet>()
            .HasIndex(s => s.Title)
            .IsUnique();
    }
}