using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResturantProject.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Createdat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    TableNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_Reservations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Createdat", "Email", "Password", "Phone", "UserName" },
                values: new object[] { 1, new DateTime(2025, 9, 12, 12, 42, 1, 951, DateTimeKind.Utc).AddTicks(109), "faten@gmail.com", null, null, "Faten" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Createdat", "Email", "Password", "Phone", "UserName" },
                values: new object[] { 2, new DateTime(2025, 9, 12, 12, 42, 1, 951, DateTimeKind.Utc).AddTicks(112), "Layan@gmail.com", null, null, "Layan" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Createdat", "Email", "Password", "Phone", "UserName" },
                values: new object[] { 3, new DateTime(2025, 9, 12, 12, 42, 1, 951, DateTimeKind.Utc).AddTicks(113), "reem@gmail.com", null, null, "Reem" });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "ReservationId", "NumberOfGuests", "ReservationDate", "Status", "TableNumber", "UserId" },
                values: new object[] { 1, 4, new DateTime(2025, 9, 13, 15, 42, 1, 951, DateTimeKind.Local).AddTicks(236), "Confirmed", 5, 1 });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "ReservationId", "NumberOfGuests", "ReservationDate", "Status", "TableNumber", "UserId" },
                values: new object[] { 2, 2, new DateTime(2025, 9, 14, 15, 42, 1, 951, DateTimeKind.Local).AddTicks(288), "Pending", 3, 2 });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "ReservationId", "NumberOfGuests", "ReservationDate", "Status", "TableNumber", "UserId" },
                values: new object[] { 3, 6, new DateTime(2025, 9, 15, 15, 42, 1, 951, DateTimeKind.Local).AddTicks(291), "Cancelled", 8, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId",
                table: "Reservations",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
