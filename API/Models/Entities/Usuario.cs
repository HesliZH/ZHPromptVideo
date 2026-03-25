namespace ZHPromptVideo.Api.Models.Entities;

public sealed class Usuario
{
    public long Id { get; set; }
    public required string UsuarioNome { get; set; }
    public required string SenhaHash { get; set; }
    public required string Email { get; set; }
    public DateTimeOffset DataCriacao { get; set; }
}

