namespace ZHPromptVideo.Api.Models.DTOs.Get;

public sealed record AuthResponse(UsuarioResponse Usuario, string Token, DateTimeOffset ExpiresAt);

