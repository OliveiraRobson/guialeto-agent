using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuialetoAgent.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrlToPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "SocialPosts",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "SocialPosts");
        }
    }
}
