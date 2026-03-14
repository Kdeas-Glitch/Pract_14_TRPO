using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract_12.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }

        public DbSet<InterestGroup> InterestGroups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=Demin_04_Fixed;User Id = student_04; Password = student_04;TrustServerCertificate = True; ");
            //optionsBuilder.UseSqlServer("Server = localhost; Database = Demin_04; Trusted_Connection = True; User Id = student_04; Password = student_04;TrustServerCertificate = True; ");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(s => s.UserProfile)
                .WithOne(ps => ps.User)
                .HasForeignKey<UserProfile>(ps => ps.UserId);

            modelBuilder.Entity<Role>()
                .HasMany(g => g.User)
                .WithOne(s => s.Role)
                .HasForeignKey(s => s.RoleId);

            modelBuilder.Entity<UserInterestGroup>()
               .HasKey(ui => new { ui.UserId, ui.InterestGroupId });

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(ui => ui.User)
                .WithMany(u => u.UserInterestGroups)
                .HasForeignKey(ui => ui.UserId);

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(ui => ui.InterestGroup)
                .WithMany(i => i.UserInterestGroups)
                .HasForeignKey(ui => ui.InterestGroupId);
        }

    }
    }
