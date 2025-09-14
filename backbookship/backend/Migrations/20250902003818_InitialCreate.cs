using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CoverUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    StockCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookFormats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Format = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CoverUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StockCount = table.Column<int>(type: "int", nullable: false),
                    FileSizeMB = table.Column<int>(type: "int", nullable: true),
                    Pages = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookFormats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookFormats_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ShippingAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BillingAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    BookFormatId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_BookFormats_BookFormatId",
                        column: x => x.BookFormatId,
                        principalTable: "BookFormats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverUrl", "CreatedAt", "Description", "Path", "Rating", "StockCount", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Andy Hunt & Dave Thomas", "Programming", "https://covers.openlibrary.org/b/id/8091016-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(6474), "Classic guide for software developers covering timeless principles.", "/docs/programming/the-pragmatic-programmer", 5m, 12, "The Pragmatic Programmer", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(6499) },
                    { 2, "Robert C. Martin", "Programming", "https://covers.openlibrary.org/b/id/9642212-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9746), "A handbook of agile software craftsmanship.", "/docs/programming/clean-code", 4m, 8, "Clean Code", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9748) },
                    { 3, "James Clear", "Self-help", "https://covers.openlibrary.org/b/id/9871297-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9765), "An easy and proven way to build good habits and break bad ones.", "/docs/self-help/atomic-habits", 5m, 20, "Atomic Habits", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9765) },
                    { 4, "Yuval Noah Harari", "History", "https://covers.openlibrary.org/b/id/10595809-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9768), "An exploration of the history and impact of Homo sapiens.", "/docs/history/sapiens-a-briefhistory-of-humankind", 4m, 5, "Sapiens: A Brief History of Humankind", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9769) },
                    { 5, "George Orwell", "Fiction", "https://covers.openlibrary.org/b/id/11110286-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9771), "A dystopian novel about totalitarianism and surveillance.", "/docs/fiction/1984", 5m, 30, "1984", new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9771) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastLoginAt", "LastName", "PasswordHash", "Role", "UpdatedAt", "Username" },
                values: new object[] { 1, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(3487), "admin@bookshop.com", "Admin", true, null, "User", "$2a$11$1lpFKjkI/9T83pA8u.0DCOkrVPNWH42mNt439ro5MMc07zZQQ3aTy", 1, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(3489), "admin" });

            migrationBuilder.InsertData(
                table: "BookFormats",
                columns: new[] { "Id", "BookId", "CoverUrl", "CreatedAt", "FileSizeMB", "Format", "Language", "Pages", "Price", "StockCount", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, "https://covers.openlibrary.org/b/id/8091016-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 174, DateTimeKind.Utc).AddTicks(9169), 5, 0, "en", null, 15m, 10, new DateTime(2025, 9, 2, 0, 38, 17, 174, DateTimeKind.Utc).AddTicks(9176) },
                    { 2, 1, "https://covers.openlibrary.org/b/id/8091016-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1308), null, 2, "en", 320, 25m, 2, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1311) },
                    { 3, 2, "https://covers.openlibrary.org/b/id/9642212-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1550), 4, 0, "en", null, 12m, 6, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1550) },
                    { 4, 2, "https://covers.openlibrary.org/b/id/9642212-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1553), null, 3, "en", 464, 35m, 2, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1553) },
                    { 5, 3, "https://covers.openlibrary.org/b/id/9871297-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1555), 3, 0, "en", null, 10m, 15, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1556) },
                    { 6, 3, "https://covers.openlibrary.org/b/id/9871297-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1564), null, 1, "en", null, 20m, 5, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1564) },
                    { 7, 4, "https://covers.openlibrary.org/b/id/10595809-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1566), null, 2, "en", 512, 18m, 5, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1566) },
                    { 8, 5, "https://covers.openlibrary.org/b/id/11110286-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1568), 2, 0, "en", null, 8m, 20, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1569) },
                    { 9, 5, "https://covers.openlibrary.org/b/id/11110286-L.jpg", new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1571), null, 2, "en", 328, 15m, 10, new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1571) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookFormats_BookId",
                table: "BookFormats",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Author",
                table: "Books",
                column: "Author");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Category",
                table: "Books",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Rating",
                table: "Books",
                column: "Rating");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Title",
                table: "Books",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_BookFormatId",
                table: "OrderItems",
                column: "BookFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_BookId",
                table: "OrderItems",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookId",
                table: "Reviews",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId_BookId",
                table: "Reviews",
                columns: new[] { "UserId", "BookId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "BookFormats");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}