using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Interfaces.Repositories._base;
using OficinaOptimus.Infrastructure.Interfaces;
using System.Data;

namespace OficinaOptimus.Infrastructure.Repositories._base
{
    public abstract class BaseRepository<T> : IDelete<T>, IGetAll<T>, IGetById<T>, IInsert<T>, IUpdate<T> where T : class
    {
        private readonly IDatabaseConnection DbConnection;

        public BaseRepository(IDatabaseConnection dbConnection) => DbConnection = dbConnection;

        protected IDbConnection CreateConnection()
        {
            return DbConnection.GetConnection();
        }

        public virtual async Task<bool> Delete(T entity)
        {
            using var connection = CreateConnection();
            return await connection.DeleteAsync(entity);
        }

        public virtual async Task<IEnumerable<T>> GetAll()
        {
            using var connection = CreateConnection();
            return await connection.GetAllAsync<T>();
        }

        public virtual async Task<T?> GetById(int id)
        {
            using var connection = CreateConnection();
            return await connection.GetAsync<T>(id);
        }

        public virtual async Task<bool> Insert(T entity)
        {
            using var connection = CreateConnection();
            return await connection.InsertAsync(entity) > 0;
        }

        public virtual async Task<bool> Update(T entity)
        {
            using var connection = CreateConnection();
            return await connection.UpdateAsync(entity);
        }
    }
}
