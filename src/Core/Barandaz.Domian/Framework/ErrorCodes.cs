using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Framework
{
    public static class ErrorCodes
    {
        #region Offering
 // Offering Errors
        public const string OfferingNotReservable = "OFFERING_NOT_RESERVABLE";
        public const string InsufficientWeight = "INSUFFICIENT_WEIGHT";
        public const string BelowMinimumOrder = "BELOW_MINIMUM_ORDER";
        public const string OfferingNotCancelable = "OFFERING_NOT_CANCELABLE";

        #endregion
       
        #region Transaction
   // Transaction Errors
        public const string TransactionNotCancelable = "TRANSACTION_NOT_CANCELABLE";
        public const string CreditLimitExceeded = "CREDIT_LIMIT_EXCEEDED";
        public const string InvalidQuantity = "INVALID_QUANTITY";
        public const string InvalidSettlementWindow = "INVALID_SETTLEMENT_WINDOW";
        public const string InvalidTransactionStatus = "INVALID_TRANSACTION_STATUS";
        #endregion
     

        #region [-EscrowAccount-]
        //EscrowAccount
        public const string InvalidBuyer = "ESCROW_INVALID_BUYER";
        public const string InvalidSeller = "ESCROW_INVALID_SELLER";
        public const string BuyerSellerSame = "ESCROW_BUYER_SELLER_SAME";
        public const string InvalidAmount = "ESCROW_INVALID_AMOUNT";
        public const string InvalidStatusTransition = "ESCROW_INVALID_STATUS_TRANSITION";
        #endregion

        #region General
 // General
        public const string NotFound = "NOT_FOUND";
        public const string InvalidOperation = "INVALID_OPERATION";
        public const string InvalidId = "INVALID_ID";

        #endregion

        #region [-CreditLine]
       public const string InvalidLimit = "CREDIT_INVALID_LIMIT";
        public const string InsufficientCredit = "CREDIT_INSUFFICIENT";
        public const string InvalidConsume = "CREDIT_INVALID_CONSUME";
        public const string InvalidRelease = "CREDIT_INVALID_RELEASE";
        public const string NotActive = "CREDIT_NOT_ACTIVE";
         #endregion

    }
}
