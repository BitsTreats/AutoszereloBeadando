using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoszereloFeketeAkosApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    ClientNum = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Address = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.ClientNum);
                });

            migrationBuilder.CreateTable(
                name: "JobList",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ClientNum = table.Column<Guid>(type: "TEXT", nullable: false),
                    VehicleLicensePlate = table.Column<string>(type: "TEXT", nullable: false),
                    VehicleManufacturingYear = table.Column<int>(type: "INTEGER", nullable: false),
                    JobCategory = table.Column<int>(type: "INTEGER", nullable: false),
                    ShortDamageDesc = table.Column<string>(type: "TEXT", nullable: false),
                    DamageSeverity = table.Column<int>(type: "INTEGER", nullable: false),
                    JobState = table.Column<int>(type: "INTEGER", nullable: false),
                    JobLog = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobList", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobList_Clients_ClientNum",
                        column: x => x.ClientNum,
                        principalTable: "Clients",
                        principalColumn: "ClientNum",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobList_ClientNum",
                table: "JobList",
                column: "ClientNum");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobList");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
