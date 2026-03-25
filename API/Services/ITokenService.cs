using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.Services;

public interface ITokenService
{
    (string token, DateTimeOffset expiresAt) GenerateToken(Usuario usuario);
}

