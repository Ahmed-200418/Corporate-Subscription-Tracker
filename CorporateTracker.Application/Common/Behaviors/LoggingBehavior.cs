using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using MediatR.Pipeline;
using Microsoft.Extensions.Logging;

namespace CorporateTracker.Application.Common.Behaviors;

public class LoggingBehavior<TRequest> : IRequestPreProcessor<TRequest>
    where TRequest : notnull
{
    private readonly ILogger<TRequest> _logger;
    private readonly ICurrentUserService _currentUserService;

    public LoggingBehavior(ILogger<TRequest> logger, ICurrentUserService currentUserService)
    {
        _logger = logger;
        _currentUserService = currentUserService;
    }

    public Task Process(TRequest request, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _currentUserService.UserId ?? string.Empty;
        var userEmail = _currentUserService.UserEmail ?? string.Empty;

        _logger.LogInformation("CorporateTracker Request: {Name} {@UserId} {@UserEmail} {@Request}",
            requestName, userId, userEmail, request);

        return Task.CompletedTask;
    }
}
