namespace ZHPromptVideo.Api.Models.DTOs.Get;

public sealed record UsuarioResponse(long Id, string Usuario, string Email, DateTimeOffset DataCriacao);

