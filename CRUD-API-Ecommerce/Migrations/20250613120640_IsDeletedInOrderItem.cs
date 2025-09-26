using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUD_API_Ecommerce.Migrations
{
    /// <inheritdoc />
    public partial class IsDeletedInOrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OrderItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OrderItems");
        }
    }
}
