using System;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(PersistenceDbContext))]
    [Migration("20261201120000_MaskOrderCardNumbers")]
    public partial class MaskOrderCardNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "card_number",
                table: "orders",
                type: "character varying(19)",
                maxLength: 19,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.Sql(
                """
                UPDATE orders
                SET card_number = '**** **** **** ' || right(card_number, 4)
                WHERE card_number ~ '^[0-9]{16}$';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Masked card numbers cannot be restored to their original form.
            migrationBuilder.AlterColumn<string>(
                name: "card_number",
                table: "orders",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(19)",
                oldMaxLength: 19,
                oldNullable: true);
        }
    }
}