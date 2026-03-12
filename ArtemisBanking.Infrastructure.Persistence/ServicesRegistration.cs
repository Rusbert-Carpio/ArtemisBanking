using ArtemisBanking.Core.Domain.SharedInterfaces;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using ArtemisBanking.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArtemisBanking.Infrastructure.Persistence
{
    public static class ServicesRegistration
    {
        public static void AddPersistenceLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            #region Contexts
            if (config.GetValue<bool>("UseInMemoryDatabase"))
            {
                services.AddDbContext<ArtemisBankingDbContext>(opt =>
                    opt.UseInMemoryDatabase("AppDb"));
            }
            else
            {
                var connectionString = config.GetConnectionString("DefaultConnection");
                services.AddDbContext<ArtemisBankingDbContext>(opt =>
                    opt.UseSqlServer(connectionString,
                    m => m.MigrationsAssembly(typeof(ArtemisBankingDbContext).Assembly.FullName)));
            }
            #endregion

            #region Repositories IOC
            services.AddTransient(typeof(IRepository<>), typeof(GenericRepository<>));
            services.AddTransient(typeof(IReadRepository<>), typeof(GenericRepository<>));
            services.AddTransient<IRepositoryFactory, RepositoryFactory>();
            #endregion
        }
    }
}
