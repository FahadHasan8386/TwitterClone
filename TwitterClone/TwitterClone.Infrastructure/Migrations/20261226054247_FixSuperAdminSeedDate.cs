using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixSuperAdminSeedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 12, 4, 37, 29, 126, DateTimeKind.Utc).AddTicks(2635));
        }
    }
}
