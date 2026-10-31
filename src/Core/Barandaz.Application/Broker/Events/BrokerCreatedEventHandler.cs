using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Broker.Events;
using Barandaz.Domian.Common;
using Barandaz.Domian.Validity;
using Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Events
{
    public sealed class BrokerCreatedEventHandler
    : INotificationHandler<BrokerCreatedEvnt>
    {
        private readonly IBrokerCreditRepositpory _brokerCreditRepository;
        private readonly IIdGenerator<long> _idGenerator;

        public BrokerCreatedEventHandler(
            IBrokerCreditRepositpory brokerCreditRepository , IIdGenerator<long> idGenerator)
        {
            _brokerCreditRepository = brokerCreditRepository;
            _idGenerator = idGenerator;
        }

        public async Task Handle(
            BrokerCreatedEvnt notification,
            CancellationToken cancellationToken)
        {
            var brokerCredit = Broker_Credit.Create(
                BrokerCreditId.From(_idGenerator.GetId()) , 
                BrokerId.From(notification.id)
            );

            if (brokerCredit.IsFailure)
                throw new Exception(brokerCredit.Error.ToString());

            await _brokerCreditRepository.AddAsync(
                brokerCredit.Value,
                cancellationToken);
        }
    }
}
