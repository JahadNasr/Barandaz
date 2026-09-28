using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer
{
    public sealed class BankAccount : ValueObject
    {
        public string ShebaNumber { get;} // شماره شبا
        public string CardNumber { get;} // شماره کارت
        public string AccountHolderName { get;} // نام صاحب حساب

        private BankAccount() { }
        private BankAccount(string shebaNumber , string cardNumber , string accoumtHolderName) 
        {
            ShebaNumber = shebaNumber;
            CardNumber = cardNumber;
            AccountHolderName = accoumtHolderName;
        }

        public static BankAccount Create(string shebaNumber, string cardNumber, string accoumtHolderName)
        {
            if (
                string.IsNullOrWhiteSpace(shebaNumber) ||
                string.IsNullOrWhiteSpace(cardNumber) ||
                string.IsNullOrWhiteSpace(accoumtHolderName)
            )
                throw new NullReferenceException("شماره شبا، شماره کارت و نام صاحب حساب نمیتوانند خالی باشند");
            shebaNumber = shebaNumber.Trim().ToUpper();

            if (!Regex.IsMatch(shebaNumber, @"^IR[0-9]{24}$"))
                throw new InvalidOperationException("فرمت شماره شبا اشتباه است .");

            if (!Regex.IsMatch(cardNumber, @"^[0-9]{16}$"))
                throw new InvalidOperationException("فرمت شماره کارت نامعتبر است. (۱۶ رقم)");

            if (accoumtHolderName.Trim().Length < 3)
                throw new InvalidOperationException("نام صاحب حساب باید حداقل ۳ کاراکتر باشد.");

            return new BankAccount(shebaNumber, cardNumber, accoumtHolderName);
        }

        public override bool Equals(object? obj)
        {
            return 
                obj is BankAccount x 
                && x.AccountHolderName == AccountHolderName 
                && x.CardNumber == CardNumber
                && x.ShebaNumber == ShebaNumber
                ;
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return AccountHolderName;
            yield return ShebaNumber;
            yield return CardNumber;
        }
    }
}
