using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.DAL;

public interface IUsuariosDal
{
    Task<Usuario?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<Usuario?> GetByUsuarioOrEmailAsync(string usuarioOrEmail, CancellationToken cancellationToken);
    Task<bool> ExistsByUsuarioAsync(string usuario, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task<Usuario> CreateAsync(string usuario, string senhaHash, string email, CancellationToken cancellationToken);
}

