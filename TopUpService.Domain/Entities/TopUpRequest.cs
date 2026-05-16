namespace TopUpService.Domain.Entities;

public class TopUpRequest
{

#pragma warning disable CS8618 
    private TopUpRequest()
#pragma warning restore CS8618 
    {
        CreatedAt = DateTime.Now;
    }

    public TopUpRequest(string requestId, string phoneNumber, decimal chargeAmount) : this()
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
