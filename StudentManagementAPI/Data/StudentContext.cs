using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class StudentContext : DbContext
    {
        public required DbSet<Student> Students { get; set; }

        public StudentContext(DbContextOptions<StudentContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Student>()
                .Property(s => s.Major)
                .HasMaxLength(100);

            var students = GenerateMockStudents();
            modelBuilder.Entity<Student>().HasData(students);
        }

        private static List<Student> GenerateMockStudents()
        {
            var vietnameseFirstNames = new[] 
            { 
                "Nguyễn", "Trần", "Phạm", "Hoàng", "Phan", 
                "Võ", "Đặng", "Bùi", "Đỗ", "Vũ",
                "Dương", "Ngoại", "Tạ", "Tô", "Lý"
            };

            var vietnameseMiddleNames = new[] 
            { 
                "Văn", "Thị", "Quốc", "Hữu", "Anh", 
                "Long", "Hà", "Minh", "Tuấn", "Lan"
            };

            var vietnameseLastNames = new[] 
            { 
                "An", "Bảo", "Chinh", "Dũng", "Em",
                "Phương", "Giang", "Hạ", "Ích", "Khoa",
                "Linh", "Mạnh", "Ngân", "Oanh", "Phong"
            };

            var majors = new[] 
            { 
                "CNTT - Công nghệ thông tin",
                "Kinh tế - Kinh tế học",
                "Ngôn ngữ Anh - Tiếng Anh",
                "Quản trị kinh doanh",
                "Kỹ thuật điện",
                "Kỹ thuật cơ khí",
                "Xây dựng",
                "Điện tử - Viễn thông"
            };

            var students = new List<Student>();

            for (int i = 1; i <= 40; i++)
            {
                var firstName = vietnameseFirstNames[i % vietnameseFirstNames.Length];
                var middleName = vietnameseMiddleNames[(i + 5) % vietnameseMiddleNames.Length];
                var lastName = vietnameseLastNames[(i + 10) % vietnameseLastNames.Length];
                var major = majors[i % majors.Length];
                
                var year = 1990 + (i % 25);
                var month = (i % 12) + 1;
                var day = (i % 28) + 1;

                students.Add(new Student
                {
                    Id = i,
                    FullName = $"{firstName} {middleName} {lastName}",
                    DateOfBirth = new DateTime(year, month, day),
                    Major = major,
                    GPA = Math.Round(2.5 + (i % 15) * 0.1, 1)
                });
            }

            return students;
        }
    }
}
