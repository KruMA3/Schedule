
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
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Sectors> Sectors { get; set; }
        public DbSet<Substitution> Substitutions { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherSubjects> TeacherSubjects { get; set; }

        public ScheduleDbContext(DbContextOptions<ScheduleDbContext> options)
            : base(options)
        {
        }
    }
}
