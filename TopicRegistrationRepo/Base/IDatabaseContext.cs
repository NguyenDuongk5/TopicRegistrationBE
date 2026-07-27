using System.Data;

namespace TopicRegistration.Repo.Base
{
    public interface IDatabaseContext
    {
        IDbConnection CreateConnection();
    }
}
