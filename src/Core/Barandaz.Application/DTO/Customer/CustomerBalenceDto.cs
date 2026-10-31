namespace Barandaz.Application.DTO.Customer
{
    public class CustomerBalanceDto
    {
        public decimal Balance { get; set; }
        public string Currency { get; set; } = "IRR";
    }
}