using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentService.Migrations
{
    /// <inheritdoc />
    public partial class RenameProcessedMessageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ProcessedMessage",
                table: "ProcessedMessage");

            migrationBuilder.RenameTable(
                name: "ProcessedMessage",
                newName: "ProcessedMessages");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessedMessage_EventId",
                table: "ProcessedMessages",
                newName: "IX_ProcessedMessages_EventId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProcessedMessages",
                table: "ProcessedMessages",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ProcessedMessages",
                table: "ProcessedMessages");

            migrationBuilder.RenameTable(
                name: "ProcessedMessages",
                newName: "ProcessedMessage");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessedMessages_EventId",
                table: "ProcessedMessage",
                newName: "IX_ProcessedMessage_EventId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProcessedMessage",
                table: "ProcessedMessage",
                column: "Id");
        }
    }
}
