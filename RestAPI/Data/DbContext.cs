using Microsoft.EntityFrameworkCore;
using Share.Models;

namespace RestAPI.Data
{
    public class DbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        DbSet<Disciplines> Disciplines { get; set; }
        DbSet<Group> Groups { get; set; }
        DbSet<Rooms> Rooms { get; set; }
        DbSet<Schedule> Schedules { get; set; }
        DbSet<Sectors> Sectors { get; set; }
        DbSet<Substitution> Substitutions { get; set; }
        DbSet<Teacher> Teachers { get; set; }
        DbSet<TeacherSubjects> TeacherSubjects { get; set; }

        public DbContext(DbContextOptions<DbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "server=127.0.0.1;uid=root;pwd=;database=StudyBD;",
                    new MySqlServerVersion(new Version(8, 0, 30))
                );
            }
        }
        }
    }
