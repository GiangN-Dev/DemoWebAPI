using StudentManagementAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

builder.Services.AddDbContext<StudentContext>(options =>
    options.UseInMemoryDatabase("StudentManagementDB"));

// Add CORS for frontend connection
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:3001",
            "http://localhost:5173",
            "https://localhost:3000",
            "https://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()  // Cho phép mọi nguồn (Frontend nào cũng vào được)
               .AllowAnyMethod()  // Cho phép mọi lệnh (GET, POST, PUT, DELETE)
               .AllowAnyHeader(); // Cho phép mọi tiêu đề
    });
});
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hệ Thống Quản Lý Sinh Viên", // Tên to đùng ở trên cùng
        Version = "v1.0",                      // Phiên bản
        Description = "API cung cấp các chức năng thêm, sửa, xóa, tìm kiếm sinh viên cho dự án Demo.", // Mô tả ngắn
        Contact = new OpenApiContact
        {
            Name = "Scouce code github",   // Tên tác giả
            Url = new Uri("https://github.com/0023413618-cmyk") // Link Github hoặc Facebook
        }
    });
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<StudentContext>();
    // Hàm này sẽ kích hoạt việc sinh 40 sinh viên giả trong StudentContext
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.MapGet("/", async context =>
    {
        context.Response.Redirect("/swagger/index.html");
        await Task.CompletedTask;
    });
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API v1");
        c.DocumentTitle = "Tài liệu API Sinh Viên"; // Sửa tên hiển thị trên Tab trình duyệt
        c.RoutePrefix = "swagger"; // Giữ nguyên đường dẫn là /swagger
    });
}

//app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
