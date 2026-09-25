using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TradingBot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Candles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Open = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    High = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Low = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Close = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Volume = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Configurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsBotActive = table.Column<bool>(type: "bit", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    VirtualStartingBalance = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CurrentBalance = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    MaxCapitalPerTrade = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    MaxDailyLossLimit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    MaxOpenPositions = table.Column<int>(type: "int", nullable: false),
                    DefaultStopLossPercent = table.Column<double>(type: "float", nullable: false),
                    DefaultTargetPercent = table.Column<double>(type: "float", nullable: false),
                    AngelOneApiKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AngelOneClientCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AngelOnePin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AngelOneTotpSecret = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Exchange = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Side = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    StopLossPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    TargetPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    BrokerOrderId = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Side = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AverageEntryPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CurrentPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UnrealizedPnL = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    RealizedPnL = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    StopLossPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    TargetPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    OpenedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsOpen = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Signals",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SignalType = table.Column<int>(type: "int", nullable: false),
                    StrategyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TriggerReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsExecuted = table.Column<bool>(type: "bit", nullable: false),
                    ExecutedOrderId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Signals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Watchlist",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Exchange = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    InstrumentToken = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Interval = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Watchlist", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Candles_Symbol_Timestamp",
                table: "Candles",
                columns: new[] { "Symbol", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CreatedAt",
                table: "Orders",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Status",
                table: "Orders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_Symbol_IsOpen",
                table: "Positions",
                columns: new[] { "Symbol", "IsOpen" });

            migrationBuilder.CreateIndex(
                name: "IX_Signals_Timestamp",
                table: "Signals",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_Watchlist_Symbol",
                table: "Watchlist",
                column: "Symbol",
                unique: true);

            migrationBuilder.InsertData(
                table: "Configurations",
                columns: new[] { "Id", "AngelOneApiKey", "AngelOneClientCode", "AngelOnePin", "AngelOneTotpSecret", "CurrentBalance", "DefaultStopLossPercent", "DefaultTargetPercent", "IsBotActive", "LastUpdated", "MaxCapitalPerTrade", "MaxDailyLossLimit", "MaxOpenPositions", "Mode", "VirtualStartingBalance" },
                values: new object[] { 1, "", "", "", "", 100000m, 1.0, 2.0, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 25000m, 2000m, 3, 0, 100000m });

            migrationBuilder.InsertData(
                table: "Watchlist",
                columns: new[] { "Id", "AddedAt", "Exchange", "InstrumentToken", "Interval", "IsActive", "Symbol" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "NSE", "2885", 1, true, "RELIANCE" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "NSE", "11536", 1, true, "TCS" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "NSE", "1594", 1, true, "INFY" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "NSE", "1333", 1, true, "HDFCBANK" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Candles");
            migrationBuilder.DropTable(name: "Configurations");
            migrationBuilder.DropTable(name: "Orders");
            migrationBuilder.DropTable(name: "Positions");
            migrationBuilder.DropTable(name: "Signals");
            migrationBuilder.DropTable(name: "Watchlist");
        }
    }
}
