using ArtemisBanking.Core.Domain.SharedInterfaces;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    public class RepositoryFactory : IRepositoryFactory
    {
        private readonly IServiceProvider _services;
        public RepositoryFactory() { }

        public RepositoryFactory(IServiceProvider services)
        {
            this._services = services;
        }

        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class, IDefaultEntity
        {
            var instance = (IRepository<TEntity>)_services.GetService(typeof(IRepository<TEntity>));
            return instance;
        }
    }
}
