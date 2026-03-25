using Microsoft.AspNetCore.Identity;
using ZHPromptVideo.Api.DAL;
using ZHPromptVideo.Api.Models.DTOs.Get;
using ZHPromptVideo.Api.Models.DTOs.PostPut;
using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.Services;

public sealed class AuthService(
    IUsuariosDal usuariosDal,
    ITokenService tokenService
) : IAuthService
{
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public async Task<AuthResponse> RegisterAsync(UsuarioRegisterRequest request, CancellationToken cancellationToken)
    {
        if (await usuariosDal.ExistsByUsuarioAsync(request.Usuario, cancellationToken))
        {
            throw new InvalidOperationException("Usuário já existe.");
        }

        if (await usuariosDal.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new InvalidOperationException("E-mail já existe.");
        }

        var senhaHash = _passwordHasher.HashPassword(new Usuario
        {
            Id = 0,
            UsuarioNome = request.Usuario,
            SenhaHash = string.Empty,
            Email = request.Email
        }, request.Senha);

        var usuario = await usuariosDal.CreateAsync(request.Usuario, senhaHash, request.Email, cancellationToken);

        var (token, expiresAt) = tokenService.GenerateToken(usuario);
        return new AuthResponse(
            new UsuarioResponse(usuario.Id, usuario.UsuarioNome, usuario.Email, usuario.DataCriacao),
            token,
            expiresAt
        );
    }

    public async Task<AuthResponse> LoginAsync(UsuarioLoginRequest request, CancellationToken cancellationToken)
    {
        var usuario = await usuariosDal.GetByUsuarioOrEmailAsync(request.UsuarioOuEmail, cancellationToken);
        if (usuario is null)
        {
            throw new UnauthorizedAccessException("Credenciais inválidas.");
        }

        var verify = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, request.Senha);
        if (verify is PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Credenciais inválidas.");
        }

        var (token, expiresAt) = tokenService.GenerateToken(usuario);
        return new AuthResponse(
            new UsuarioResponse(usuario.Id, usuario.UsuarioNome, usuario.Email, usuario.DataCriacao),
            token,
            expiresAt
        );
    }
}

