using Sharedkernel.Common.Models.Common;
using TopUpService.Domain.Models;

namespace TopUpService.Domain.Contract;

public interface ITopUpSrviceProvider
{

    public Task<ServiceResponse<bool>> UrgentChargeService(UrgentChargeModel chargeModel);
}
