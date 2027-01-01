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
        private readonly IIdGenerator<long> _idGenerator;
        public IncreaseBrokerCreditCommandHandler(
            IBrokerRepository brokerRepository,
            IBrokerCreditRepositpory brokerCreditRepositpory,
            IUnitOfWork unitOfWork,
            IIdGenerator<long> idGenerator
            )
        {
            _brokerRepository = brokerRepository;
            _creditRepository = brokerCreditRepositpory;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }
        public async Task<Result> Handle(IncreaseBrokerCreditCommand request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result.Failure(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if (broker is null)
                return Result.Failure(BrokerErrors.UserNotFoundError());

            /*
             * اگر کارگزار هنوز رکورد اعتبار ندارد، اول با مبلغ صفر ساخته می‌شود
             * و سپس مبلغ درخواستی شارژ می‌گردد — در غیر این صورت هیچ راهی برای
             * ایجاد اولین رکورد اعتبار وجود نداشت و کل جریان قفل می‌شد.
             */
            var credit = await _creditRepository.GetByBrokerIdAsync(broker.Id, cancellationToken);
            if (credit is null)
            {
                var createCreditRes = global::Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit.Broker_Credit.Create(
                    global::Barandaz.Domian.Validity.BrokerCreditId.From(_idGenerator.GetId()),
                    broker.Id);

                if (!createCreditRes.IsSuccess)
                    return createCreditRes;

                credit = createCreditRes.Value;
                await _creditRepository.AddAsync(credit, cancellationToken);
            }

            //بخش سرویس بانک که باید به این بخش اضافه بشود
            //
            Result increaseRes = credit.IncreaseTotalCredit(Money.Create(request.amount));
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return increaseRes;
        }
    }
}
