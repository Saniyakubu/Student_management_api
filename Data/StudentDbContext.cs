using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Model;

namespace StudentManagementApi.Data
{
    public class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
    {
        //public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options) { }
        public DbSet<StudentModel> Students { set; get; }
        public DbSet<DepartmentModel> Departments { set; get; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentModel>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DepartmentModel>().HasData(
                new DepartmentModel { Id = "dept-cs", Name = "Computer Science", Description = "test" },
                new DepartmentModel { Id = "dept-eng", Name = "Engineering",  Description = "test" }
            );

            modelBuilder.Entity<StudentModel>().HasData(
                new StudentModel
                {
                    Id = "stu-1",
                    FirstName = "Amina",
                    LastName = "Bello",
                    Email = "amina@example.com",
                    PhoneNumber = "08011111111",
                    DateOfBirth = new DateOnly(2001, 5, 14),
                    RegistrationDate = new DateOnly(2024, 9, 1),
                    DepartmentId = "dept-cs"
                },
                new StudentModel
                {
                    Id = "stu-2",
                    FirstName = "Chidi",
                    LastName = "Okafor",
                    Email = "chidi@example.com",
                    PhoneNumber = "08022222222",
                    DateOfBirth = new DateOnly(2002, 2, 3),
                    RegistrationDate = new DateOnly(2024, 9, 1),
                    DepartmentId = "dept-eng"
                }
            );
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<StudentModel>()
        //        .HasOne(s => s.Department)
        //        .WithMany(d => d.Students)
        //        .OnDelete(DeleteBehavior.Restrict);
        //}

    }
}
