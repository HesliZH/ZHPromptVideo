namespace ZHPromptVideo.Api.Models.DTOs.Get;

public sealed record FitaVhsResponse(
    long Id,
    string CodigoLocal,
    string Conteudo,
    string? Marca,
    int? DuracaoMinutos,
    string? ModoGravacao,
    string? RazaoDigitalizacao,
    string? UrlYoutube,
    string? UrlCapa,
    DateTimeOffset DataCadastro
);

