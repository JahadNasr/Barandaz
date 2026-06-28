using Barandaz.Domian.Framework;

namespace Barandaz.Domian.Order
{
    public static class OrderErrors
    {
        public static Error NotFound(long orderId)
            => Error.Create(
                code: "Order.NotFound",
                message: "این سفارش پیدا نشد",
                details: new Dictionary<string, object>
                {
                    ["OrderId"] = orderId
                });

        public static Error NotPendingFundsLock(string currentStatus)
            => Error.Create(
                code: "Order.NotPendingFundsLock",
                message: "سفارش در وضعیت انتظار برای مسدودی وجه نیست",
                details: new Dictionary<string, object>
                {
                    ["CurrentStatus"] = currentStatus
                });

        public static Error NotPendingBrokerApproval(string currentStatus)
            => Error.Create(
                code: "Order.NotPendingBrokerApproval",
                message: "سفارش در وضعیت انتظار تایید کارگزار نیست",
                details: new Dictionary<string, object>
                {
                    ["CurrentStatus"] = currentStatus
                });

        public static Error NotConfirmedForDelivery(string currentStatus)
            => Error.Create(
                code: "Order.NotConfirmedForDelivery",
                message: "سفارش قطعی نشده و امکان شروع ارسال وجود ندارد",
                details: new Dictionary<string, object>
                {
                    ["CurrentStatus"] = currentStatus
                });

        public static Error NotInTransit(string deliveryStatus)
            => Error.Create(
                code: "Order.NotInTransit",
                message: "بار هنوز در حال ارسال نیست و قابل تایید دریافت نمی‌باشد",
                details: new Dictionary<string, object>
                {
                    ["DeliveryStatus"] = deliveryStatus
                });

        public static Error CannotDispute(string currentStatus)
            => Error.Create(
                code: "Order.CannotDispute",
                message: "امکان ثبت شکایت برای سفارشی که تکمیل یا لغو شده وجود ندارد",
                details: new Dictionary<string, object>
                {
                    ["CurrentStatus"] = currentStatus
                });

        public static Error CannotCancel(string currentStatus, string deliveryStatus)
            => Error.Create(
                code: "Order.CannotCancel",
                message: "سفارش تکمیل شده یا تحویل داده شده قابل لغو نیست",
                details: new Dictionary<string, object>
                {
                    ["CurrentStatus"] = currentStatus,
                    ["DeliveryStatus"] = deliveryStatus
                });
    }

}
