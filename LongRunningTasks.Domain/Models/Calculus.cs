using Volo.Abp.Domain.Entities;

namespace LongRunningTasks.Domain.Models;

public class Calculus : IEntity<Guid>
{
    public Guid Id { get; } = Guid.NewGuid();
    public required long Target { get; set; } = 0;
    public List<CalculusStep> Steps { get; } = [];
    public CalculusStatus Status => Steps.Count == Target ? CalculusStatus.Completed : CalculusStatus.InProgress;

    public string Result => Steps.OrderBy(s => s.CompletedAt)
        .Select(s => s.Digit.ToString())
        .Aggregate("", (current, next) => current + next);

    public object?[] GetKeys() => [Id];
}

public record CalculusStep(DateTime CompletedAt, int Digit);

public enum CalculusStatus
{
    InProgress,
    Completed
}