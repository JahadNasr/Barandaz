using Barandaz.Application.Contract.Persistence;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions;
using Barandaz.Domian.User;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Barandaz.Application.Transactions.PurchaseFlow
{
    /* ==================================================================
       فهرست خریدهای مشتری — GET /Customers/purchases
       ================================================================== */
    public sealed record GetCustomerPurchasesQuery(string UserId) : IRequest<Result<List<PurchaseListItemDto>>>;

    public sealed class GetCustomerPurchasesHandler : IRequestHandler<GetCustomerPurchasesQuery, Result<List<PurchaseListItemDto>>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ITransactionsReadDbContext _read;

        public GetCustomerPurchasesHandler(ICustomerRepository customerRepository, ITransactionsReadDbContext read)
        {
            _customerRepository = customerRepository;
            _read = read;
        }

        public async Task<Result<List<PurchaseListItemDto>>> Handle(GetCustomerPurchasesQuery request, CancellationToken ct)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result<List<PurchaseListItemDto>>.Failure<List<PurchaseListItemDto>>(
                    Error.Create("Auth.InvalidUser", "شناسه کاربر نامعتبر است."));

            var customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId), ct);
            if (customer is null)
                return Result<List<PurchaseListItemDto>>.Failure<List<PurchaseListItemDto>>(
                    Error.Create("Customer.NotFound", "پروفایل مشتری شما یافت نشد."));

            var items = await (
                from tx in _read.Transactions
                where tx.BuyerId == customer.Id.Value
                join o in _read.Offerings on tx.OfferingId equals o.Id.Value into offs
                from o in offs.DefaultIfEmpty()
                join seller in _read.Customers on tx.SellerId equals seller.Id.Value into sellers
                from seller in sellers.DefaultIfEmpty()
                orderby tx.CreatedAt descending
                select new PurchaseListItemDto(
                    tx.Id.Value,
                    tx.OfferingId,
                    o != null ? o.ProductType.Name : "—",
                    seller != null ? seller.Name + " " + seller.LastName : null,
                    tx.Quantity,
                    tx.TotalAmount.Amount,
                    (int)tx.Status,
                    tx.EscrowReference,
                    tx.CreatedAt)
            ).ToListAsync(ct);

            return Result.Success(items);
        }
    }

    /* ==================================================================
       کارتابل درخواست‌های خرید کارگزار — GET /Brokers/purchase-requests
       ================================================================== */
    public sealed record GetBrokerPurchaseRequestsQuery(string UserId) : IRequest<Result<List<PurchaseListItemDto>>>;

    public sealed class GetBrokerPurchaseRequestsHandler : IRequestHandler<GetBrokerPurchaseRequestsQuery, Result<List<PurchaseListItemDto>>>
    {
        private readonly IBrokerRepository _brokerRepository;
        private readonly ITransactionsReadDbContext _read;

        public GetBrokerPurchaseRequestsHandler(IBrokerRepository brokerRepository, ITransactionsReadDbContext read)
        {
            _brokerRepository = brokerRepository;
            _read = read;
        }

        public async Task<Result<List<PurchaseListItemDto>>> Handle(GetBrokerPurchaseRequestsQuery request, CancellationToken ct)
        {
            if (!long.TryParse(request.UserId, out long userId))
                return Result<List<PurchaseListItemDto>>.Failure<List<PurchaseListItemDto>>(
                    Error.Create("Auth.InvalidUser", "شناسه کاربر نامعتبر است."));

            var broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId), ct);
            if (broker is null)
                return Result<List<PurchaseListItemDto>>.Failure<List<PurchaseListItemDto>>(
                    Error.Create("Broker.NotFound", "پروفایل کارگزاری شما یافت نشد."));

            var items = await (
                from tx in _read.Transactions
                where tx.BrokerId == broker.Id.Value
                join o in _read.Offerings on tx.OfferingId equals o.Id.Value into offs
                from o in offs.DefaultIfEmpty()
                join buyer in _read.Customers on tx.BuyerId equals buyer.Id.Value into buyers
                from buyer in buyers.DefaultIfEmpty()
                orderby tx.CreatedAt descending
                select new PurchaseListItemDto(
                    tx.Id.Value,
                    tx.OfferingId,
                    o != null ? o.ProductType.Name : "—",
                    buyer != null ? buyer.Name + " " + buyer.LastName : null,
                    tx.Quantity,
                    tx.TotalAmount.Amount,
                    (int)tx.Status,
                    tx.EscrowReference,
                    tx.CreatedAt)
            ).ToListAsync(ct);

            return Result.Success(items);
        }
    }
}
