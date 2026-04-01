using Microsoft.EntityFrameworkCore.Migrations;

namespace LibraryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Book_PublicationYear",
                table: "Books",
                sql: "\"PublicationYear\" > 1000");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegistrationDate",
                table: "Borrowers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Book_PublicationYear",
                table: "Books");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RegistrationDate",
                table: "Borrowers",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");
        }
    }
}
