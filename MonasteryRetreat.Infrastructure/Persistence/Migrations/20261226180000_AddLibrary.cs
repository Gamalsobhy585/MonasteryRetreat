using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MonasteryRetreat.Infrastructure.Persistence;

#nullable disable

namespace MonasteryRetreat.Infrastructure.Persistence.Migrations;

[DbContext(typeof(MonasteryDbContext))]
[Migration("20261226180000_AddLibrary")]
public sealed class AddLibrary : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "book_categories",
            columns: table => new
            {
                id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_book_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "books",
            columns: table => new
            {
                id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                code = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                name = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                author = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_books", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "book_category_links",
            columns: table => new
            {
                book_id = table.Column<long>(type: "INTEGER", nullable: false),
                category_id = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_book_category_links", x => new { x.book_id, x.category_id });
                table.ForeignKey(
                    name: "fk_book_category_links_books_book_id",
                    column: x => x.book_id,
                    principalTable: "books",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_book_category_links_book_categories_category_id",
                    column: x => x.category_id,
                    principalTable: "book_categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_book_categories_name",
            table: "book_categories",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_books_code",
            table: "books",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_book_category_links_category_id",
            table: "book_category_links",
            column: "category_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "book_category_links");
        migrationBuilder.DropTable(name: "books");
        migrationBuilder.DropTable(name: "book_categories");
    }
}
