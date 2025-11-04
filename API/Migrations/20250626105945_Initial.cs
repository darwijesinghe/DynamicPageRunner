using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DynamicPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HtmlCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ControllerCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "DynamicPages",
                columns: new[] { "Id", "ControllerCode", "CreatedAt", "HtmlCode", "Slug" },
                values: new object[] { 1, "\r\n                    public class MyPageController {\r\n                        public object Get(AppDbContext db) {\r\n                            return new { Name = \"\", Result = (string)null };\r\n                        }\r\n                        public object Post(AppDbContext db, Dictionary<string, string> form) {\r\n                            var name = form[\"Name\"];\r\n                            db.Users.Add(new User { Name = name });\r\n                            db.SaveChanges();\r\n                            return new { Name = \"\", Result = $\"Saved {name}\" };\r\n                        }\r\n                    }\r\n                ", new DateTime(2025, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "\r\n                    @model dynamic\r\n                    <form method='post'>\r\n                        <input name='Name' value='@Model.Name' />\r\n                        <button type='submit'>Submit</button>\r\n                    </form>\r\n                    @if (Model.Result != null) {\r\n                        <p>@Model.Result</p>\r\n                    }\r\n                ", "contact-form" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Seeded User" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DynamicPages");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
