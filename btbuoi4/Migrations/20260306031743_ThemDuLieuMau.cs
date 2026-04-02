using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace btbuoi4.Migrations
{
    /// <inheritdoc />
    public partial class ThemDuLieuMau : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Chèn dữ liệu vào bảng Category trước (vì Book cần CategoryId)
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
            { 1, "Cuộc sống" },
            { 2, "Lập trình" },
            { 3, "Sức khỏe" }
                });

            // Chèn dữ liệu vào bảng Books
            migrationBuilder.InsertData(
                table: "Books",
                // Thêm cột "Image" vào đây
                columns: new[] { "Id", "Title", "Author", "Price", "Description", "Image", "CategoryId" },
                // Thêm giá trị cho Image (ví dụ: "default.jpg")
                values: new object[] { 1, "Học lập trình C#", "Nguyễn Văn A", 150000m, "Sách hướng dẫn C#", "sach1.jpg", 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
