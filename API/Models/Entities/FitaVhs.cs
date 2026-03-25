using ZHPromptVideo.Api.Models.Enums;

namespace ZHPromptVideo.Api.Models.Entities;

public sealed class FitaVhs
{
    public long Id { get; set; }
    public required string CodigoLocal { get; set; }
    public required string Conteudo { get; set; }
    public string? Marca { get; set; }
    public int? DuracaoMinutos { get; set; }
    public ModoGravacao? ModoGravacao { get; set; }
    public string? RazaoDigitalizacao { get; set; }
    public string? UrlYoutube { get; set; }
    public string? UrlCapa { get; set; }
    public DateTimeOffset DataCadastro { get; set; }
}
