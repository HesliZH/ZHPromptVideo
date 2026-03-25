using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.DAL;

public interface IFitasVhsDal
{
    Task<FitaVhs?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<FitaVhs?> GetByCodigoLocalAsync(string codigoLocal, CancellationToken cancellationToken);
    Task<IReadOnlyList<FitaVhs>> ListAsync(string? search, int limit, int offset, CancellationToken cancellationToken);
    Task<FitaVhs> CreateAsync(FitaVhs fita, CancellationToken cancellationToken);
    Task<FitaVhs?> UpdateAsync(long id, FitaVhs fita, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
}

