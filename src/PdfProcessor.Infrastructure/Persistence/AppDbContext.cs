using Microsoft.EntityFrameworkCore;
using PdfProcessor.Domain.Entities;

namespace PdfProcessor.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PdfDocument> PdfDocuments => Set<PdfDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PdfDocument>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(512);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(1024);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(e => e.ExtractedText).HasColumnType("text");
            entity.Property(e => e.ErrorMessage).HasMaxLength(2048);
        });
    }
}
