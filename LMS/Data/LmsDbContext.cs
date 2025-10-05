using LMS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Data
{
    public class LmsDbContext : DbContext
    {
        private readonly DbContextOptions<LmsDbContext> options;

        public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options)
        {
            this.options = options;
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<UnitContent> UnitContents { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<Certificate> Certificates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Role
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Instructor"},
                new Role { RoleId = 3, RoleName = "Learner" }
                );

            // User    (One-to-Many: One Role has many Users)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course        (One-to-Many: One Instructor (User) can teach many Courses)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(u => u.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unit         One-to-Many: One Course has many Units
            modelBuilder.Entity<Unit>()
                .HasOne(u => u.Course)
                .WithMany(c => c.Units)
                .HasForeignKey(u => u.CourseId);

            // Unit Content   (One-to-Many: One Unit has many UnitContents)
            modelBuilder.Entity<UnitContent>()
                .HasOne(c => c.Unit)
                .WithMany(u => u.Contents)
                .HasForeignKey(c => c.UnitId);

            // Enrollment    (One-to-Many: One User can have many Enrollments)
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            // Quiz One-to-Many: One Course can have many Enrollments
            modelBuilder.Entity<Quiz>()
                .HasOne(q => q.Unit)
                .WithMany(u => u.Quizzes)
                .HasForeignKey(q => q.UnitId);

            // Question   (One-to-Many: One Quiz has many Questions)
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Quiz)
                .WithMany(z => z.Questions)
                .HasForeignKey(q => q.QuizId);

            // Result
            modelBuilder.Entity<Result>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Result>()
                .HasOne(r => r.Quiz)
                .WithMany()
                .HasForeignKey(r => r.QuizId);

            // Certificate
            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId);

            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.Course)
                .WithMany()
                .HasForeignKey(c => c.CourseId);
        }
    }
}
