namespace TopUpService.Domain.Models;

public class UrgentChargeModel
{
    public required string PhoneNumber { get; init; }
    public required decimal ChargeAmount { get; init; }
}
