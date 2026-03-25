using ZHPromptVideo.Api.Models.DTOs.Get;
using ZHPromptVideo.Api.Models.DTOs.PostPut;

namespace ZHPromptVideo.Api.Services;

public interface IFitasVhsService
{
    Task<FitaVhsResponse?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<FitaVhsResponse?> GetByCodigoLocalAsync(string codigoLocal, CancellationToken cancellationToken);
    Task<IReadOnlyList<FitaVhsResponse>> ListAsync(string? search, int limit, int offset, CancellationToken cancellationToken);
    Task<FitaVhsResponse> CreateAsync(FitaVhsUpsertRequest request, CancellationToken cancellationToken);
    Task<FitaVhsResponse?> UpdateAsync(long id, FitaVhsUpsertRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
}

