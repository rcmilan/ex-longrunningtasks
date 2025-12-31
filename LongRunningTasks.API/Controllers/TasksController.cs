using LongRunningTasks.API.IO;
using LongRunningTasks.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Domain.Repositories;

namespace LongRunningTasks.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PostTaskOutput>> Post([FromServices] IRepository<Calculus, Guid> repository, [FromBody] PostTaskInput input)
    {
        var c = new Calculus
        {
            Target = input.Target
        };

        var result = await repository.InsertAsync(c);

        return Ok(new PostTaskOutput(result.Id));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetTaskOutput>> GetStatus([FromServices] IRepository<Calculus, Guid> repository, [FromRoute] Guid id)
    {
        var c = await repository.FindAsync(id);

        if (c is null) return NotFound();

        var result = new GetTaskOutput(c.Status, c.Result);

        return Ok(result);
    }
}
