using ZHPromptVideo.Api.DAL;
using ZHPromptVideo.Api.Models.DTOs.Get;
using ZHPromptVideo.Api.Models.DTOs.PostPut;
using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.Services;

public sealed class FitasVhsService(IFitasVhsDal fitasDal) : IFitasVhsService
{
    public async Task<FitaVhsResponse?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var fita = await fitasDal.GetByIdAsync(id, cancellationToken);
        return fita is null ? null : Map(fita);
    }

    public async Task<FitaVhsResponse?> GetByCodigoLocalAsync(string codigoLocal, CancellationToken cancellationToken)
    {
        var fita = await fitasDal.GetByCodigoLocalAsync(codigoLocal, cancellationToken);
        return fita is null ? null : Map(fita);
    }

    public async Task<IReadOnlyList<FitaVhsResponse>> ListAsync(string? search, int limit, int offset, CancellationToken cancellationToken)
    {
        var rows = await fitasDal.ListAsync(search, limit, offset, cancellationToken);
        return rows.Select(Map).ToArray();
    }

    public async Task<FitaVhsResponse> CreateAsync(FitaVhsUpsertRequest request, CancellationToken cancellationToken)
    {
        var fita = new FitaVhs
        {
            Id = 0,
            CodigoLocal = request.CodigoLocal,
            Conteudo = request.Conteudo,
            Marca = request.Marca,
            DuracaoMinutos = request.DuracaoMinutos,
            ModoGravacao = request.ModoGravacao,
            RazaoDigitalizacao = request.RazaoDigitalizacao,
            UrlYoutube = request.UrlYoutube,
            UrlCapa = request.UrlCapa
        };

        var created = await fitasDal.CreateAsync(fita, cancellationToken);
        return Map(created);
    }

    public async Task<FitaVhsResponse?> UpdateAsync(long id, FitaVhsUpsertRequest request, CancellationToken cancellationToken)
    {
        var fita = new FitaVhs
        {
            Id = id,
            CodigoLocal = request.CodigoLocal,
            Conteudo = request.Conteudo,
            Marca = request.Marca,
            DuracaoMinutos = request.DuracaoMinutos,
            ModoGravacao = request.ModoGravacao,
            RazaoDigitalizacao = request.RazaoDigitalizacao,
            UrlYoutube = request.UrlYoutube,
            UrlCapa = request.UrlCapa
        };

        var updated = await fitasDal.UpdateAsync(id, fita, cancellationToken);
        return updated is null ? null : Map(updated);
    }

    public Task<bool> DeleteAsync(long id, CancellationToken cancellationToken) =>
        fitasDal.DeleteAsync(id, cancellationToken);

    private static FitaVhsResponse Map(FitaVhs fita) =>
        new(
            fita.Id,
            fita.CodigoLocal,
            fita.Conteudo,
            fita.Marca,
            fita.DuracaoMinutos,
            fita.ModoGravacao,
            fita.RazaoDigitalizacao,
            fita.UrlYoutube,
            fita.UrlCapa,
            fita.DataCadastro
        );
}

