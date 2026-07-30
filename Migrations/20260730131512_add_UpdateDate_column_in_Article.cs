using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArticleSys.Migrations
{
    /// <inheritdoc />
    public partial class add_UpdateDate_column_in_Article : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdate",
                table: "Article",
                type: "SMALLDATETIME",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddCheckConstraint(
                name: "CK_LAST_UPDATE",
                table: "Article",
                sql: "[LastUpdate] >= [ReleaseDate]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_LAST_UPDATE",
                table: "Article");

            migrationBuilder.DropColumn(
                name: "LastUpdate",
                table: "Article");
        }
    }
}
