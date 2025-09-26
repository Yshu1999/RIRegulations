
using RegulationsMvc.Models;

namespace RegulationsMvc.Services;

public interface IRegulationsApiClient
{
    Task<IReadOnlyList<RegulationsViewModel>> GetRegulationsAsync(
        string typeOfRules,
        int organizationId,
        string? keyword,
        CancellationToken cancellationToken = default);
}
