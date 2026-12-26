using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MonasteryRetreat.Infrastructure.Persistence;

#nullable disable

namespace MonasteryRetreat.Infrastructure.Persistence.Migrations;

/// <summary>Moves the author text of each book into an authors table.</summary>
[DbContext(typeof(MonasteryDbContext))]
[Migration("20261226190000_AddBookAuthors")]
public sealed class AddBookAuthors : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // SQLite cannot add a foreign key to a table, so books is rebuilt.
        // Category links are copied aside first so they are not lost.
        migrationBuilder.Sql("""
            CREATE TABLE authors (
                id INTEGER NOT NULL CONSTRAINT pk_authors PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL
            );
            CREATE UNIQUE INDEX ix_authors_name ON authors (name);
            INSERT INTO authors (name) SELECT DISTINCT author FROM books;

            CREATE TABLE books_new (
                id INTEGER NOT NULL CONSTRAINT pk_books PRIMARY KEY AUTOINCREMENT,
                author_id INTEGER NOT NULL,
                code TEXT NOT NULL,
                created_at TEXT NOT NULL,
                name TEXT NOT NULL,
                updated_at TEXT NOT NULL,
                CONSTRAINT fk_books_authors_author_id FOREIGN KEY (author_id) REFERENCES authors (id) ON DELETE RESTRICT
            );
            INSERT INTO books_new (id, author_id, code, created_at, name, updated_at)
            SELECT b.id, a.id, b.code, b.created_at, b.name, b.updated_at
            FROM books b JOIN authors a ON a.name = b.author;

            CREATE TABLE links_backup AS SELECT book_id, category_id FROM book_category_links;
            DROP TABLE book_category_links;
            DROP TABLE books;
            ALTER TABLE books_new RENAME TO books;
            CREATE UNIQUE INDEX ix_books_code ON books (code);
            CREATE INDEX ix_books_author_id ON books (author_id);

            CREATE TABLE book_category_links (
                book_id INTEGER NOT NULL,
                category_id INTEGER NOT NULL,
                CONSTRAINT pk_book_category_links PRIMARY KEY (book_id, category_id),
                CONSTRAINT fk_book_category_links_books_book_id FOREIGN KEY (book_id) REFERENCES books (id) ON DELETE CASCADE,
                CONSTRAINT fk_book_category_links_book_categories_category_id FOREIGN KEY (category_id) REFERENCES book_categories (id) ON DELETE RESTRICT
            );
            INSERT INTO book_category_links SELECT book_id, category_id FROM links_backup;
            DROP TABLE links_backup;
            CREATE INDEX ix_book_category_links_category_id ON book_category_links (category_id);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new System.NotSupportedException();
    }
}
