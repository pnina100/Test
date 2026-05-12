using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PeopleApi.Migrations
{
    /// <inheritdoc />
    public partial class SplitFullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "People",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "People",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
                 UPDATE People
                 SET 
                     FirstName = CASE 
                         WHEN CHARINDEX(' ', FullName) > 0 
                         THEN LEFT(FullName, CHARINDEX(' ', FullName) - 1)
                         ELSE FullName
                     END,
                     LastName = CASE 
                         WHEN CHARINDEX(' ', FullName) > 0 
                         THEN LTRIM(SUBSTRING(FullName, CHARINDEX(' ', FullName) + 1, LEN(FullName)))
                         ELSE ''
                     END
                 ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "People");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "People");
        }
    }
}
