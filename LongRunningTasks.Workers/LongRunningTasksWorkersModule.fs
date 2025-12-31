namespace LongRunningTasks.Workers

open Volo.Abp.Modularity
open Volo.Abp.Autofac
open Volo.Abp.EventBus.Kafka
open Volo.Abp.Kafka

[<DependsOn(
    typeof<AbpAutofacModule>,
    typeof<AbpEventBusKafkaModule>,
    typeof<LongRunningTasks.Domain.LongRunningTasksDomainModule>
)>]

type LongRunningTasksWorkersModule()
    = inherit AbpModule()
    
        override this.ConfigureServices(context) =
            this.Configure<AbpKafkaOptions>(fun (options: AbpKafkaOptions) ->
                options.Connections.["Default"].BootstrapServers <- "localhost:9092"
            )

            this.Configure<AbpKafkaEventBusOptions>(fun (options: AbpKafkaEventBusOptions) ->
                options.GroupId <- "long-running-tasks-group"
                options.TopicName <- "long-running-tasks-topic"
            )
