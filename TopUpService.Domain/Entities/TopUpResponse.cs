namespace TopUpService.Domain.Entities;

public class TopUpResponse
{
#pragma warning disable CS8618 
    public TopUpResponse()
#pragma warning restore CS8618 
    {
        CreatedAt = DateTime.Now;
    }
    public TopUpResponse(string requestId, string phoneNumber, decimal chargeAmount) : this()
    {
        RequestId = requestId;
        PhoneNumber = phoneNumber;
        ChargeAmount = chargeAmount;
    }
    public long Id { get; private set; }
    public string RequestId { get; private set; }
    public string PhoneNumber { get; private set; }
    public decimal ChargeAmount { get; private set; }
    public DateTime CreatedAt { get; set; }
}
