using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Board;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Board.Queries
{
    public class GetBoardsOfferingsQueryHandler : IRequestHandler<GetBoardsOfferingsQuery, Result<List<BoardOfferingDto>>>
    {
        private readonly IOfferingRepository _offeringRepository;
        public GetBoardsOfferingsQueryHandler(IOfferingRepository offeringRepository)
        {
            _offeringRepository = offeringRepository;
        }
        public async Task<Result<List<BoardOfferingDto>>> Handle(GetBoardsOfferingsQuery request, CancellationToken cancellationToken)
        {
            return Result.Success(await _offeringRepository.GetBoardOfferings(cancellationToken));
        }
    }
}
