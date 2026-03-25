using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AsystentDoboruPodzespołów
{
    public class AppDbContext : DbContext
    {
        public DbSet<Component> Components { get; set; }
        public DbSet<Build> Builds { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=pc_parts.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Build>()
                .HasOne(b => b.CPU)
                .WithMany()
                .HasForeignKey(b => b.CPUId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.GPU)
                .WithMany()
                .HasForeignKey(b => b.GPUId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.MOBO)
                .WithMany()
                .HasForeignKey(b => b.MOBOId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.RAM)
                .WithMany()
                .HasForeignKey(b => b.RAMId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.Cooler)
                .WithMany()
                .HasForeignKey(b => b.CoolerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.SSD)
                .WithMany()
                .HasForeignKey(b => b.SSDId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.HDD)
                .WithMany()
                .HasForeignKey(b => b.HDDId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.PSU)
                .WithMany()
                .HasForeignKey(b => b.PSUId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Build>()
                .HasOne(b => b.Case)
                .WithMany()
                .HasForeignKey(b => b.CaseId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Component>()
                .HasIndex(c => c.Category);
        }
    }
}