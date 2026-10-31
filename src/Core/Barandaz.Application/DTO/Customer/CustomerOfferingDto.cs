using Barandaz.Domian.Offering;

public class CustomerOfferingDto
{
    public string Id { get; set; }

    public string ProductName { get; set; }

    public string amount { get; set; }

    public decimal Price { get; set; }

    public DateTime createDate { get; set; }

    public OfferingStatus status { get; set; }

    public string? SupplierBrokerId { get; set; }

    public string? SupplierBrokerName { get; set; }
}