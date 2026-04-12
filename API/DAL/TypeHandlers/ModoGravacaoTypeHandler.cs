using System.Data;
using System.Globalization;
using Dapper;
using ZHPromptVideo.Api.Models.Enums;

namespace ZHPromptVideo.Api.DAL.TypeHandlers;

public sealed class ModoGravacaoTypeHandler : SqlMapper.ITypeHandler
{
    public void SetValue(IDbDataParameter parameter, object? value)
    {
        if (value is null || value is DBNull)
        {
            parameter.Value = DBNull.Value;
            parameter.DbType = DbType.Int32;
            return;
        }

        if (value is ModoGravacao modo)
        {
            parameter.Value = (int)modo;
            parameter.DbType = DbType.Int32;
            return;
        }

        parameter.Value = value;
    }

    public object? Parse(Type destinationType, object value)
    {
        if (value is null || value is DBNull)
        {
            return destinationType == typeof(ModoGravacao) ? default(ModoGravacao) : null;
        }

        try
        {
            var intValue = Convert.ToInt32(value, CultureInfo.InvariantCulture);
            if (Enum.IsDefined(typeof(ModoGravacao), intValue))
            {
                return (ModoGravacao)intValue;
            }
        }
        catch
        {
            // Ignora o erro e tenta converter via string como fallback
        }

        var asString = value as string ?? Convert.ToString(value, CultureInfo.InvariantCulture);
        if (string.IsNullOrWhiteSpace(asString))
        {
            return destinationType == typeof(ModoGravacao) ? default(ModoGravacao) : null;
        }

        if (Enum.TryParse<ModoGravacao>(asString, ignoreCase: true, out var parsed))
        {
            return parsed;
        }

        throw new DataException($"ModoGravacao inválido: '{value}'.");
    }
}
