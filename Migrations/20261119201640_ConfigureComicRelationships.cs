using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarvelArchive.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureComicRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComicIssues_ComicSeries_ComicSeriesId",
                table: "ComicIssues");

            migrationBuilder.DropIndex(
                name: "IX_ComicIssues_ComicSeriesId",
                table: "ComicIssues");

            migrationBuilder.DropColumn(
                name: "ComicSeriesId",
                table: "ComicIssues");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ComicSeries_SeriesId",
                table: "ComicSeries",
                column: "SeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_ComicSeries_SeriesId",
                table: "ComicSeries",
                column: "SeriesId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComicIssues_IssueId",
                table: "ComicIssues",
                column: "IssueId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComicIssues_SeriesId",
                table: "ComicIssues",
                column: "SeriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_ComicIssues_ComicSeries_SeriesId",
                table: "ComicIssues",
                column: "SeriesId",
                principalTable: "ComicSeries",
                principalColumn: "SeriesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComicIssues_ComicSeries_SeriesId",
                table: "ComicIssues");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ComicSeries_SeriesId",
                table: "ComicSeries");

            migrationBuilder.DropIndex(
                name: "IX_ComicSeries_SeriesId",
                table: "ComicSeries");

            migrationBuilder.DropIndex(
                name: "IX_ComicIssues_IssueId",
                table: "ComicIssues");

            migrationBuilder.DropIndex(
                name: "IX_ComicIssues_SeriesId",
                table: "ComicIssues");

            migrationBuilder.AddColumn<int>(
                name: "ComicSeriesId",
                table: "ComicIssues",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComicIssues_ComicSeriesId",
                table: "ComicIssues",
                column: "ComicSeriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_ComicIssues_ComicSeries_ComicSeriesId",
                table: "ComicIssues",
                column: "ComicSeriesId",
                principalTable: "ComicSeries",
                principalColumn: "Id");
        }
    }
}
