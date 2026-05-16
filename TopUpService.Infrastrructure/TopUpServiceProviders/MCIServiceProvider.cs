using Sharedkernel.Common.Models.Common;
using TopUpService.Domain.Contract;
using TopUpService.Domain.Models;

namespace TopUpService.Infrastrructure.TopUpServiceProviders;

public class MCIServiceProvider : ITopUpSrviceProvider
{
    public Task<ServiceResponse<bool>> UrgentChargeService(UrgentChargeModel chargeModel)
    {
        return Task.FromResult(ServiceResponse<bool>.Success(true, "Charged"));
    }
}
