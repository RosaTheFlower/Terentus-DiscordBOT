using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Terentus.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbServers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerId = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    ServerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServerUsers = table.Column<int>(type: "int", nullable: true),
                    ServerOwnerId = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    ServerSwitch = table.Column<bool>(type: "bit", nullable: false),
                    ServerRegisterTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbServers", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbServers");
        }
    }
}
