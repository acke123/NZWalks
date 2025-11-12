using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class Sendingdatafordifficultiesandregions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("30c2af32-6f2b-49ae-809d-5326e38d289d"), "Medium" },
                    { new Guid("73cf9c97-ce3f-45b3-b798-eae7f6d7a952"), "Easy" },
                    { new Guid("d72e7493-5677-4ac0-b3ce-c4967c9defd0"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("01452797-84db-43ab-9e39-54f20a87f209"), "NSN", "Nelson", "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg" },
                    { new Guid("23ba0090-c96a-4f56-886d-bbea62f84394"), "WGN", "Wellington", "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg" },
                    { new Guid("481a4f69-9e3d-40b1-9cba-fafc01b34a93"), "STL", "Southland", "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg" },
                    { new Guid("67e26be5-1d57-4a01-88b1-b7fb9204917c"), "BOP", "Bay of Plenty", "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg" },
                    { new Guid("d86c7bfd-4c0c-486a-b3c2-8a0939c3d965"), "AKL", "Auckland", "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("30c2af32-6f2b-49ae-809d-5326e38d289d"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("73cf9c97-ce3f-45b3-b798-eae7f6d7a952"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("d72e7493-5677-4ac0-b3ce-c4967c9defd0"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("01452797-84db-43ab-9e39-54f20a87f209"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("23ba0090-c96a-4f56-886d-bbea62f84394"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("481a4f69-9e3d-40b1-9cba-fafc01b34a93"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("67e26be5-1d57-4a01-88b1-b7fb9204917c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d86c7bfd-4c0c-486a-b3c2-8a0939c3d965"));
        }
    }
}
