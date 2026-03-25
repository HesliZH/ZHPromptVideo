using System.Data;

namespace ZHPromptVideo.Api.DAL;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

