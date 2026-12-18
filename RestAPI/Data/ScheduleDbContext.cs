
using Microsoft.EntityFrameworkCore;
using Share.Models;

namespace RestAPI.Data
{
    public class ScheduleDbContext : DbContext
    {
        public DbSet<Disciplines> Disciplines { get; set; }
        public DbSet<Group> Group { get; set; }
        public DbSet<TypeRooms> TypeRooms { get; set; }
        public DbSet<Rooms> Rooms { get; set; }
        public DbSet<Schedule> Schedule { get; set; }
        public DbSet<ScheduleRooms> ScheduleRooms { get; set; }
        public DbSet<ScheduleTeachers> ScheduleTeachers { get; set; }
        public DbSet<Sectors> Sectors { get; set; }
        public DbSet<Substitution> Substitution { get; set; }
        public DbSet<SubstitutionRooms> SubstitutionRooms { get; set; }
        public DbSet<SubstitutionTeachers> SubstitutionTeachers { get; set; }
        public DbSet<Teacher> Teacher { get; set; }
        public DbSet<TeacherSubjects> TeacherSubjects { get; set; }
        public DbSet<Roles> Roles { get; set; }

        public ScheduleDbContext(DbContextOptions<ScheduleDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Schedule>()
                .Property(s => s.PairType)
                .HasConversion<string>();

            modelBuilder.Entity<Schedule>()
                .Property(s => s.TypeWeek)
                .HasConversion<string>();

            modelBuilder.Entity<Schedule>()
                 .Property(s => s.GroupScope)
                 .HasConversion<string>();
            
            modelBuilder.Entity<Substitution>()
                .Property(s => s.PairType)
                .HasConversion<string>();

            modelBuilder.Entity<Substitution>()
                .Property(s => s.TypeWeek)
                .HasConversion<string>();

            modelBuilder.Entity<Substitution>()
                 .Property(s => s.GroupScope)
                 .HasConversion<string>();

            modelBuilder.Entity<Sectors>()
                .Property(s => s.SectorName)
                .HasColumnName("SectorName")
                .HasMaxLength(50);
            
        }
    }
}
