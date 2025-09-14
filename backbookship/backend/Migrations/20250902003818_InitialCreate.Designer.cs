using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using backend.Data;

#nullable disable

namespace backend.Migrations
{
    [DbContext(typeof(BookShopDbContext))]
    [Migration("20250902003818_InitialCreate")]
    partial class InitialCreate
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("backend.Models.Book", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Author")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Category")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("CoverUrl")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<string>("Path")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<decimal>("Rating")
                        .HasPrecision(3, 2)
                        .HasColumnType("decimal(3,2)");

                    b.Property<int>("StockCount")
                        .HasColumnType("int");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("Author");

                    b.HasIndex("Category");

                    b.HasIndex("Rating");

                    b.HasIndex("Title");

                    b.ToTable("Books");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Author = "Andy Hunt & Dave Thomas",
                            Category = "Programming",
                            CoverUrl = "https://covers.openlibrary.org/b/id/8091016-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(6474),
                            Description = "Classic guide for software developers covering timeless principles.",
                            Path = "/docs/programming/the-pragmatic-programmer",
                            Rating = 5m,
                            StockCount = 12,
                            Title = "The Pragmatic Programmer",
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(6499)
                        },
                        new
                        {
                            Id = 2,
                            Author = "Robert C. Martin",
                            Category = "Programming",
                            CoverUrl = "https://covers.openlibrary.org/b/id/9642212-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9746),
                            Description = "A handbook of agile software craftsmanship.",
                            Path = "/docs/programming/clean-code",
                            Rating = 4m,
                            StockCount = 8,
                            Title = "Clean Code",
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9748)
                        },
                        new
                        {
                            Id = 3,
                            Author = "James Clear",
                            Category = "Self-help",
                            CoverUrl = "https://covers.openlibrary.org/b/id/9871297-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9765),
                            Description = "An easy and proven way to build good habits and break bad ones.",
                            Path = "/docs/self-help/atomic-habits",
                            Rating = 5m,
                            StockCount = 20,
                            Title = "Atomic Habits",
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9765)
                        },
                        new
                        {
                            Id = 4,
                            Author = "Yuval Noah Harari",
                            Category = "History",
                            CoverUrl = "https://covers.openlibrary.org/b/id/10595809-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9768),
                            Description = "An exploration of the history and impact of Homo sapiens.",
                            Path = "/docs/history/sapiens-a-briefhistory-of-humankind",
                            Rating = 4m,
                            StockCount = 5,
                            Title = "Sapiens: A Brief History of Humankind",
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9769)
                        },
                        new
                        {
                            Id = 5,
                            Author = "George Orwell",
                            Category = "Fiction",
                            CoverUrl = "https://covers.openlibrary.org/b/id/11110286-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9771),
                            Description = "A dystopian novel about totalitarianism and surveillance.",
                            Path = "/docs/fiction/1984",
                            Rating = 5m,
                            StockCount = 30,
                            Title = "1984",
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 173, DateTimeKind.Utc).AddTicks(9771)
                        });
                });

            modelBuilder.Entity("backend.Models.BookFormat", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("BookId")
                        .HasColumnType("int");

                    b.Property<string>("CoverUrl")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int?>("FileSizeMB")
                        .HasColumnType("int");

                    b.Property<int>("Format")
                        .HasColumnType("int");

                    b.Property<string>("Language")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<int?>("Pages")
                        .HasColumnType("int");

                    b.Property<decimal>("Price")
                        .HasColumnType("decimal(10,2)");

                    b.Property<int>("StockCount")
                        .HasColumnType("int");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("BookId");

                    b.ToTable("BookFormats");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            BookId = 1,
                            CoverUrl = "https://covers.openlibrary.org/b/id/8091016-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 174, DateTimeKind.Utc).AddTicks(9169),
                            FileSizeMB = 5,
                            Format = 0,
                            Language = "en",
                            Price = 15m,
                            StockCount = 10,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 174, DateTimeKind.Utc).AddTicks(9176)
                        },
                        new
                        {
                            Id = 2,
                            BookId = 1,
                            CoverUrl = "https://covers.openlibrary.org/b/id/8091016-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1308),
                            Format = 2,
                            Language = "en",
                            Pages = 320,
                            Price = 25m,
                            StockCount = 2,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1311)
                        },
                        new
                        {
                            Id = 3,
                            BookId = 2,
                            CoverUrl = "https://covers.openlibrary.org/b/id/9642212-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1550),
                            FileSizeMB = 4,
                            Format = 0,
                            Language = "en",
                            Price = 12m,
                            StockCount = 6,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1550)
                        },
                        new
                        {
                            Id = 4,
                            BookId = 2,
                            CoverUrl = "https://covers.openlibrary.org/b/id/9642212-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1553),
                            Format = 3,
                            Language = "en",
                            Pages = 464,
                            Price = 35m,
                            StockCount = 2,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1553)
                        },
                        new
                        {
                            Id = 5,
                            BookId = 3,
                            CoverUrl = "https://covers.openlibrary.org/b/id/9871297-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1555),
                            FileSizeMB = 3,
                            Format = 0,
                            Language = "en",
                            Price = 10m,
                            StockCount = 15,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1556)
                        },
                        new
                        {
                            Id = 6,
                            BookId = 3,
                            CoverUrl = "https://covers.openlibrary.org/b/id/9871297-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1564),
                            Format = 1,
                            Language = "en",
                            Price = 20m,
                            StockCount = 5,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1564)
                        },
                        new
                        {
                            Id = 7,
                            BookId = 4,
                            CoverUrl = "https://covers.openlibrary.org/b/id/10595809-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1566),
                            Format = 2,
                            Language = "en",
                            Pages = 512,
                            Price = 18m,
                            StockCount = 5,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1566)
                        },
                        new
                        {
                            Id = 8,
                            BookId = 5,
                            CoverUrl = "https://covers.openlibrary.org/b/id/11110286-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1568),
                            FileSizeMB = 2,
                            Format = 0,
                            Language = "en",
                            Price = 8m,
                            StockCount = 20,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1569)
                        },
                        new
                        {
                            Id = 9,
                            BookId = 5,
                            CoverUrl = "https://covers.openlibrary.org/b/id/11110286-L.jpg",
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1571),
                            Format = 2,
                            Language = "en",
                            Pages = 328,
                            Price = 15m,
                            StockCount = 10,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(1571)
                        });
                });

            modelBuilder.Entity("backend.Models.Order", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("BillingAddress")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime?>("DeliveredAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("OrderNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("PaymentMethod")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<DateTime?>("ShippedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("ShippingAddress")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<decimal>("TotalAmount")
                        .HasColumnType("decimal(10,2)");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("UserId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("OrderNumber")
                        .IsUnique();

                    b.HasIndex("UserId");

                    b.ToTable("Orders");
                });

            modelBuilder.Entity("backend.Models.OrderItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("BookFormatId")
                        .HasColumnType("int");

                    b.Property<int>("BookId")
                        .HasColumnType("int");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("OrderId")
                        .HasColumnType("int");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<decimal>("TotalPrice")
                        .HasColumnType("decimal(10,2)");

                    b.Property<decimal>("UnitPrice")
                        .HasColumnType("decimal(10,2)");

                    b.HasKey("Id");

                    b.HasIndex("BookFormatId");

                    b.HasIndex("BookId");

                    b.HasIndex("OrderId");

                    b.ToTable("OrderItems");
                });

            modelBuilder.Entity("backend.Models.Review", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("BookId")
                        .HasColumnType("int");

                    b.Property<string>("Comment")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("Rating")
                        .HasColumnType("int");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("UserId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("BookId");

                    b.HasIndex("UserId", "BookId")
                        .IsUnique();

                    b.ToTable("Reviews");
                });

            modelBuilder.Entity("backend.Models.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("FirstName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<DateTime?>("LastLoginAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("LastName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("Role")
                        .HasColumnType("int");

                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.HasIndex("Username")
                        .IsUnique();

                    b.ToTable("Users");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            CreatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(3487),
                            Email = "admin@bookshop.com",
                            FirstName = "Admin",
                            IsActive = true,
                            LastName = "User",
                            PasswordHash = "$2a$11$1lpFKjkI/9T83pA8u.0DCOkrVPNWH42mNt439ro5MMc07zZQQ3aTy",
                            Role = 1,
                            UpdatedAt = new DateTime(2025, 9, 2, 0, 38, 17, 175, DateTimeKind.Utc).AddTicks(3489),
                            Username = "admin"
                        });
                });

            modelBuilder.Entity("backend.Models.BookFormat", b =>
                {
                    b.HasOne("backend.Models.Book", "Book")
                        .WithMany("Formats")
                        .HasForeignKey("BookId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Book");
                });

            modelBuilder.Entity("backend.Models.Order", b =>
                {
                    b.HasOne("backend.Models.User", "User")
                        .WithMany("Orders")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("User");
                });

            modelBuilder.Entity("backend.Models.OrderItem", b =>
                {
                    b.HasOne("backend.Models.BookFormat", "BookFormat")
                        .WithMany()
                        .HasForeignKey("BookFormatId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("backend.Models.Book", "Book")
                        .WithMany("OrderItems")
                        .HasForeignKey("BookId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("backend.Models.Order", "Order")
                        .WithMany("OrderItems")
                        .HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Book");

                    b.Navigation("BookFormat");

                    b.Navigation("Order");
                });

            modelBuilder.Entity("backend.Models.Review", b =>
                {
                    b.HasOne("backend.Models.Book", "Book")
                        .WithMany("Reviews")
                        .HasForeignKey("BookId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("backend.Models.User", "User")
                        .WithMany("Reviews")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Book");

                    b.Navigation("User");
                });

            modelBuilder.Entity("backend.Models.Book", b =>
                {
                    b.Navigation("Formats");

                    b.Navigation("OrderItems");

                    b.Navigation("Reviews");
                });

            modelBuilder.Entity("backend.Models.Order", b =>
                {
                    b.Navigation("OrderItems");
                });

            modelBuilder.Entity("backend.Models.User", b =>
                {
                    b.Navigation("Orders");

                    b.Navigation("Reviews");
                });
#pragma warning restore 612, 618
        }
    }
}