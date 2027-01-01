using Barandaz.Application.DTO.Customer;
using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Transactions.PurchaseFlow
{
    /* ==================================================================
       جریان خرید دو مرحله‌ای — مطابق سند API پروژه:
       مرحله ۱ (خریدار): ثبت درخواست خرید با انتخاب کارگزار خودش
       مرحله ۲ (کارگزار): تایید = قفل اعتبار + رزرو وزن + کد رهگیری
       ================================================================== */

    /// <summary>ثبت درخواست خرید توسط مشتری (شناسه‌ها رشته‌ای Snowflake از فرانت)</summary>
    public sealed record SubmitPurchaseRequestCommand(
        string UserId,
        long OfferingId,
        decimal Quantity,
        long BrokerId) : IRequest<Result<PurchaseRequestResultDto>>;

    public sealed record PurchaseRequestResultDto(
        long TransactionId,
        string? TrackingCode);

    /// <summary>تایید کارگزار خرید: قفل اعتبار + رزرو وزن + صدور کد رهگیری</summary>
    public sealed record ApprovePurchaseRequestCommand(
        string UserId,
        long TransactionId) : IRequest<Result<TrackingCodeDto>>;

    public sealed record TrackingCodeDto(string TrackingCode);

    /// <summary>رد درخواست خرید توسط کارگزار (با ثبت دلیل)</summary>
    public sealed record RejectPurchaseRequestCommand(
        string UserId,
        long TransactionId,
        string Reason) : IRequest<Result>;

    /// <summary>آیتم فهرست خریدها / کارتابل خرید کارگزار</summary>
    public sealed record PurchaseListItemDto(
        long Id,
        long OfferingId,
        string ProductName,
        string? SupplierName,
        decimal Quantity,
        decimal TotalAmount,
        int Status,
        string? TrackingCode,
        DateTime CreateDate);
}
