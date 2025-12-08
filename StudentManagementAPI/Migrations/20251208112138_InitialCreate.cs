using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Major = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GPA = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "DateOfBirth", "FullName", "GPA", "Major" },
                values: new object[,]
                {
                    { 1, new DateTime(1991, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trần Hà Mạnh", 2.6000000000000001, "Kinh tế - Kinh tế học" },
                    { 2, new DateTime(1992, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phạm Minh Ngân", 2.7000000000000002, "Ngôn ngữ Anh - Tiếng Anh" },
                    { 3, new DateTime(1993, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoàng Tuấn Oanh", 2.7999999999999998, "Quản trị kinh doanh" },
                    { 4, new DateTime(1994, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phan Lan Phong", 2.8999999999999999, "Kỹ thuật điện" },
                    { 5, new DateTime(1995, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Võ Văn An", 3.0, "Kỹ thuật cơ khí" },
                    { 6, new DateTime(1996, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Thị Bảo", 3.1000000000000001, "Xây dựng" },
                    { 7, new DateTime(1997, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bùi Quốc Chinh", 3.2000000000000002, "Điện tử - Viễn thông" },
                    { 8, new DateTime(1998, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đỗ Hữu Dũng", 3.2999999999999998, "CNTT - Công nghệ thông tin" },
                    { 9, new DateTime(1999, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vũ Anh Em", 3.3999999999999999, "Kinh tế - Kinh tế học" },
                    { 10, new DateTime(2000, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dương Long Phương", 3.5, "Ngôn ngữ Anh - Tiếng Anh" },
                    { 11, new DateTime(2001, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ngoại Hà Giang", 3.6000000000000001, "Quản trị kinh doanh" },
                    { 12, new DateTime(2002, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tạ Minh Hạ", 3.7000000000000002, "Kỹ thuật điện" },
                    { 13, new DateTime(2003, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tô Tuấn Ích", 3.7999999999999998, "Kỹ thuật cơ khí" },
                    { 14, new DateTime(2004, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lý Lan Khoa", 3.8999999999999999, "Xây dựng" },
                    { 15, new DateTime(2005, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyễn Văn Linh", 2.5, "Điện tử - Viễn thông" },
                    { 16, new DateTime(2006, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trần Thị Mạnh", 2.6000000000000001, "CNTT - Công nghệ thông tin" },
                    { 17, new DateTime(2007, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phạm Quốc Ngân", 2.7000000000000002, "Kinh tế - Kinh tế học" },
                    { 18, new DateTime(2008, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoàng Hữu Oanh", 2.7999999999999998, "Ngôn ngữ Anh - Tiếng Anh" },
                    { 19, new DateTime(2009, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phan Anh Phong", 2.8999999999999999, "Quản trị kinh doanh" },
                    { 20, new DateTime(2010, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Võ Long An", 3.0, "Kỹ thuật điện" },
                    { 21, new DateTime(2011, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Hà Bảo", 3.1000000000000001, "Kỹ thuật cơ khí" },
                    { 22, new DateTime(2012, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bùi Minh Chinh", 3.2000000000000002, "Xây dựng" },
                    { 23, new DateTime(2013, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đỗ Tuấn Dũng", 3.2999999999999998, "Điện tử - Viễn thông" },
                    { 24, new DateTime(2014, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vũ Lan Em", 3.3999999999999999, "CNTT - Công nghệ thông tin" },
                    { 25, new DateTime(1990, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dương Văn Phương", 3.5, "Kinh tế - Kinh tế học" },
                    { 26, new DateTime(1991, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ngoại Thị Giang", 3.6000000000000001, "Ngôn ngữ Anh - Tiếng Anh" },
                    { 27, new DateTime(1992, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tạ Quốc Hạ", 3.7000000000000002, "Quản trị kinh doanh" },
                    { 28, new DateTime(1993, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tô Hữu Ích", 3.7999999999999998, "Kỹ thuật điện" },
                    { 29, new DateTime(1994, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lý Anh Khoa", 3.8999999999999999, "Kỹ thuật cơ khí" },
                    { 30, new DateTime(1995, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyễn Long Linh", 2.5, "Xây dựng" },
                    { 31, new DateTime(1996, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Trần Hà Mạnh", 2.6000000000000001, "Điện tử - Viễn thông" },
                    { 32, new DateTime(1997, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phạm Minh Ngân", 2.7000000000000002, "CNTT - Công nghệ thông tin" },
                    { 33, new DateTime(1998, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hoàng Tuấn Oanh", 2.7999999999999998, "Kinh tế - Kinh tế học" },
                    { 34, new DateTime(1999, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Phan Lan Phong", 2.8999999999999999, "Ngôn ngữ Anh - Tiếng Anh" },
                    { 35, new DateTime(2000, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Võ Văn An", 3.0, "Quản trị kinh doanh" },
                    { 36, new DateTime(2001, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đặng Thị Bảo", 3.1000000000000001, "Kỹ thuật điện" },
                    { 37, new DateTime(2002, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bùi Quốc Chinh", 3.2000000000000002, "Kỹ thuật cơ khí" },
                    { 38, new DateTime(2003, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đỗ Hữu Dũng", 3.2999999999999998, "Xây dựng" },
                    { 39, new DateTime(2004, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vũ Anh Em", 3.3999999999999999, "Điện tử - Viễn thông" },
                    { 40, new DateTime(2005, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dương Long Phương", 3.5, "CNTT - Công nghệ thông tin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
