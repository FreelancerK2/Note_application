using System.Data;

namespace NoteApplication.Api.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

