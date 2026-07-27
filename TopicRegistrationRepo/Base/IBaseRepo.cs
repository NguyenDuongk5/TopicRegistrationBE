using System.Data;

namespace TopicRegistration.Repo.Base
{
    public interface IBaseRepo
    {
        IDbConnection Connection { get; }
    }
}