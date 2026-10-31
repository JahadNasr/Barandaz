using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.IncreaseBrokerCredit
{
    public class IncreaseBrokerCreditCommandHandler : IRequestHandler<IncreaseBrokerCreditCommand, Result>
    {
        private readonly IBrokerCreditRepositpory _creditRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public IncreaseBrokerCreditCommandHandler(
            IBrokerRepository brokerRepository,
            IBrokerCreditRepositpory brokerCreditRepositpory,
            IUnitOfWork unitOfWork
            )
        {
            _brokerRepository = brokerRepository;
            _creditRepository = brokerCreditRepositpory;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(IncreaseBrokerCreditCommand request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result.Failure(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure(BrokerErrors.UserNotFoundError());

            var credit = await _creditRepository.GetByBrokerIdAsync(broker.Id, cancellationToken);
            if (credit is null)
                return Result.Failure(BrokerErrors.CreditNotFoundError());

            //بخش سرویس بانک که باید به این بخش اضافه بشود
            //
            Result increaseRes = credit.IncreaseTotalCredit(Money.Create(request.amount));
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return increaseRes;
        }
    }
}
