using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kafproperties.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceFeaturesSectionTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FeaturesSectionTitle",
                table: "Services",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FeaturesSectionTitleAr",
                table: "Services",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FeaturesSectionTitle",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "FeaturesSectionTitleAr",
                table: "Services");
        }
    }
}
