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
    }

}
