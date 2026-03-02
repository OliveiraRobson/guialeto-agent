using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuialetoAgent.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAgentMetadataToPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AgentReasoning",
                table: "SocialPosts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AgentSessionId",
                table: "SocialPosts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostType",
                table: "SocialPosts",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgentReasoning",
                table: "SocialPosts");

            migrationBuilder.DropColumn(
                name: "AgentSessionId",
                table: "SocialPosts");

            migrationBuilder.DropColumn(
                name: "PostType",
                table: "SocialPosts");
        }
    }
}
