using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _2143PERANDOSCRUOPERATION3.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "2143PERANDOSCOURSE",
                columns: table => new
                {
                    COURSEID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_2143PERANDOSCOURSE", x => x.COURSEID);
                });

            migrationBuilder.CreateTable(
                name: "2143PERANDOSUSER",
                columns: table => new
                {
                    USERID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MNAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PASSWORD = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_2143PERANDOSUSER", x => x.USERID);
                });

            migrationBuilder.CreateTable(
                name: "2143PERANDOSSTUDENT",
                columns: table => new
                {
                    STUDENTID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MNAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BDAY = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GENDER = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    COURSEID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_2143PERANDOSSTUDENT", x => x.STUDENTID);
                    table.ForeignKey(
                        name: "FK_2143PERANDOSSTUDENT_2143PERANDOSCOURSE_COURSEID",
                        column: x => x.COURSEID,
                        principalTable: "2143PERANDOSCOURSE",
                        principalColumn: "COURSEID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_2143PERANDOSSTUDENT_COURSEID",
                table: "2143PERANDOSSTUDENT",
                column: "COURSEID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "2143PERANDOSSTUDENT");

            migrationBuilder.DropTable(
                name: "2143PERANDOSUSER");

            migrationBuilder.DropTable(
                name: "2143PERANDOSCOURSE");
        }
    }
}
