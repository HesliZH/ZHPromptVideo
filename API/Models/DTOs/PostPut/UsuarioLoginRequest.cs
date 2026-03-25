using System.ComponentModel.DataAnnotations;

namespace ZHPromptVideo.Api.Models.DTOs.PostPut;

public sealed class UsuarioLoginRequest
{
    [Required]
    [StringLength(255)]
    public required string UsuarioOuEmail { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 6)]
    public required string Senha { get; set; }
}

