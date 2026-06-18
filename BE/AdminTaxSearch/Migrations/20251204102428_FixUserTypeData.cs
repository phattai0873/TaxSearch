using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminTaxSearch.Migrations
{
    /// <inheritdoc />
    public partial class FixUserTypeData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Users SET UserType = 'Personal' WHERE UserType = '' OR UserType IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
