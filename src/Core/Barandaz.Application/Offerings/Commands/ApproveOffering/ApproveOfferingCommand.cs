using Barandaz.Application.Extensions.Behaviors.QueryCahing;
using Barandaz.Application.Framework.Commands;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;


namespace Barandaz.Application.Offerings.Commands.ApproveOffering
{
    public sealed record ApproveOfferingCommand(
        long OfferingId,
        BrokerId? BrokerId
    ) : ICommand;

}
