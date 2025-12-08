
using MassTransit.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Notifier.Features.Sms;

public class SmsInquiryHostedService : IHostedService
{
    private readonly ILogger<SmsInquiryHostedService> _logger;
    private readonly SmsService _smsService;
    private readonly IOptions<EmailOptions> _options; 
    private readonly EmailDbContext _smsDbContext;

    public SmsInquiryHostedService(IServiceScopeFactory serviceScopeFactory, ILogger<SmsInquiryHostedService> logger, IOptions<EmailOptions> options)
    {
        _logger = logger;
        _options = options;
        var scoped = serviceScopeFactory.CreateScope();
        _smsDbContext = scoped.ServiceProvider.GetRequiredService<EmailDbContext>();
        _smsService = scoped.ServiceProvider.GetRequiredService<SmsService>();
    }
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Job Sms inquiry is UP!");
        while (true)
        {
            await Inquiring();
            await Task.Delay(_options.Value.InquiryPeriodSeconds * 1000);
        }
    }

    private async Task Inquiring()
    {
        var requiredInquiries = await _smsDbContext.SmsTraces.Where(x => x.Status == Models.SmsTraceStatus.Inquiry).ToListAsync();

        foreach (var trace in requiredInquiries)
        {
            trace.Status = await _smsService.Inquiry(trace);
        }
        await _smsDbContext.SaveChangesAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Job Sms inquiry is Down!");
        return Task.CompletedTask;
    }
}
