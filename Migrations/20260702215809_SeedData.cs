using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RizkPlatform.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Leak repairs, pipe installations, and bathroom fixtures.", "Plumbing" },
                    { 2, "Wiring, outlet repairs, lighting installations, and safety diagnostics.", "Electrical Work" },
                    { 3, "Furniture assembly, cabinet installation, and custom woodwork.", "Carpentry & Furniture" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "FullName", "IsVerified", "Latitude", "Location", "Longitude", "Password", "Phone", "Role", "StrikesCount" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sarah Connor", false, 34.052199999999999, "Los Angeles", -118.2437, "customer123", "1111111111", "Customer", 0 },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "John Connor", false, 37.774900000000002, "San Francisco", -122.4194, "customer123", "2222222222", "Customer", 0 },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Thomas Anderson", false, 40.712800000000001, "New York", -74.006, "customer123", "3333333333", "Customer", 0 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mario Bros", true, 40.678199999999997, "Brooklyn", -73.944199999999995, "provider123", "4444444444", "Provider", 0 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola Tesla", true, 40.783099999999997, "Manhattan", -73.971199999999996, "provider123", "5555555555", "Provider", 0 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bob Builder", false, 40.728200000000001, "Queens", -73.794899999999998, "provider123", "6666666666", "Provider", 0 }
                });

            migrationBuilder.InsertData(
                table: "ProviderProfiles",
                columns: new[] { "Id", "Bio", "CategoryId", "CriminalRecord", "NationalIdCardImage", "UserId", "YearsOfExperience" },
                values: new object[,]
                {
                    { 1, "Expert plumber with 10 years experience", 1, "/uploads/providers/mock_clean.pdf", "/uploads/providers/mock_id.jpg", 4, 10 },
                    { 2, "Master electrician, high voltage specialist", 2, "/uploads/providers/mock_clean.pdf", "/uploads/providers/mock_id.jpg", 5, 15 },
                    { 3, "Professional carpentry and cleaning services", 3, "/uploads/providers/mock_clean.pdf", "/uploads/providers/mock_id.jpg", 6, 5 }
                });

            migrationBuilder.InsertData(
                table: "ServiceRequests",
                columns: new[] { "Id", "CategoryId", "CustomerId", "Description", "Image", "Latitude", "Location", "Longitude", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, 2, "Water is leaking from the sink in the master bathroom.", null, 37.774900000000002, "San Francisco", -122.4194, "Open_For_Bidding", "Urgent leak repair" },
                    { 2, 2, 1, "Kitchen outlets sparked and are not working.", null, 40.678199999999997, "Brooklyn", -73.944199999999995, "Provider_Assigned", "Short circuit repair" },
                    { 3, 3, 3, "Need help replacing drywall damaged by moisture.", null, 40.712800000000001, "New York", -74.006, "Open_For_Bidding", "Drywall installation" }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "Id", "Available_Balance", "Frozen_Balance", "UserId" },
                values: new object[,]
                {
                    { 1, 500.00m, 0.00m, 1 },
                    { 2, 150.00m, 0.00m, 2 },
                    { 3, 50.00m, 0.00m, 3 },
                    { 4, 200.00m, 0.00m, 4 },
                    { 5, 10.00m, 0.00m, 5 },
                    { 6, 0.00m, 0.00m, 6 }
                });

            migrationBuilder.InsertData(
                table: "TransactionLogs",
                columns: new[] { "Id", "Amount", "Created_At", "Type", "WalletID" },
                values: new object[,]
                {
                    { 1, 100.00m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Recharge", 1 },
                    { 2, 50.00m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Recharge", 2 },
                    { 3, 200.00m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Recharge", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProviderProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProviderProfiles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProviderProfiles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TransactionLogs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TransactionLogs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TransactionLogs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Wallets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Wallets",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Wallets",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Wallets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Wallets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Wallets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
