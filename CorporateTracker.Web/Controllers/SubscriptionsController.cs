using System;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Application.Features.Subscriptions.Commands.CreateSubscription;
using CorporateTracker.Application.Features.Subscriptions.Commands.DeleteSubscription;
using CorporateTracker.Application.Features.Subscriptions.Commands.UpdateSubscription;
using CorporateTracker.Application.Features.Subscriptions.Queries.GetSubscriptionsWithPagination;
using CorporateTracker.Application.Features.Subscriptions.Queries.GetUpcomingRenewals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTracker.Web.Controllers;

[Authorize]
public class SubscriptionsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<SubscriptionDto>>> Get([FromQuery] GetSubscriptionsWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<System.Collections.Generic.List<SubscriptionDto>>> GetUpcoming([FromQuery] int daysAhead = 30)
    {
        return await Mediator.Send(new GetUpcomingRenewalsQuery(daysAhead));
    }

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create([FromBody] CreateSubscriptionCommand command)
    {
        var result = await Mediator.Send(command);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSubscriptionCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch.");
        }

        var result = await Mediator.Send(command);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await Mediator.Send(new DeleteSubscriptionCommand(id));
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }
        return NoContent();
    }
}
