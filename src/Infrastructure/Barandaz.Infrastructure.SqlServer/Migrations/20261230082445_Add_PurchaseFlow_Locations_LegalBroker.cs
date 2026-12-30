using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class Add_PurchaseFlow_Locations_LegalBroker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "OtpExpiredAt",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LandlinePhone",
                table: "Brokers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Brokers",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyNationalId",
                table: "Brokers",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyRegisterNumber",
                table: "Brokers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Provinces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    OfferingId = table.Column<long>(type: "bigint", nullable: false),
                    BuyerId = table.Column<long>(type: "bigint", nullable: false),
                    SellerId = table.Column<long>(type: "bigint", nullable: false),
                    BrokerId = table.Column<long>(type: "bigint", nullable: true),
                    CreditLineId = table.Column<long>(type: "bigint", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnitPrice_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnitPrice_Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    TotalAmount_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmount_Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    PlatformFee_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PlatformFee_Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    NetToSeller_Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NetToSeller_Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SettlementWindowDays = table.Column<int>(type: "int", nullable: false),
                    EscrowReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LockedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SettledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProvinceId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Provinces",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "آذربایجان شرقی" },
                    { 2, "آذربایجان غربی" },
                    { 3, "اردبیل" },
                    { 4, "اصفهان" },
                    { 5, "البرز" },
                    { 6, "ایلام" },
                    { 7, "بوشهر" },
                    { 8, "تهران" },
                    { 9, "چهارمحال و بختیاری" },
                    { 10, "خراسان جنوبی" },
                    { 11, "خراسان رضوی" },
                    { 12, "خراسان شمالی" },
                    { 13, "خوزستان" },
                    { 14, "زنجان" },
                    { 15, "سمنان" },
                    { 16, "سیستان و بلوچستان" },
                    { 17, "فارس" },
                    { 18, "قزوین" },
                    { 19, "قم" },
                    { 20, "کردستان" },
                    { 21, "کرمان" },
                    { 22, "کرمانشاه" },
                    { 23, "کهگیلویه و بویراحمد" },
                    { 24, "گلستان" },
                    { 25, "گیلان" },
                    { 26, "لرستان" },
                    { 27, "مازندران" },
                    { 28, "مرکزی" },
                    { 29, "هرمزگان" },
                    { 30, "همدان" },
                    { 31, "یزد" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "Name", "ProvinceId" },
                values: new object[,]
                {
                    { 1001, "تبریز", 1 },
                    { 1002, "مراغه", 1 },
                    { 1003, "مرند", 1 },
                    { 1004, "اهر", 1 },
                    { 1005, "میانه", 1 },
                    { 1006, "بناب", 1 },
                    { 1007, "شبستر", 1 },
                    { 1008, "اسکو", 1 },
                    { 1009, "جلفا", 1 },
                    { 1010, "هشترود", 1 },
                    { 2001, "ارومیه", 2 },
                    { 2002, "خوی", 2 },
                    { 2003, "میاندوآب", 2 },
                    { 2004, "مهاباد", 2 },
                    { 2005, "بوکان", 2 },
                    { 2006, "سلماس", 2 },
                    { 2007, "نقده", 2 },
                    { 2008, "پیرانشهر", 2 },
                    { 2009, "تکاب", 2 },
                    { 2010, "شاهین‌دژ", 2 },
                    { 2011, "اشنویه", 2 },
                    { 3001, "اردبیل", 3 },
                    { 3002, "پارس‌آباد", 3 },
                    { 3003, "مشکین‌شهر", 3 },
                    { 3004, "گرمی", 3 },
                    { 3005, "نیر", 3 },
                    { 3006, "نامین", 3 },
                    { 3007, "خلخال", 3 },
                    { 3008, "بیله‌سوار", 3 },
                    { 4001, "اصفهان", 4 },
                    { 4002, "کاشان", 4 },
                    { 4003, "خمینی‌شهر", 4 },
                    { 4004, "نجف‌آباد", 4 },
                    { 4005, "شاهین‌شهر", 4 },
                    { 4006, "فولادشهر", 4 },
                    { 4007, "زرین‌شهر", 4 },
                    { 4008, "مبارکه", 4 },
                    { 4009, "فلاورجان", 4 },
                    { 4010, "نائین", 4 },
                    { 4011, "گلپایگان", 4 },
                    { 5001, "کرج", 5 },
                    { 5002, "هشتگرد", 5 },
                    { 5003, "نظرآباد", 5 },
                    { 5004, "فردیس", 5 },
                    { 5005, "محمودآباد", 5 },
                    { 5006, "کوهسار", 5 },
                    { 5007, "طالقان", 5 },
                    { 6001, "ایلام", 6 },
                    { 6002, "دهلران", 6 },
                    { 6003, "آبدانان", 6 },
                    { 6004, "ایوان", 6 },
                    { 6005, "دره‌شهر", 6 },
                    { 6006, "مهران", 6 },
                    { 6007, "بدره", 6 },
                    { 7001, "بوشهر", 7 },
                    { 7002, "برازجان", 7 },
                    { 7003, "بندر گناوه", 7 },
                    { 7004, "بندر دیلم", 7 },
                    { 7005, "بندر کنگان", 7 },
                    { 7006, "بندر عسلویه", 7 },
                    { 7007, "جم", 7 },
                    { 7008, "کاکی", 7 },
                    { 8001, "تهران", 8 },
                    { 8002, "اسلامشهر", 8 },
                    { 8003, "ری", 8 },
                    { 8004, "قدس", 8 },
                    { 8005, "ملارد", 8 },
                    { 8006, "شهریار", 8 },
                    { 8007, "ورامین", 8 },
                    { 8008, "پاکدشت", 8 },
                    { 8009, "پیشوا", 8 },
                    { 8010, "قم‌دشت", 8 },
                    { 8011, "دماوند", 8 },
                    { 8012, "فیروزکوه", 8 },
                    { 8013, "پردیس", 8 },
                    { 8014, "بومهن", 8 },
                    { 9001, "شهرکرد", 9 },
                    { 9002, "بروجن", 9 },
                    { 9003, "فارسان", 9 },
                    { 9004, "لردگان", 9 },
                    { 9005, "فرخ‌شهر", 9 },
                    { 9006, "سامان", 9 },
                    { 9007, "کیان", 9 },
                    { 10001, "بیرجند", 10 },
                    { 10002, "قائن", 10 },
                    { 10003, "فردوس", 10 },
                    { 10004, "نهبندان", 10 },
                    { 10005, "سرایان", 10 },
                    { 10006, "بشرویه", 10 },
                    { 11001, "مشهد", 11 },
                    { 11002, "نیشابور", 11 },
                    { 11003, "سبزوار", 11 },
                    { 11004, "تربت حیدریه", 11 },
                    { 11005, "قوچان", 11 },
                    { 11006, "کاشمر", 11 },
                    { 11007, "تربت جام", 11 },
                    { 11008, "گناباد", 11 },
                    { 11009, "خواف", 11 },
                    { 11010, "سرخس", 11 },
                    { 11011, "چناران", 11 },
                    { 11012, "تایباد", 11 },
                    { 12001, "بجنورد", 12 },
                    { 12002, "شیروان", 12 },
                    { 12003, "فاروج", 12 },
                    { 12004, "اسفراین", 12 },
                    { 12005, "گرمه", 12 },
                    { 12006, "آشخانه", 12 },
                    { 13001, "اهواز", 13 },
                    { 13002, "آبادان", 13 },
                    { 13003, "خرمشهر", 13 },
                    { 13004, "دزفول", 13 },
                    { 13005, "اندیمشک", 13 },
                    { 13006, "بهبهان", 13 },
                    { 13007, "بندر ماهشهر", 13 },
                    { 13008, "شوشتر", 13 },
                    { 13009, "شوش", 13 },
                    { 13010, "امیدیه", 13 },
                    { 13011, "ایذه", 13 },
                    { 13012, "هویزه", 13 },
                    { 13013, "حمیدیه", 13 },
                    { 14001, "زنجان", 14 },
                    { 14002, "ابهر", 14 },
                    { 14003, "خرمدره", 14 },
                    { 14004, "قیدار", 14 },
                    { 14005, "سلطانیه", 14 },
                    { 14006, "هیدج", 14 },
                    { 15001, "سمنان", 15 },
                    { 15002, "شاهرود", 15 },
                    { 15003, "دامغان", 15 },
                    { 15004, "گرمسار", 15 },
                    { 15005, "میامی", 15 },
                    { 15006, "سرخه", 15 },
                    { 15007, "مهدی‌شهر", 15 },
                    { 16001, "زاهدان", 16 },
                    { 16002, "زابل", 16 },
                    { 16003, "ایرانشهر", 16 },
                    { 16004, "چابهار", 16 },
                    { 16005, "خاش", 16 },
                    { 16006, "سراوان", 16 },
                    { 16007, "نیک‌شهر", 16 },
                    { 16008, "کنارک", 16 },
                    { 16009, "گلشن", 16 },
                    { 17001, "شیراز", 17 },
                    { 17002, "مرودشت", 17 },
                    { 17003, "کازرون", 17 },
                    { 17004, "جهرم", 17 },
                    { 17005, "لار", 17 },
                    { 17006, "فسا", 17 },
                    { 17007, "داراب", 17 },
                    { 17008, "آباده", 17 },
                    { 17009, "اقلید", 17 },
                    { 17010, "استهبان", 17 },
                    { 17011, "نورآباد", 17 },
                    { 17012, "صفاشهر", 17 },
                    { 18001, "قزوین", 18 },
                    { 18002, "تاکستان", 18 },
                    { 18003, "البرز", 18 },
                    { 18004, "بویین‌زهرا", 18 },
                    { 18005, "آبیگرم", 18 },
                    { 18006, "محمدیه", 18 },
                    { 18007, "اقبالیه", 18 },
                    { 19001, "قم", 19 },
                    { 20001, "سنندج", 20 },
                    { 20002, "سقز", 20 },
                    { 20003, "مریوان", 20 },
                    { 20004, "بانه", 20 },
                    { 20005, "قروه", 20 },
                    { 20006, "کامیاران", 20 },
                    { 20007, "بیجار", 20 },
                    { 20008, "دیواندره", 20 },
                    { 21001, "کرمان", 21 },
                    { 21002, "رفسنجان", 21 },
                    { 21003, "سیرجان", 21 },
                    { 21004, "جیرفت", 21 },
                    { 21005, "بم", 21 },
                    { 21006, "بافت", 21 },
                    { 21007, "بردسیر", 21 },
                    { 21008, "عنبرآباد", 21 },
                    { 21009, "کهنوج", 21 },
                    { 21010, "راور", 21 },
                    { 22001, "کرمانشاه", 22 },
                    { 22002, "اسلام‌آباد غرب", 22 },
                    { 22003, "سرپل ذهاب", 22 },
                    { 22004, "هرسین", 22 },
                    { 22005, "کنگاور", 22 },
                    { 22006, "سنقر", 22 },
                    { 22007, "جوانرود", 22 },
                    { 22008, "قصر شیرین", 22 },
                    { 22009, "صحنه", 22 },
                    { 22010, "بیستون", 22 },
                    { 23001, "یاسوج", 23 },
                    { 23002, "دهدشت", 23 },
                    { 23003, "گچساران", 23 },
                    { 23004, "دوگنبدان", 23 },
                    { 23005, "سی‌سخت", 23 },
                    { 23006, "لیکک", 23 },
                    { 24001, "گرگان", 24 },
                    { 24002, "گنبد کاووس", 24 },
                    { 24003, "علی‌آباد کتول", 24 },
                    { 24004, "آق‌قلا", 24 },
                    { 24005, "کلاله", 24 },
                    { 24006, "بندر ترکمن", 24 },
                    { 24007, "کردکوی", 24 },
                    { 24008, "مینودشت", 24 },
                    { 24009, "آزادشهر", 24 },
                    { 24010, "رامیان", 24 },
                    { 24011, "بندر گز", 24 },
                    { 25001, "رشت", 25 },
                    { 25002, "بندر انزلی", 25 },
                    { 25003, "لاهیجان", 25 },
                    { 25004, "لنگرود", 25 },
                    { 25005, "رودسر", 25 },
                    { 25006, "آستارا", 25 },
                    { 25007, "تالش", 25 },
                    { 25008, "فومن", 25 },
                    { 25009, "صومعه‌سرا", 25 },
                    { 25010, "کلاچای", 25 },
                    { 25011, "سیاهکل", 25 },
                    { 25012, "رودبار", 25 },
                    { 25013, "منجیل", 25 },
                    { 25014, "آستانه اشرفیه", 25 },
                    { 26001, "خرم‌آباد", 26 },
                    { 26002, "بروجرد", 26 },
                    { 26003, "دورود", 26 },
                    { 26004, "الیگودرز", 26 },
                    { 26005, "کوهدشت", 26 },
                    { 26006, "ازنا", 26 },
                    { 26007, "نورآباد", 26 },
                    { 26008, "پل‌دختر", 26 },
                    { 26009, "چگنی", 26 },
                    { 26010, "الاشتر", 26 },
                    { 27001, "ساری", 27 },
                    { 27002, "آمل", 27 },
                    { 27003, "بابل", 27 },
                    { 27004, "قائم‌شهر", 27 },
                    { 27005, "نوشهر", 27 },
                    { 27006, "چالوس", 27 },
                    { 27007, "تنکابن", 27 },
                    { 27008, "نور", 27 },
                    { 27009, "محمودآباد", 27 },
                    { 27010, "نکا", 27 },
                    { 27011, "بابلسر", 27 },
                    { 27012, "جویبار", 27 },
                    { 27013, "فریدون‌کنار", 27 },
                    { 27014, "سوادکوه", 27 },
                    { 28001, "اراک", 28 },
                    { 28002, "ساوه", 28 },
                    { 28003, "خمین", 28 },
                    { 28004, "محلات", 28 },
                    { 28005, "دلیجان", 28 },
                    { 28006, "شازند", 28 },
                    { 28007, "کمیجان", 28 },
                    { 28008, "تفرش", 28 },
                    { 28009, "آشتیان", 28 },
                    { 29001, "بندرعباس", 29 },
                    { 29002, "میناب", 29 },
                    { 29003, "قشم", 29 },
                    { 29004, "بندر لنگه", 29 },
                    { 29005, "جاسک", 29 },
                    { 29006, "حاجی‌آباد", 29 },
                    { 29007, "رودان", 29 },
                    { 29008, "کیش", 29 },
                    { 29009, "پارسیان", 29 },
                    { 30001, "همدان", 30 },
                    { 30002, "ملایر", 30 },
                    { 30003, "نهاوند", 30 },
                    { 30004, "تویسرکان", 30 },
                    { 30005, "کبودرآهنگ", 30 },
                    { 30006, "اسدآباد", 30 },
                    { 30007, "بهار", 30 },
                    { 30008, "فامنین", 30 },
                    { 30009, "لالجین", 30 },
                    { 31001, "یزد", 31 },
                    { 31002, "میبد", 31 },
                    { 31003, "اردکان", 31 },
                    { 31004, "مهریز", 31 },
                    { 31005, "بفروییه", 31 },
                    { 31006, "طبس", 31 },
                    { 31007, "ابرکوه", 31 },
                    { 31008, "تفت", 31 },
                    { 31009, "هرات", 31 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cities_ProvinceId",
                table: "Cities",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BrokerId",
                table: "Transactions",
                column: "BrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BuyerId",
                table: "Transactions",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_OfferingId",
                table: "Transactions",
                column: "OfferingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Provinces");

            migrationBuilder.DropColumn(
                name: "OtpExpiredAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Brokers");

            migrationBuilder.DropColumn(
                name: "CompanyNationalId",
                table: "Brokers");

            migrationBuilder.DropColumn(
                name: "CompanyRegisterNumber",
                table: "Brokers");

            migrationBuilder.AlterColumn<string>(
                name: "LandlinePhone",
                table: "Brokers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
