using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookTracker.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261218144058_AddBookEmbeddings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "EmbeddingJson",
            table: "Books",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "EmbeddingModel",
            table: "Books",
            type: "TEXT",
            maxLength: 100,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EmbeddingJson",
            table: "Books");

        migrationBuilder.DropColumn(
            name: "EmbeddingModel",
            table: "Books");
    }
}
