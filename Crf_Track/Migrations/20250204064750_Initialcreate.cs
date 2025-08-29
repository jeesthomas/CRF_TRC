using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crf_Track.Migrations
{
    /// <inheritdoc />
    public partial class Initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CRF_ADDCRF",
                columns: table => new
                {
                    CRF_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CRF_NAME = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CRF_DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CRF_REQUESTED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CRF_TARGET_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CRF_LASTDATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DEPARTMENT = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRF_ADDCRF", x => x.CRF_ID);
                });

            migrationBuilder.CreateTable(
                name: "CRF_USERLOGIN",
                columns: table => new
                {
                    emp_code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    emp_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    emp_role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    emp_password = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRF_USERLOGIN", x => x.emp_code);
                });

            migrationBuilder.CreateTable(
                name: "CRF_SUMMARY",
                columns: table => new
                {
                    SUMMARY_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CRF_ID = table.Column<int>(type: "int", nullable: false),
                    CRF_ITCSTATUS = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CRF_CTOSTATUS = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CRF_CEOSTATUS = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CRF_ASSIGNEDDEV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CRF_DEVSTATUS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CRF_DEVREPORT = table.Column<string>(type: "nvarchar(max)", nullable: true)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CRF_SUMMARY");

            migrationBuilder.DropTable(
                name: "CRF_USERLOGIN");

            migrationBuilder.DropTable(
                name: "CRF_ADDCRF");
        }
    }
}
