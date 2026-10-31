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
    public class GetBoardsOfferingsQuery : IRequest<Result<List<BoardOfferingDto>>>
    {
    }
}
