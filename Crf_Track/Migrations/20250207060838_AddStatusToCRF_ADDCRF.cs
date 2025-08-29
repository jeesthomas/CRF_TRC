using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crf_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusToCRF_ADDCRF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "CRF_ADDCRF",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "CRF_ADDCRF");
        }
    }
}
