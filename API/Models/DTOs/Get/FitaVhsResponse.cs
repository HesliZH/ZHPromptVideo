namespace ZHPromptVideo.Api.Models.DTOs.Get;

using ZHPromptVideo.Api.Models.Enums;

public sealed record FitaVhsResponse(
    long Id,
    string CodigoLocal,
    string Conteudo,
    string? Marca,
    int? DuracaoMinutos,
    ModoGravacao? ModoGravacao,
    string? RazaoDigitalizacao,
    string? UrlYoutube,
    string? UrlCapa,
    DateTimeOffset DataCadastro
);
