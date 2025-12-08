using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using System.ComponentModel.DataAnnotations; // Để validate dữ liệu

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")] // Chỉ định trả về JSON
    public class StudentsController : ControllerBase
    {
        private readonly StudentContext _context;

        public StudentsController(StudentContext context)
        {
            _context = context;
        }

        // Class nhập liệu (DTO)
        public class StudentInputModel
        {
            [Required(ErrorMessage = "Tên không được để trống")]
            public string? FullName { get; set; }

            public string? Major { get; set; }

            [Range(0, 10, ErrorMessage = "Điểm phải từ 0 đến 10")]
            public double Gpa { get; set; }
        }

        // 1. LẤY DANH SÁCH
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetStudents()
        {
            return Ok(_context.Students.ToList());
        }

        // 2. LẤY CHI TIẾT 1 SINH VIÊN
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Không tìm thấy sinh viên!");
            return Ok(student);
        }

        // 3. TÌM KIẾM SINH VIÊN
        [HttpGet("search")]
        public ActionResult<IEnumerable<Student>> SearchStudents([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query)) return Ok(_context.Students.ToList());

            var results = _context.Students
                .Where(s => s.FullName.Contains(query) || s.Major.Contains(query))
                .ToList();
            return Ok(results);
        }

        // 4. THÊM MỚI (Form nhập liệu)
        [HttpPost]
        public IActionResult CreateStudent([FromForm] StudentInputModel input)
        {
            if (string.IsNullOrEmpty(input.FullName)) return BadRequest("Vui lòng nhập tên!");

            var newStudent = new Student
            {
                FullName = input.FullName,
                Major = input.Major ?? "Chưa chọn ngành",
                GPA = input.Gpa,
                // Ngày sinh mặc định lấy ngày hôm nay
                DateOfBirth = DateTime.Now
            };

            _context.Students.Add(newStudent);
            _context.SaveChanges();

            return Ok(newStudent);
        }

        // 5. CẬP NHẬT (Sửa)
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromForm] StudentInputModel input)
        {
            var existingStudent = _context.Students.Find(id);
            if (existingStudent == null) return NotFound("Không tìm thấy ID: " + id);

            if (!string.IsNullOrEmpty(input.FullName)) existingStudent.FullName = input.FullName;
            if (!string.IsNullOrEmpty(input.Major)) existingStudent.Major = input.Major;
            existingStudent.GPA = input.Gpa;

            _context.SaveChanges();
            return Ok(existingStudent);
        }

        // 6. XÓA
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Không tìm thấy để xóa!");

            _context.Students.Remove(student);
            _context.SaveChanges();
            return Ok("Đã xóa thành công sinh viên ID: " + id);
        }
    }
}