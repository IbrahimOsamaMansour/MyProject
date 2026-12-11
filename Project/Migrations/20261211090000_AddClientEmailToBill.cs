using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Project.Models;

#nullable disable

namespace Project.Migrations
{
    [DbContext(typeof(ElQasrDbContext))]
    [Migration("20261211090000_AddClientEmailToBill")]
    public partial class AddClientEmailToBill : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Client_Email",
                table: "Bill",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Client_Email",
                table: "Bill");
        }
    }
}
