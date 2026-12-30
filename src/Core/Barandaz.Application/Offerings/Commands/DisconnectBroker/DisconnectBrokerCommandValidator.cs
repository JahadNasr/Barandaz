using FluentValidation;

namespace Barandaz.Application.Offerings.Commands.DisconnectBroker
{
    public class DisconnectBrokerCommandValidator : AbstractValidator<DisconnectBrokerCommand>
    {
        public DisconnectBrokerCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("شناسه کاربر نامعتبر است.");

            RuleFor(x => x.OfferingId)
                .NotEmpty().WithMessage("شناسه عرضه نامعتبر است.");

            RuleFor(x => x.BrokerId)
                .NotEmpty().WithMessage("شناسه کارگزار نامعتبر است.");
        }
    }
}
