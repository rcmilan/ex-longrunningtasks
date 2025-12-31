namespace LongRunningTasks.Workers.EventHandlers

open Volo.Abp.Uow
open Volo.Abp.EventBus.Distributed
open LongRunningTasks.Domain.Events
open Volo.Abp.DependencyInjection
open System.Threading.Tasks

type CalculatePiNumberEventHandler() =
    interface IDistributedEventHandler<CalculatePiNumberEvent> with

        [<UnitOfWork>]
        member _.HandleEventAsync(eventData) =
            // lógica com repositórios
            Task.CompletedTask

    interface ITransientDependency