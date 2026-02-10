using System.Reflection.Emit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WellnessTracer.Domain.Entites;
using WellnessTracer.Infrastructure.Persistence;

namespace WellnessTracer.Infrastructure.Persistence
{


    public static class UtcDateAnnotation
    {
        private const string IsUtcAnnotation = "IsUtc";
        private static readonly ValueConverter<DateTime, DateTime> UtcConverter = 
        new ValueConverter<DateTime, DateTime>
        (v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v,DateTimeKind.Utc),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

         private static readonly ValueConverter<DateTime?, DateTime?> UtcNullableConverter =
        new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

            public static PropertyBuilder<TProperty> IsUtc<TProperty>(
            this PropertyBuilder<TProperty> builder, bool isUtc = true) =>
            builder.HasAnnotation(IsUtcAnnotation, isUtc);

            public static bool IsUtc(this IMutableProperty property) =>
            ((bool?)property.FindAnnotation(IsUtcAnnotation)?.Value) ?? true;

        public static void ApplUtcDateTimeConverter(this ModelBuilder builder)
        {
            
            foreach(var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (!property.IsUtc())
                    {
                        continue;
                    }
                    if (property.ClrType == typeof(DateTime))
                    {
                        property.SetValueConverter(UtcConverter);
                    }
                    if (property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(UtcNullableConverter);
                    }
                    }
                }
            }
        }
            

            

        

       


    }
    
    public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {




        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        // Comes from IdentityDbContext
        public override DbSet<User> Users { get; set; } = null!;
        public DbSet<WaterIntake> WaterIntakes { get; set; } = null!;
        public DbSet<Exercise> Exercises { get; set; } = null!;
        public DbSet<Sleep> SleepRecords { get; set; } = null!;
        public DbSet<MoodEntry> MoodEntries { get; set; } = null!;
        public DbSet<Medication> Medications { get; set; } = null!;
        public DbSet<Goal> Goals { get; set; } = null!;
        public DbSet<Reminder> Reminders { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Create the Identity schema
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplUtcDateTimeConverter();

           // Move Idedentity tables to "Identity" schema
           modelBuilder.Entity<User>().ToTable("users", "public");
           modelBuilder.Entity<IdentityRole<Guid>>().ToTable("roles", "identity");
           modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles", "identity");
           modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims", "identity");
           modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins", "identity");
           modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens", "identity");
           modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims", "identity");

            // ------------ Naming Tables ------------
           modelBuilder.Entity<WaterIntake>().ToTable("water_intakes");
           modelBuilder.Entity<Exercise>().ToTable("exercises");
           modelBuilder.Entity<Sleep>().ToTable("sleep_records");
           modelBuilder.Entity<MoodEntry>().ToTable("mood_entries");
           modelBuilder.Entity<Medication>().ToTable("medications");
           modelBuilder.Entity<Goal>().ToTable("goals");
           modelBuilder.Entity<Reminder>().ToTable("reminders");
            
            
            // --------- Relationship Configurations ---------
                // One to Many
        modelBuilder.Entity<WaterIntake>()
            .HasOne(w => w.User)
            .WithMany(u => u.WaterIntakes)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Exercise>()
            .HasOne(s => s.User)
            .WithMany(u => u.Exercises)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Sleep>()
            .HasOne(s => s.User)
            .WithMany(u => u.SleepRecords)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MoodEntry>()
            .HasOne(m => m.User)
            .WithMany(u => u.MoodEntries)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Medication>()
            .HasOne(m => m.User)            
            .WithMany(u => u.Medications)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Goal>()
            .HasOne(g => g.User)
            .WithMany(u => u.Goals)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<Reminder>()
            .HasOne(r => r.User)
            .WithMany(u => u.Reminders)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Reminder>()
            .HasOne(r => r.Medication)
            .WithMany()
            .HasForeignKey(r => r.MedicationId)
            .OnDelete(DeleteBehavior.SetNull);        


        modelBuilder.Entity<WaterIntake>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<WaterIntake>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<Exercise>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<Sleep>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<MoodEntry>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<Medication>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<Goal>()
            .HasIndex(w => w.UserId);

        modelBuilder.Entity<Reminder>()
            .HasIndex(w => w.UserId);
        
         modelBuilder.Entity<WaterIntake>()
            .HasIndex(w => w.ConsumedAt);

        modelBuilder.Entity<Exercise>()
            .HasIndex(e => e.PerformAt);

        modelBuilder.Entity<Sleep>()
            .HasIndex(s => s.BedTime);

        modelBuilder.Entity<MoodEntry>()
            .HasIndex(m => m.RecordedAt);

        //For Active Records.
        modelBuilder.Entity<Reminder>()
            .HasIndex(r => new { r.IsActive, r.NextNotificationAt });
        
         modelBuilder.Entity<User>()
            .Property(u => u.Height)
            .HasPrecision(5, 2);  

        modelBuilder.Entity<User>()
            .Property(u => u.Weight)
            .HasPrecision(5, 2);  

        modelBuilder.Entity<Exercise>()
            .Property(e => e.DistanceInKilometers)
            .HasPrecision(6, 2);  

        modelBuilder.Entity<Goal>()
            .Property(g => g.TargetValue)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Goal>()
            .Property(g => g.CurrentProgress)
            .HasPrecision(10, 2);


            // Default Values.
          modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasDefaultValueSql("NOW() AT TIME ZONE 'UTC'");

        modelBuilder.Entity<User>()
            .Property(u => u.IsActive)
            .HasDefaultValue(true);


        // Soft Delete Filter (Global Query Filter)
        modelBuilder.Entity<WaterIntake>()
            .HasQueryFilter(w => !w.IsDeleted);

        modelBuilder.Entity<Exercise>()
            .HasQueryFilter(e => !e.IsDeleted);

        modelBuilder.Entity<Sleep>()
            .HasQueryFilter(s => !s.IsDeleted);

        modelBuilder.Entity<MoodEntry>()
            .HasQueryFilter(m => !m.IsDeleted);

        modelBuilder.Entity<Medication>()
            .HasQueryFilter(m => !m.IsDeleted);

        modelBuilder.Entity<Goal>()
            .HasQueryFilter(g => !g.IsDeleted);

        modelBuilder.Entity<Reminder>()
            .HasQueryFilter(r => !r.IsDeleted);
    } 
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added ||
                            e.State== EntityState.Modified||
                            e.State == EntityState.Deleted);
        
            foreach(var entry in entries)
            {
            if(entry.Entity is WellnessTracer.Domain.Common.BaseEntity baseEntity)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        baseEntity.CreatedAt = DateTime.UtcNow;
                        baseEntity.IsDeleted = false;
                        break;
                    case EntityState.Modified:
                        baseEntity.UpdatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.State = EntityState.Modified;
                        baseEntity.IsDeleted = true;
                        baseEntity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }   
            }
            return await base.SaveChangesAsync(cancellationToken);
         }    
 
    }
