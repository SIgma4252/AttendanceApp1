using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace AttendanceApp.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        public AppDbContext() : base("DefaultConnection")
        {
            // Автоматически создаёт базу данных, если её нет
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<AppDbContext>());
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<Attendance>()
                .HasRequired(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId);

            modelBuilder.Entity<Attendance>()
                .HasRequired(a => a.Module)
                .WithMany()
                .HasForeignKey(a => a.ModuleId);

            modelBuilder.Entity<Module>()
                .HasRequired(m => m.Teacher)
                .WithMany()
                .HasForeignKey(m => m.TeacherId);
        }
    }
}