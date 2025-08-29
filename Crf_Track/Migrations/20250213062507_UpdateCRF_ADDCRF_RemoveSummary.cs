using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crf_Track.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCRF_ADDCRF_RemoveSummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CRF_SUMMARY");

            migrationBuilder.RenameColumn(
                name: "emp_role",
                table: "CRF_USERLOGIN",
                newName: "EMP_ROLE");

            migrationBuilder.RenameColumn(
                name: "emp_password",
                table: "CRF_USERLOGIN",
                newName: "EMP_PASSWORD");

            migrationBuilder.RenameColumn(
                name: "emp_name",
                table: "CRF_USERLOGIN",
                newName: "EMP_NAME");

            migrationBuilder.RenameColumn(
                name: "emp_code",
                table: "CRF_USERLOGIN",
                newName: "EMP_CODE");

            migrationBuilder.AddColumn<string>(
                name: "CRF_ASSIGNEDDEV",
                table: "CRF_ADDCRF",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRF_CEOSTATUS",
                table: "CRF_ADDCRF",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRF_CTOSTATUS",
                table: "CRF_ADDCRF",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRF_DEVREPORT",
                table: "CRF_ADDCRF",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRF_DEVSTATUS",
                table: "CRF_ADDCRF",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRF_ITCSTATUS",
                table: "CRF_ADDCRF",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CRF_ASSIGNEDDEV",
                table: "CRF_ADDCRF");

            migrationBuilder.DropColumn(
                name: "CRF_CEOSTATUS",
                table: "CRF_ADDCRF");

            migrationBuilder.DropColumn(
                name: "CRF_CTOSTATUS",
                table: "CRF_ADDCRF");

            migrationBuilder.DropColumn(
                name: "CRF_DEVREPORT",
                table: "CRF_ADDCRF");

            migrationBuilder.DropColumn(
                name: "CRF_DEVSTATUS",
                table: "CRF_ADDCRF");

            migrationBuilder.DropColumn(
                name: "CRF_ITCSTATUS",
                table: "CRF_ADDCRF");

            migrationBuilder.RenameColumn(
                name: "EMP_ROLE",
                table: "CRF_USERLOGIN",
                newName: "emp_role");

            migrationBuilder.RenameColumn(
                name: "EMP_PASSWORD",
                table: "CRF_USERLOGIN",
                newName: "emp_password");

            migrationBuilder.RenameColumn(
                name: "EMP_NAME",
                table: "CRF_USERLOGIN",
                newName: "emp_name");

            migrationBuilder.RenameColumn(
                name: "EMP_CODE",
                table: "CRF_USERLOGIN",
                newName: "emp_code");

            migrationBuilder.CreateTable(
                name: "CRF_SUMMARY",
                columns: table => new
                {
                    SUMMARY_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CRF_ID = table.Column<int>(type: "int", nullable: false),
                    CRF_ASSIGNEDDEV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CRF_CEOSTATUS = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CRF_CTOSTATUS = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CRF_DEVREPORT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CRF_DEVSTATUS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CRF_ITCSTATUS = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRF_SUMMARY", x => x.SUMMARY_ID);
                    table.ForeignKey(
                        name: "FK_CRF_SUMMARY_CRF_ADDCRF_CRF_ID",
                        column: x => x.CRF_ID,
                        principalTable: "CRF_ADDCRF",
                        principalColumn: "CRF_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CRF_SUMMARY_CRF_ID",
                table: "CRF_SUMMARY",
                column: "CRF_ID");
        }
    }
}
