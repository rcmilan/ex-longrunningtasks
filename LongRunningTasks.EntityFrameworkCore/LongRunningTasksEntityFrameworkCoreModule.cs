using LongRunningTasks.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace LongRunningTasks.EntityFrameworkCore;

[DependsOn(
    typeof(LongRunningTasksDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class LongRunningTasksEntityFrameworkCoreModule : AbpModule
{
    public override Task ConfigureServicesAsync(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<LongRunningTasksDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });

        var sqliteConnection = CreateDatabaseAndGetConnection();

        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(configurationContext =>
            {
                configurationContext.UseSqlite(sqliteConnection);
            });
        });

        return base.ConfigureServicesAsync(context);
    }

    private static SqliteConnection CreateDatabaseAndGetConnection()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LongRunningTasksDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new LongRunningTasksDbContext(options))
        {
            context.GetService<IRelationalDatabaseCreator>().CreateTables();
        }

        return connection;
    }
}
