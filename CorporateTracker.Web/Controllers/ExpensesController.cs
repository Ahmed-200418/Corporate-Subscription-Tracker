using System;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Application.Features.Expenses.Commands.CreateExpense;
using CorporateTracker.Application.Features.Expenses.Commands.DeleteExpense;
using CorporateTracker.Application.Features.Expenses.Commands.UpdateExpense;
using CorporateTracker.Application.Features.Expenses.Commands.UpdateExpenseStatus;
using CorporateTracker.Application.Features.Expenses.Queries.GetExpensesWithPagination;
using CorporateTracker.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTracker.Web.Controllers;

[Authorize]
public class ExpensesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<ExpenseDto>>> Get([FromQuery] GetExpensesWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create([FromBody] CreateExpenseCommand command)
    {
        var result = await Mediator.Send(command);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExpenseCommand command)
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

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] ExpenseStatus status)
    {
        var result = await Mediator.Send(new UpdateExpenseStatusCommand(id, status));
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await Mediator.Send(new DeleteExpenseCommand(id));
        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }
        return NoContent();
    }
}
