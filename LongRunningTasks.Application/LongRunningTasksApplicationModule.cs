using LongRunningTasks.Domain;
using LongRunningTasks.EntityFrameworkCore;
using LongRunningTasks.Workers;
using Volo.Abp.Modularity;

namespace LongRunningTasks.Application;

[DependsOn(
    typeof(LongRunningTasksDomainModule),
    typeof(LongRunningTasksWorkersModule),
    typeof(LongRunningTasksEntityFrameworkCoreModule)
    )]
public class LongRunningTasksApplicationModule : AbpModule
{

}
