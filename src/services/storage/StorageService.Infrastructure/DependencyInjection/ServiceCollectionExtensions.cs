using Flowgent.StorageService.Application.Abstractions;
using Flowgent.StorageService.Infrastructure.FileSystem;
using Flowgent.StorageService.Infrastructure.Persistence;
using Flowgent.StorageService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Flowgent.StorageService.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStorageInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("StorageDatabase");
        var rootPath = configuration["Storage:RootPath"] ?? "storage-uploads";

        services.AddDbContext<StorageDbContext>(options =>
        {
            options.UseNpgsql(connectionString)
                   .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<StorageDbContext>());
        services.AddScoped<IStorageRepository, StorageRepository>();
        services.AddSingleton<IFileStorage>(_ => new FileSystemStorage(rootPath));

        return services;
    }
}
