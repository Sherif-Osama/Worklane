using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Worklane.Application.Features.Tasks.TaskDependency.Commands.AddTaskDependency;
using Worklane.Application.Features.Tasks.TaskDependency.Commands.DeleteTaskDependency;
using Worklane.Application.Features.Tasks.TaskDependency.Queries.GetTaskDependencies;

namespace Worklane.Api.Controllers.Tasks
{
    [Route("api/tasks")]
    [ApiController]
    [Authorize]
    public class TaskDependenciesController(ISender sender) : ControllerBase
    {
        [HttpPost("{taskId:long}/dependencies")]
        public async Task<ActionResult<long>> AddTaskDependency(long taskId, [FromBody] AddTaskDependencyRequest request,
         CancellationToken cancellationToken)
        {
            var dependencyId = await sender.Send(new AddTaskDependencyCommand(taskId, request.DependsOnTaskId), cancellationToken);

            return Ok(dependencyId);
        }

        [HttpDelete("{taskId:long}/dependencies/{dependencyId:long}")]
        public async Task<IActionResult> DeleteTaskDependency(long taskId, long dependencyId, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteTaskDependencyCommand(taskId, dependencyId), cancellationToken);

            return NoContent();
        }

        [HttpGet("{taskId:long}/dependencies")]
        public async Task<ActionResult<GetTaskDependenciesResponse>> GetTaskDependencies(long taskId,
         [FromQuery] GetTaskDependenciesRequest request, CancellationToken cancellationToken)
        {
            var response = await sender.Send(new GetTaskDependenciesQuery(taskId, request.Page, request.PageSize),
                cancellationToken);

            return Ok(response);
        }
    }
}