using Microsoft.EntityFrameworkCore;
using MembershipXXI.Models;

namespace MembershipXXI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Film> Films => Set<Film>();
    public DbSet<Bioskop> Bioskops => Set<Bioskop>();
    public DbSet<Transaksi> Transaksis => Set<Transaksi>();
    public DbSet<Reward> Rewards => Set<Reward>();
    public DbSet<Penukaran> Penukarans => Set<Penukaran>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasIndex(m => m.CardNumber).IsUnique();
            e.HasIndex(m => m.Email).IsUnique();
            e.Property(m => m.CardNumber).HasMaxLength(16).IsRequired();
            e.Property(m => m.FullName).HasMaxLength(120).IsRequired();
            e.Property(m => m.Email).HasMaxLength(150).IsRequired();
            e.Property(m => m.Phone).HasMaxLength(20).IsRequired();
            e.Property(m => m.Tier).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Film>(e =>
        {
            e.HasKey(f => f.Id);
            e.Property(f => f.Title).HasMaxLength(150).IsRequired();
            e.Property(f => f.Genre).HasMaxLength(60).IsRequired();
            e.Property(f => f.Rating).HasConversion<string>().HasMaxLength(10);
            e.Property(f => f.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Bioskop>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Name).HasMaxLength(100).IsRequired();
            e.Property(b => b.City).HasMaxLength(60).IsRequired();
            e.Property(b => b.Address).HasMaxLength(250).IsRequired();
        });

        modelBuilder.Entity<Reward>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Name).HasMaxLength(100).IsRequired();
            e.Property(r => r.Description).HasMaxLength(250);
        });

        // Riwayat transaksi ikut terhapus bila member dihapus (sama seperti peringatan
        // di halaman Hapus member). Film, bioskop, dan reward yang sudah dipakai
        // TIDAK boleh dihapus (Restrict) supaya riwayat tetap utuh.
        modelBuilder.Entity<Transaksi>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasOne(t => t.Member).WithMany().HasForeignKey(t => t.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.Film).WithMany().HasForeignKey(t => t.FilmId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.Bioskop).WithMany().HasForeignKey(t => t.BioskopId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Penukaran>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasOne(p => p.Member).WithMany().HasForeignKey(p => p.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Reward).WithMany().HasForeignKey(p => p.RewardId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
