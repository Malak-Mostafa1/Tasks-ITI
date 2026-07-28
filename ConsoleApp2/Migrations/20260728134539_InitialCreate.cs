using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp2.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Credits = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GPA = table.Column<double>(type: "float", nullable: false),
                    YearOfStudy = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
    /*
   
   PART F: Migration Questions & Answers
   

   1. Tables created by the Up() method:
      - Up() created three tables: Students, Courses, and Instructors.

   2. Column types chosen by EF Core:
      - For GPA: float (EF maps C# double to SQL float).
      - For FullName: nvarchar(max) (EF default for C# string).

   3. Nullability of FullName:
      - FullName is nullable (allows NULL values).
      - We didn't add [Required] or configuration to state it's required, so EF defaults string to nullable.

   4. What Down() does:
      - Down() drops (deletes) the tables created by Up() if we ever need to undo or rollback the migration.

   5. What Add-Migration proves (Before running Update-Database):
      - It proves that Add-Migration only generates C# migration code files inside our project.
      - It does NOT touch or create the physical database in SSMS until Update-Database is executed.

   6. Differences between EF table vs Session 3 hand-built Students table:
      - Difference 1: EF used nvarchar(max) for string columns, while our hand-built table used fixed sizes like nvarchar(50).
      - Difference 2: EF automatically made 'Id' an IDENTITY (Auto-Incrementing) column by default.
   ========================================================================
*/
}
