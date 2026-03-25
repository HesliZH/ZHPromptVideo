using System.ComponentModel.DataAnnotations;
using ZHPromptVideo.Api.Models.Enums;

namespace ZHPromptVideo.Api.Models.DTOs.PostPut;

public sealed class FitaVhsUpsertRequest
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    public required string CodigoLocal { get; set; }

    [Required]
    public required string Conteudo { get; set; }

    [StringLength(50)]
    public string? Marca { get; set; }

    [Range(1, 10000)]
    public int? DuracaoMinutos { get; set; }

    [EnumDataType(typeof(ModoGravacao))]
    public ModoGravacao? ModoGravacao { get; set; }

    public string? RazaoDigitalizacao { get; set; }

    [StringLength(255)]
    public string? UrlYoutube { get; set; }

    [StringLength(255)]
    public string? UrlCapa { get; set; }
}
