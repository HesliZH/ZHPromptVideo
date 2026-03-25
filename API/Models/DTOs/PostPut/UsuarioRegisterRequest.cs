using System.ComponentModel.DataAnnotations;

namespace ZHPromptVideo.Api.Models.DTOs.PostPut;

public sealed class UsuarioRegisterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public required string Usuario { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 6)]
    public required string Senha { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public required string Email { get; set; }
}

