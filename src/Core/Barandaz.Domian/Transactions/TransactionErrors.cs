using Barandaz.Domian.Framework;


namespace Barandaz.Domian.Transactions
{
    public static class TransactionErrors
    {
        public static readonly Error InvalidOfferingId = Error.Validation(
            "Transaction.InvalidOfferingId", "شناسه عرضه (OfferingId) نامعتبر است.");

        public static readonly Error InvalidBuyerId = Error.Validation(
            "Transaction.InvalidBuyerId", "شناسه خریدار (BuyerId) نامعتبر است.");

        public static readonly Error InvalidSellerId = Error.Validation(
            "Transaction.InvalidSellerId", "شناسه فروشنده (SellerId) نامعتبر است.");

        public static readonly Error InvalidQuantity = Error.Validation(
            "Transaction.InvalidQuantity", "مقدار معامله باید بزرگ‌تر از صفر باشد.");

        public static readonly Error InvalidFee = Error.Validation(
            "Transaction.InvalidFee", "کارمزد پلتفرم نامعتبر است.");

        public static readonly Error InvalidSettlementWindow = Error.Validation(
            "Transaction.InvalidSettlementWindow", "پنجره تسویه باید بزرگ‌تر از صفر باشد.");
        public static readonly Error InvalidStatusTransition = Error.Validation(
          "Transaction.InvalidStatusTransition", "وضعیت معامله مورد قبول نیست .");

        
        public static readonly Error InvalidEscrowReference = Error.Validation(
            "Transaction.InvalidEscrowReference", "کد رهگیری یا شناسه حساب امانی نامعتبر است.");

        public static readonly Error CannotLock = Error.Validation(
            "Transaction.CannotLock", "فقط معاملات در وضعیت PendingCreditCheck قابل قفل شدن هستند.");

        public static readonly Error CannotShip = Error.Validation(
            "Transaction.CannotShip", "فقط معاملات قفل‌شده قابل ارسال هستند.");

        public static readonly Error CannotSettle = Error.Validation(
            "Transaction.CannotSettle", "فقط معاملات ارسال‌شده قابل تسویه هستند.");

        public static readonly Error CannotRelease = Error.Validation(
            "Transaction.CannotRelease", "فقط معاملات تسویه‌شده قابل آزادسازی هستند.");

        public static readonly Error CannotCancel = Error.Validation(
            "Transaction.CannotCancel", "معامله تسویه‌شده یا آزادشده قابل لغو نیست.");
// ─── خطاهای فرایند خرید دو مرحله‌ای ────────────────────────────
        public static readonly Error InvalidIds = Error.Validation(
            "Transaction.InvalidIds", "شناسه‌های ارسال‌شده نامعتبر است.");

        public static readonly Error CustomerNotRegistered = Error.Validation(
            "Transaction.CustomerNotRegistered", "ابتدا پروفایل مشتری خود را تکمیل کنید.");

        public static readonly Error CustomerNotBuyer = Error.Validation(
            "Transaction.CustomerNotBuyer", "نقش شما اجازه ثبت درخواست خرید ندارد.");

        public static readonly Error BuyerIsSupplier = Error.Validation(
            "Transaction.BuyerIsSupplier", "عرضه‌کننده نمی‌تواند خریدار عرضه خودش باشد.");

        public static readonly Error OfferingNotTradable = Error.Validation(
            "Transaction.OfferingNotTradable", "این عرضه در حال حاضر روی تابلو نیست و قابل معامله نیست.");

        public static readonly Error BelowMinimumOrder = Error.Validation(
            "Transaction.BelowMinimumOrder", "مقدار درخواست کمتر از حداقل سفارش این عرضه است.");

        public static readonly Error InsufficientAvailableWeight = Error.Validation(
            "Transaction.InsufficientAvailableWeight", "مقدار درخواست بیش از موجودی قابل معامله این عرضه است.");

        public static readonly Error BrokerNotFound = Error.Validation(
            "Transaction.BrokerNotFound", "کارگزار انتخابی یافت نشد.");

        public static readonly Error TransactionNotFound = Error.Validation(
            "Transaction.NotFound", "معامله مورد نظر یافت نشد.");

        public static readonly Error NotAssignedBroker = Error.Validation(
            "Transaction.NotAssignedBroker", "این درخواست خرید برای کارگزار شما ثبت نشده است.");

        public static readonly Error NotPendingApproval = Error.Validation(
            "Transaction.NotPendingApproval", "این درخواست در وضعیت انتظار تأیید کارگزار نیست.");

        public static readonly Error BrokerCreditNotFound = Error.Validation(
            "Transaction.BrokerCreditNotFound", "اعتبار کارگزاری شما ثبت نشده است؛ ابتدا اعتبار خود را شارژ کنید.");
    }
}
