
using Microsoft.EntityFrameworkCore;
using Share.Models;

namespace RestAPI.Data
{
    public class DbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Disciplines> Disciplines { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Rooms> Rooms { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Sectors> Sectors { get; set; }
        public DbSet<Substitution> Substitutions { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherSubjects> TeacherSubjects { get; set; }

        public DbContext(DbContextOptions<DbContext> options)
            : base(options)
        {
        }
    }
}
