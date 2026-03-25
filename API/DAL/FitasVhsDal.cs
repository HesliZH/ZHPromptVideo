using Dapper;
using ZHPromptVideo.Api.Models.Entities;

namespace ZHPromptVideo.Api.DAL;

public sealed class FitasVhsDal(IDbConnectionFactory connectionFactory) : IFitasVhsDal
{
    public async Task<FitaVhs?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        const string sql = """
            select
                id,
                codigo_local as "CodigoLocal",
                conteudo as "Conteudo",
                marca as "Marca",
                duracao_minutos as "DuracaoMinutos",
                modo_gravacao as "ModoGravacao",
                razao_digitalizacao as "RazaoDigitalizacao",
                url_youtube as "UrlYoutube",
                url_capa as "UrlCapa",
                data_cadastro as "DataCadastro"
            from fitas_vhs
            where id = @id
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<FitaVhs>(
            new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken)
        );
    }

    public async Task<FitaVhs?> GetByCodigoLocalAsync(string codigoLocal, CancellationToken cancellationToken)
    {
        const string sql = """
            select
                id,
                codigo_local as "CodigoLocal",
                conteudo as "Conteudo",
                marca as "Marca",
                duracao_minutos as "DuracaoMinutos",
                modo_gravacao as "ModoGravacao",
                razao_digitalizacao as "RazaoDigitalizacao",
                url_youtube as "UrlYoutube",
                url_capa as "UrlCapa",
                data_cadastro as "DataCadastro"
            from fitas_vhs
            where codigo_local = @codigoLocal
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<FitaVhs>(
            new CommandDefinition(sql, new { codigoLocal }, cancellationToken: cancellationToken)
        );
    }

    public async Task<IReadOnlyList<FitaVhs>> ListAsync(string? search, int limit, int offset, CancellationToken cancellationToken)
    {
        var sql = """
            select
                id,
                codigo_local as "CodigoLocal",
                conteudo as "Conteudo",
                marca as "Marca",
                duracao_minutos as "DuracaoMinutos",
                modo_gravacao as "ModoGravacao",
                razao_digitalizacao as "RazaoDigitalizacao",
                url_youtube as "UrlYoutube",
                url_capa as "UrlCapa",
                data_cadastro as "DataCadastro"
            from fitas_vhs
            """;

        object parameters;
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += """

            where to_tsvector('portuguese', conteudo) @@ plainto_tsquery('portuguese', @search)
            order by ts_rank(to_tsvector('portuguese', conteudo), plainto_tsquery('portuguese', @search)) desc, id desc
            limit @limit offset @offset
            """;

            parameters = new { search, limit, offset };
        }
        else
        {
            sql += """

            order by id desc
            limit @limit offset @offset
            """;

            parameters = new { limit, offset };
        }

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<FitaVhs>(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken)
        );

        return rows.AsList();
    }

    public async Task<FitaVhs> CreateAsync(FitaVhs fita, CancellationToken cancellationToken)
    {
        const string sql = """
            insert into fitas_vhs
                (codigo_local, conteudo, marca, duracao_minutos, modo_gravacao, razao_digitalizacao, url_youtube, url_capa)
            values
                (@CodigoLocal, @Conteudo, @Marca, @DuracaoMinutos, @ModoGravacao, @RazaoDigitalizacao, @UrlYoutube, @UrlCapa)
            returning
                id,
                codigo_local as "CodigoLocal",
                conteudo as "Conteudo",
                marca as "Marca",
                duracao_minutos as "DuracaoMinutos",
                modo_gravacao as "ModoGravacao",
                razao_digitalizacao as "RazaoDigitalizacao",
                url_youtube as "UrlYoutube",
                url_capa as "UrlCapa",
                data_cadastro as "DataCadastro"
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<FitaVhs>(
            new CommandDefinition(sql, fita, cancellationToken: cancellationToken)
        );
    }

    public async Task<FitaVhs?> UpdateAsync(long id, FitaVhs fita, CancellationToken cancellationToken)
    {
        const string sql = """
            update fitas_vhs
            set
                codigo_local = @CodigoLocal,
                conteudo = @Conteudo,
                marca = @Marca,
                duracao_minutos = @DuracaoMinutos,
                modo_gravacao = @ModoGravacao,
                razao_digitalizacao = @RazaoDigitalizacao,
                url_youtube = @UrlYoutube,
                url_capa = @UrlCapa
            where id = @id
            returning
                id,
                codigo_local as "CodigoLocal",
                conteudo as "Conteudo",
                marca as "Marca",
                duracao_minutos as "DuracaoMinutos",
                modo_gravacao as "ModoGravacao",
                razao_digitalizacao as "RazaoDigitalizacao",
                url_youtube as "UrlYoutube",
                url_capa as "UrlCapa",
                data_cadastro as "DataCadastro"
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<FitaVhs>(
            new CommandDefinition(sql, new
            {
                id,
                fita.CodigoLocal,
                fita.Conteudo,
                fita.Marca,
                fita.DuracaoMinutos,
                fita.ModoGravacao,
                fita.RazaoDigitalizacao,
                fita.UrlYoutube,
                fita.UrlCapa
            }, cancellationToken: cancellationToken)
        );
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        const string sql = "delete from fitas_vhs where id = @id";

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.ExecuteAsync(
            new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken)
        );

        return rows > 0;
    }
}
