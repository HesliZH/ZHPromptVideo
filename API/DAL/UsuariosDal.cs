using Dapper;
using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.DAL;

public sealed class UsuariosDal(IDbConnectionFactory connectionFactory) : IUsuariosDal
{
    public async Task<Usuario?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        const string sql = """
            select
                id,
                usuario as "UsuarioNome",
                senha as "SenhaHash",
                email as "Email",
                data_criacao as "DataCriacao"
            from usuarios
            where id = @id
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Usuario>(
            new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken)
        );
    }

    public async Task<Usuario?> GetByUsuarioOrEmailAsync(string usuarioOrEmail, CancellationToken cancellationToken)
    {
        const string sql = """
            select
                id,
                usuario as "UsuarioNome",
                senha as "SenhaHash",
                email as "Email",
                data_criacao as "DataCriacao"
            from usuarios
            where usuario = @usuarioOrEmail or email = @usuarioOrEmail
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Usuario>(
            new CommandDefinition(sql, new { usuarioOrEmail }, cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> ExistsByUsuarioAsync(string usuario, CancellationToken cancellationToken)
    {
        const string sql = "select exists(select 1 from usuarios where usuario = @usuario)";

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { usuario }, cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        const string sql = "select exists(select 1 from usuarios where email = @email)";

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { email }, cancellationToken: cancellationToken)
        );
    }

    public async Task<Usuario> CreateAsync(string usuario, string senhaHash, string email, CancellationToken cancellationToken)
    {
        const string sql = """
            insert into usuarios (usuario, senha, email)
            values (@usuario, @senhaHash, @email)
            returning
                id,
                usuario as "UsuarioNome",
                senha as "SenhaHash",
                email as "Email",
                data_criacao as "DataCriacao"
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<Usuario>(
            new CommandDefinition(sql, new { usuario, senhaHash, email }, cancellationToken: cancellationToken)
        );
    }
}
