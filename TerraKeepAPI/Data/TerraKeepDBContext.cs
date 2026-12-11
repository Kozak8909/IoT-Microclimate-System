using Microsoft.EntityFrameworkCore;
using TerraKeepAPI.Models;
using TerraKeepAPI.Types;

namespace TerraKeepAPI.Data
{
    public class TerraKeepDbContext(DbContextOptions<TerraKeepDbContext> options) : DbContext(options)
    {
        public DbSet<UserModel> Users => Set<UserModel>();
        public DbSet<RefreshModel> RefreshTokens => Set<RefreshModel>();
        public DbSet<PresetModel> Presets => Set<PresetModel>();
        public DbSet<HabitatModel> Habitats => Set<HabitatModel>();
        public DbSet<AlertModel> Alerts => Set<AlertModel>();
        public DbSet<DeviceCommandLogModel> DeviceCommandLogs => Set<DeviceCommandLogModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RefreshModel>(entity =>
            {
                entity.ToTable("RefreshTokens");
                entity.HasKey(r => r.HashedRefreshToken);
                entity.Property(r => r.HashedRefreshToken).IsRequired();
                entity.Property(r => r.UserId).IsRequired();
                entity.Property(r => r.ExpiresAt).IsRequired();
                entity.HasIndex(r => r.UserId);

                entity.HasOne<UserModel>()
                      .WithMany()
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserModel>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Phone).HasMaxLength(30);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Organization).HasMaxLength(150);
                entity.Property(u => u.CreatedAt).IsRequired().HasDefaultValueSql("NOW()");

                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<PresetModel>(entity =>
            {
                entity.ToTable("Presets");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(p => p.Name).IsRequired().HasMaxLength(120);

                entity.HasIndex(p => new { p.Name, p.UserId })
                      .IsUnique()
                      .AreNullsDistinct(false);

                entity.HasOne<UserModel>()
                      .WithMany()
                      .HasForeignKey(p => p.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.OwnsOne(p => p.Conditions, conditions =>
                {
                    conditions.ToJson();
                    conditions.OwnsOne(c => c.DayTarget);
                    conditions.OwnsOne(c => c.NightTarget);
                    conditions.OwnsOne(c => c.SafetyLimits);
                });
                entity.Navigation(p => p.Conditions).IsRequired();
            });

            modelBuilder.Entity<HabitatModel>(entity =>
            {
                entity.ToTable("Habitats");
                entity.HasKey(h => h.Id);
                entity.Property(h => h.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.Property(h => h.Name).IsRequired().HasMaxLength(120);
                entity.Property(h => h.IotDeviceId).IsRequired().HasMaxLength(128);

                entity.HasIndex(h => new { h.Name, h.UserId }).IsUnique();
                entity.HasIndex(h => h.IotDeviceId).IsUnique();

                entity.HasOne<PresetModel>()
                      .WithMany()
                      .HasForeignKey(h => h.ActivePresetId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<UserModel>()
                      .WithMany()
                      .HasForeignKey(h => h.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(h => h.ConnectionStatus)
                      .IsRequired()
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .HasDefaultValue(ConnectionStatus.Offline);

                entity.OwnsOne(h => h.LatestTelemetry, lastTelemetry =>
                {
                    lastTelemetry.ToJson();
                    lastTelemetry.OwnsOne(t => t.Actuators, actuators =>
                    {
                        actuators.OwnsOne(a => a.MistNozzle);
                        actuators.OwnsOne(a => a.UvbLamp);
                        actuators.OwnsOne(a => a.ExhaustFan);
                    });
                });
            });

            modelBuilder.Entity<AlertModel>(entity =>
            {
                entity.ToTable("Alerts");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.HasIndex(a => a.HabitatId);

                entity.HasOne<HabitatModel>()
                      .WithMany()
                      .HasForeignKey(a => a.HabitatId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(a => a.Type).IsRequired().HasConversion<string>().HasMaxLength(40);
                entity.Property(a => a.Severity).IsRequired().HasConversion<string>().HasMaxLength(20);
                entity.Property(a => a.Message).IsRequired();
                entity.Property(a => a.Status)
                      .IsRequired()
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .HasDefaultValue(AlertStatus.Active);
                entity.Property(a => a.CreatedAt).IsRequired().HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<DeviceCommandLogModel>(entity =>
            {
                entity.ToTable("DeviceCommandLogs");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).HasDefaultValueSql("gen_random_uuid()");
                entity.HasIndex(c => c.HabitatId);
                entity.HasIndex(c => c.Timestamp);
                entity.HasIndex(c => c.Source);

                entity.HasOne<HabitatModel>()
                      .WithMany()
                      .HasForeignKey(c => c.HabitatId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<UserModel>()
                      .WithMany()
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(c => c.CommandName).IsRequired().HasMaxLength(80);
                entity.Property(c => c.Payload)
                      .IsRequired()
                      .HasColumnType("jsonb")
                      .HasDefaultValueSql("'{}'::jsonb");
                entity.Property(c => c.ReturnedStatus).IsRequired().HasConversion<string>().HasMaxLength(20);
                entity.Property(c => c.Timestamp).IsRequired().HasDefaultValueSql("NOW()");
            });
        }
    }
}
