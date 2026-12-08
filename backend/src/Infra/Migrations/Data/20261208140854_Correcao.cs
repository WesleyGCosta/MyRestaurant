using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations.Data
{
    /// <inheritdoc />
    public partial class Correcao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_items_product_id_product",
                table: "order_items");

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_products_id_product",
                table: "order_items",
                column: "id_product",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_items_products_id_product",
                table: "order_items");

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_product_id_product",
                table: "order_items",
                column: "id_product",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
