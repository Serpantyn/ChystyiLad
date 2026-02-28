using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChystyiLad.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDeleteTabPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Tabs_TabId",
                table: "Posts");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Tabs_TabId",
                table: "Posts",
                column: "TabId",
                principalTable: "Tabs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Tabs_TabId",
                table: "Posts");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Tabs_TabId",
                table: "Posts",
                column: "TabId",
                principalTable: "Tabs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
