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
            return;
        }

        if (value is ModoGravacao modo)
        {
            parameter.Value = modo.ToString();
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

        var asString = value as string ?? Convert.ToString(value, CultureInfo.InvariantCulture);
        if (string.IsNullOrWhiteSpace(asString))
        {
            return destinationType == typeof(ModoGravacao) ? default(ModoGravacao) : null;
        }

        if (Enum.TryParse<ModoGravacao>(asString, ignoreCase: true, out var parsed))
        {
            return parsed;
        }

        throw new DataException($"ModoGravacao inválido: '{asString}'.");
    }
}
