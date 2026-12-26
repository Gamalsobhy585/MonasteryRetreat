using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MonasteryRetreat.Infrastructure.Persistence;

#nullable disable

namespace MonasteryRetreat.Infrastructure.Persistence.Migrations;

[DbContext(typeof(MonasteryDbContext))]
[Migration("20261226200000_AddBookLoans")]
public sealed class AddBookLoans : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "book_loans",
            columns: table => new
            {
                id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                book_id = table.Column<long>(type: "INTEGER", nullable: false),
                guest_id = table.Column<long>(type: "INTEGER", nullable: false),
                borrowed_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                returned_at = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_book_loans", x => x.id);
                table.ForeignKey(
                    name: "fk_book_loans_books_book_id",
                    column: x => x.book_id,
                    principalTable: "books",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_book_loans_guests_guest_id",
                    column: x => x.guest_id,
                    principalTable: "guests",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_book_loans_book_id",
            table: "book_loans",
            column: "book_id",
            unique: true,
            filter: "returned_at IS NULL");

        migrationBuilder.CreateIndex(
            name: "ix_book_loans_guest_id",
            table: "book_loans",
            column: "guest_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "book_loans");
    }
}
