using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.CreditLine
{
    public static class CreditLineErrors
    {
        public static readonly Error InvalidBuyer = Error.Validation(
            "CreditLine.InvalidBuyer", "شناسه خریدار نامعتبر است.");

        public static readonly Error InvalidLimit = Error.Validation(
            "CreditLine.InvalidLimit", "سقف اعتبار باید بیشتر از صفر باشد.");

        public static readonly Error InvalidAmount = Error.Validation(
            "CreditLine.InvalidAmount", "مبلغ وارد شده باید بیشتر از صفر باشد.");

        public static readonly Error DuplicateTransaction = Error.Validation(
            "CreditLine.DuplicateTransaction", "یک رزرو فعال برای این سفارش قبلاً ثبت شده است.");

        public static readonly Error InsufficientCredit = Error.Validation(
            "CreditLine.InsufficientCredit", "اعتبار شما برای ثبت این سفارش کافی نیست.");

        public static readonly Error ReservationNotFound = Error.NotFound(
            "CreditLine.ReservationNotFound", "رزرو فعالی برای این سفارش یافت نشد.");

        public static readonly Error InvalidRelease = Error.Validation(
            "CreditLine.InvalidRelease", "مبلغ آزادسازی نمی‌تواند بیشتر از اعتبار مصرف‌شده باشد.");

        public static readonly Error NotActive = Error.Validation(
            "CreditLine.NotActive", "خط اعتباری فعال نیست و امکان انجام عملیات وجود ندارد.");
        public static readonly Error InvalidStatusTransition = Error.Validation(
    "CreditLine.InvalidStatusTransition", "تغییر وضعیت نامعتبر است.");

    }

}
