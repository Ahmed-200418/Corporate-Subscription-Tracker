using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace CorporateTracker.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body)
    {
        _logger.LogInformation("MOCK EMAIL SENT TO: {To}\nSUBJECT: {Subject}\nBODY:\n{Body}\n-----------------------------------------",
            to, subject, body);
        return Task.CompletedTask;
    }
}
