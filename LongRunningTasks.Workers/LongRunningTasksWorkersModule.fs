namespace LongRunningTasks.Workers

open Volo.Abp.Modularity
open Volo.Abp.Autofac

[<DependsOn(
    typeof<AbpAutofacModule>,
    typeof<LongRunningTasks.Domain.LongRunningTasksDomainModule>
)>]

type LongRunningTasksWorkersModule()
    = inherit AbpModule()