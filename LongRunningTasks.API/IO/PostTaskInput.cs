using LongRunningTasks.Domain.Models;

namespace LongRunningTasks.API.IO;

public record PostTaskInput(int Target);

public record GetTaskOutput(string Status, string Result)
{
    public GetTaskOutput(CalculusStatus status, string result) : this(status.ToString(), result) { }
}
