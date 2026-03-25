using ZHPromptVideo.Api.Models.DTOs.Get;
using ZHPromptVideo.Api.Models.DTOs.PostPut;

namespace ZHPromptVideo.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(UsuarioRegisterRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> LoginAsync(UsuarioLoginRequest request, CancellationToken cancellationToken);
}

