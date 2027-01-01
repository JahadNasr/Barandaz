using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Validity;
using BrokerCreditEntity = Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit.Broker_Credit;
using Barandaz.Domian.Category;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Offering;
using Barandaz.Domian.Product;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using Barandaz.Domian.Wallet;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace Barandaz.API
{
    /// <summary>
    /// داده اولیه تستی — فقط وقتی اجرا می‌شود که دیتابیس کاملاً خالی باشد.
    /// حساب‌های تست (رمز ورود سریع در همه: «barandaz» از مسیر /Otp/dev-login):
    ///   فروشنده:      09120000001  (مهدی رضایی — عرضه‌گذار)
    ///   خریدار:       09120000002  (احمد احمدی)
    ///   کارگزار ۱:    09120000003  (علی محمدی — اعتبار ۵ میلیارد)
    ///   کارگزار ۲:    09120000004  (رضا کریمی — اعتبار ۲ میلیارد)
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<BarandazDbContext>();
            var ids = services.GetRequiredService<IIdGenerator<long>>();

            if (db.Users.Any())
                return; // دیتابیس خالی نیست — دست نمی‌زنیم

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("ⓘ دیتابیس خالی است — در حال ثبت داده‌های تستی...");
            Console.ResetColor();

            // ─────────────── دسته‌بندی و محصول ───────────────
            var catKhoshkbar = Category.Create(CategoryId.From(ids.GetId()), "خشکبار", "پسته، بادام، گردو و ...", null).Value;
            var catMiveh = Category.Create(CategoryId.From(ids.GetId()), "میوه", "سیب، پرتقال و ...", null).Value;
            var catSifii = Category.Create(CategoryId.From(ids.GetId()), "صیفی", "گوجه، خیار و ...", null).Value;
            var catSabzijat = Category.Create(CategoryId.From(ids.GetId()), "سبزیجات و گیاهان دارویی", "سبزی خوراکی و زعفران", null).Value;
            db.Categories.AddRange(catKhoshkbar, catMiveh, catSifii, catSabzijat);

            Product pPistachio = new(ProductId.From(ids.GetId()), catKhoshkbar.Id.Value, "پسته اکبری", "پسته درجه یک رفسنجان", "", ProductUnitOfMeasure.Kilogram, 2, 3);
            Product pApple = new(ProductId.From(ids.GetId()), catMiveh.Id.Value, "سیب قرمز دماوند", "سیب درجه یک", "", ProductUnitOfMeasure.Kilogram, 2, 3);
            Product pSaffron = new(ProductId.From(ids.GetId()), catSabzijat.Id.Value, "زعفران سرگل", "زعفران ممتاز خراسان", "", ProductUnitOfMeasure.Kilogram, 2, 3);
            Product pTomato = new(ProductId.From(ids.GetId()), catSifii.Id.Value, "گوجه‌فرنگی گلخانه‌ای", "گوجه گلخانه‌ای تهران", "", ProductUnitOfMeasure.Kilogram, 2, 3);
            Product pWalnut = new(ProductId.From(ids.GetId()), catKhoshkbar.Id.Value, "گردو تازه", "گردو پوست کاغذی", "", ProductUnitOfMeasure.Kilogram, 2, 3);
            db.Products.AddRange(pPistachio, pApple, pSaffron, pTomato, pWalnut);

            // ─────────────── کاربران ───────────────
            User uSeller = User.Create(UserId.From(ids.GetId()), Phone.Create("09120000001").Value).Value;
            uSeller.SetUserRole(UserRole.Customer);
            User uBuyer = User.Create(UserId.From(ids.GetId()), Phone.Create("09120000002").Value).Value;
            uBuyer.SetUserRole(UserRole.Customer);
            User uBroker1 = User.Create(UserId.From(ids.GetId()), Phone.Create("09120000003").Value).Value;
            uBroker1.SetUserRole(UserRole.Broker);
            User uBroker2 = User.Create(UserId.From(ids.GetId()), Phone.Create("09120000004").Value).Value;
            uBroker2.SetUserRole(UserRole.Broker);
            db.Users.AddRange(uSeller, uBuyer, uBroker1, uBroker2);

            // ─────────────── مشتریان ───────────────
            Customer cSeller = Customer.Register(
                CustomerId.From(ids.GetId()), uSeller.Id, "مهدی", "رضایی",
                NationalCode.Create("1111111111"), CustomerRole.Buyer_Seller).Value;
            Customer cBuyer = Customer.Register(
                CustomerId.From(ids.GetId()), uBuyer.Id, "احمد", "احمدی",
                NationalCode.Create("2222222222"), CustomerRole.Buyer).Value;
            db.Customers.AddRange(cSeller, cBuyer);

            // ─────────────── کارگزاران ───────────────
            Broker b1 = Broker.Register(
                BrokerId.From(ids.GetId()), uBroker1.Id, "علی", "محمدی", "حسن",
                NationalCode.Create("3333333333"), Phone.Create("09120000003").Value,
                "02188123456", Address.Create("کرمان", "رفسنجان", "خیابان ولیعصر، پلاک ۱۲"),
                BrokerNatualStatus.Natural, new DateTime(1985, 4, 12)).Value;
            Broker b2 = Broker.Register(
                BrokerId.From(ids.GetId()), uBroker2.Id, "رضا", "کریمی", "محمود",
                NationalCode.Create("4444444444"), Phone.Create("09120000004").Value,
                "02188654321", Address.Create("تهران", "تهران", "خیابان شریعتی، پلاک ۴۵"),
                BrokerNatualStatus.Natural, new DateTime(1982, 9, 3)).Value;
            db.Brokers.AddRange(b1, b2);

            // ─────────────── اعتبار کارگزاران ───────────────
            BrokerCreditEntity cr1 = BrokerCreditEntity.Create(Barandaz.Domian.Validity.BrokerCreditId.From(ids.GetId()), b1.Id).Value;
            cr1.IncreaseTotalCredit(Money.Create(5_000_000_000));
            BrokerCreditEntity cr2 = BrokerCreditEntity.Create(Barandaz.Domian.Validity.BrokerCreditId.From(ids.GetId()), b2.Id).Value;
            cr2.IncreaseTotalCredit(Money.Create(2_000_000_000));
            db.BrokerCredits.AddRange(cr1, cr2);

            // ─────────────── کیف پول‌ها ───────────────
            Wallet wSeller = Wallet.Create(WalletId.From(ids.GetId()), cSeller.Id).Value;
            wSeller.Activate("SEED-BANK-001");
            wSeller.Deposit(Money.Create(45_000_000), "شارژ اولیه تستی");
            Wallet wBuyer = Wallet.Create(WalletId.From(ids.GetId()), cBuyer.Id).Value;
            wBuyer.Activate("SEED-BANK-002");
            wBuyer.Deposit(Money.Create(120_000_000), "شارژ اولیه تستی");
            db.Wallets.AddRange(wSeller, wBuyer);

            // ─────────────── عرضه‌ها ───────────────
            // ۴ عرضه روی تابلو (Available) + ۱ نیمه‌رزرو + ۱ در انتظار تایید کارگزار + ۱ نیازمند اصلاح
            var addr = Address.Create("انبار تعاونی، جاده اصلی، کیلومتر ۳", "کرمان", "رفسنجان");

            var oPistachio = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pPistachio.Id,
                QualityGrade.Create(1, "ممتاز"), 1,
                Weight.Create(12500, "کیلوگرم"), Weight.Create(500, "کیلوگرم"),
                Money.Create(385_000), 5, addr, SupplyChannel.Direct, ProductType.Create(pPistachio.Id.Value, "پسته اکبری", "0804"),
                description: "پسته اکبری ممتاز رفسنجان — برداشت امسال");
            oPistachio.Approve(b1.Id);
            oPistachio.PublishToBoard(DateTimeOffset.UtcNow.AddDays(2));

            var oApple = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pApple.Id,
                QualityGrade.Create(1, "درجه یک"), 2,
                Weight.Create(20000, "کیلوگرم"), Weight.Create(1000, "کیلوگرم"),
                Money.Create(27_500), 7, Address.Create("باغ مرکزی، جاده فیروزکوه", "تهران", "دماوند"),
                SupplyChannel.Direct, ProductType.Create(pApple.Id.Value, "سیب قرمز دماوند", "0808"));
            oApple.Approve(b1.Id);
            oApple.PublishToBoard(DateTimeOffset.UtcNow.AddDays(5));

            var oSaffron = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pSaffron.Id,
                QualityGrade.Create(1, "ممتاز"), 3,
                Weight.Create(85, "کیلوگرم"), Weight.Create(5, "کیلوگرم"),
                Money.Create(850_000), 10, Address.Create("انبار تعاونی زعفران", "خراسان جنوبی", "قائنات"),
                SupplyChannel.Direct, ProductType.Create(pSaffron.Id.Value, "زعفران سرگل", "0910"));
            oSaffron.Approve(b2.Id);
            oSaffron.PublishToBoard(DateTimeOffset.UtcNow.AddDays(1));

            var oTomato = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pTomato.Id,
                QualityGrade.Create(1, "درجه یک"), 1,
                Weight.Create(30000, "کیلوگرم"), Weight.Create(2000, "کیلوگرم"),
                Money.Create(18_000), 3, Address.Create("گلخانه‌های صفریه", "تهران", "پاکدشت"),
                SupplyChannel.Direct, ProductType.Create(pTomato.Id.Value, "گوجه‌فرنگی گلخانه‌ای", "0709"));
            oTomato.Approve(b2.Id);
            oTomato.PublishToBoard(DateTimeOffset.UtcNow.AddHours(8));

            // نیمه‌رزرو: گردو — بخشی از آن قبلاً فروش رفته
            var oWalnut = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pWalnut.Id,
                QualityGrade.Create(1, "درجه یک"), 2,
                Weight.Create(8000, "کیلوگرم"), Weight.Create(300, "کیلوگرم"),
                Money.Create(320_000), 6, addr, SupplyChannel.Direct, ProductType.Create(pWalnut.Id.Value, "گردو تازه", "0802"));
            oWalnut.Approve(b1.Id);
            oWalnut.PublishToBoard(DateTimeOffset.UtcNow.AddDays(-6));
            oWalnut.ConfirmSale(Weight.Create(3000, "کیلوگرم")); // ۳ تن فروخته → PartiallyReserved

            // در انتظار تایید کارگزار (برای کارتابل کارگزار)
            var oPending = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pPistachio.Id,
                QualityGrade.Create(1, "درجه یک"), 1,
                Weight.Create(5000, "کیلوگرم"), Weight.Create(200, "کیلوگرم"),
                Money.Create(375_000), 5, addr, SupplyChannel.Direct, ProductType.Create(pPistachio.Id.Value, "پسته فندقی", "0804"));
            oPending.RequestSupplierBroker(b1.Id); // → PendingToBrokerApproval

            // نیازمند اصلاح (برای صفحه «نیازمند اصلاح» فروشنده)
            var oModify = Offering.Create(OfferingId.From(ids.GetId()), cSeller.Id, pApple.Id,
                QualityGrade.Create(1, "درجه دو"), 2,
                Weight.Create(6000, "کیلوگرم"), Weight.Create(500, "کیلوگرم"),
                Money.Create(60_000), 4, Address.Create("باغ غربی", "تهران", "دماوند"),
                SupplyChannel.Direct, ProductType.Create(pApple.Id.Value, "سیب زرد", "0808"));
            oModify.RequestSupplierBroker(b2.Id);
            oModify.SendToModifacation(message: "گرید اعلام‌شده با استاندارد سامانه مطابقت ندارد؛ لطفاً گرید را به «درجه یک» اصلاح کنید یا مستند آزمایشگاهی بارگذاری کنید.");

            db.Offerings.AddRange(oPistachio, oApple, oSaffron, oTomato, oWalnut, oPending, oModify);

            // ─────────────── یک معامله در جریان برای «خریدهای من» ───────────────
            Result<Transaction> seedTx = Transaction.Create(
                TransactionId.From(ids.GetId()),
                oApple.Id.Value, cBuyer.Id.Value, cSeller.Id.Value,
                quantity: 2000,
                Money.Create(27_500),
                Money.Create(1_100_000),
                settlementWindowDays: 10,
                brokerId: b2.Id.Value);
            if (seedTx.IsSuccess)
            {
                db.Transactions.Add(seedTx.Value);
            }

            await db.SaveChangesAsync();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ داده‌های تستی ثبت شد:");
            Console.WriteLine("   فروشنده: 09120000001 | خریدار: 09120000002");
            Console.WriteLine("   کارگزار۱: 09120000003 (اعتبار ۵ میلیارد) | کارگزار۲: 09120000004 (اعتبار ۲ میلیارد)");
            Console.WriteLine("   ۵ عرضه روی تابلو + ۱ در انتظار تایید کارگزار + ۱ نیازمند اصلاح + ۱ معامله در جریان");
            Console.ResetColor();
        }
    }
}
