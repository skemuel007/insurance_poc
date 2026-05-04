using InsuranceApp.Application.Features.Policies.Commands.CreatePolicy;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoliciesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreatePolicy([FromBody] CreatePolicyCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.Error);
        return CreatedAtAction(nameof(CreatePolicy), new { id = result.Value }, result.Value);
    }
}
