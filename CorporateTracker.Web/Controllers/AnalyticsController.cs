using System.Threading.Tasks;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Application.Features.Analytics.Queries.GetDashboardStats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateTracker.Web.Controllers;

[Authorize]
public class AnalyticsController : ApiControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
    {
        return await Mediator.Send(new GetDashboardStatsQuery());
    }
}
