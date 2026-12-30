using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Offerings.Commands.DisconnectBroker
{
    /// <summary>
    /// قطع همکاری با کارگزار عرضه (BPMN — کنسلی عرضه):
    /// - اگر عرضه در انتظار تأیید کارگزار است → بازگشت به پیش‌نویس
    /// - اگر روی تابلو است → آزادسازی اعتبار کارگزار + حذف از تابلو (وضعیت کنسل)
    /// </summary>
    public class DisconnectBrokerCommand : IRequest<Result>
    {
        public string UserId { get; set; } = string.Empty;      // کاربر عرضه‌کننده
        public string OfferingId { get; set; } = string.Empty;  // شناسه عرضه
        public string BrokerId { get; set; } = string.Empty;    // کارگزار فعلی
    }
}
