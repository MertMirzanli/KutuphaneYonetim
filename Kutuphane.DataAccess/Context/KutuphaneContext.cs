using Microsoft.EntityFrameworkCore;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Context;

public class KutuphaneContext : DbContext
{
    public DbSet<Kitap> Kitaplar => Set<Kitap>();
    public DbSet<Yazar> Yazarlar => Set<Yazar>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=kutuphane.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Kitap>()
            .HasOne(k => k.Yazar)
            .WithMany(y => y.Kitaplar)
            .HasForeignKey(k => k.YazarId)
            .OnDelete(DeleteBehavior.Restrict);

       
        modelBuilder.Entity<Kitap>()
            .HasMany(k => k.Kategoriler)
            .WithMany(c => c.Kitaplar);
    }
}
