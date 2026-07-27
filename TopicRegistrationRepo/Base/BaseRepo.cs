using Dapper;
using System.Data;

namespace TopicRegistration.Repo.Base
{
    public abstract class BaseRepo : IBaseRepo
    {
        protected readonly IDatabaseContext _context;

        protected BaseRepo(IDatabaseContext context)
        {
            _context = context;
        }

        public IDbConnection Connection
        {
            get
            {
                return _context.CreateConnection();
            }
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? param = null,
            IDbTransaction? transaction = null)
        {
            return await Connection.QueryAsync<T>(
                sql,
                param,
                transaction);
        }

        protected async Task<T?> QueryFirstAsync<T>(
            string sql,
            object? param = null,
            IDbTransaction? transaction = null)
        {
            return await Connection.QueryFirstOrDefaultAsync<T>(
                sql,
                param,
                transaction);
        }

        protected async Task<int> ExecuteAsync(
            string sql,
            object? param = null,
            IDbTransaction? transaction = null)
        {
            return await Connection.ExecuteAsync(
                sql,
                param,
                transaction);
        }

        protected async Task<T> ExecuteScalarAsync<T>(
            string sql,
            object? param = null)
        {
            return await Connection.ExecuteScalarAsync<T>(sql, param);
        }

        protected async Task<SqlMapper.GridReader> QueryMultipleAsync(
            string sql,
            object? param = null)
        {
            return await Connection.QueryMultipleAsync(sql, param);
        }
    }
}
