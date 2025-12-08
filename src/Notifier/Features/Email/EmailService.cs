using FluentEmail.Core;
using Microsoft.Extensions.Options;
using Notifier.Features.Email.Models;
using Notifier.Features.Sms;

namespace Notifier.Features.Email;

public class EmailService(IOptions<EmailOptions> options,
    ILogger<EmailService> logger,
    EmailDbContext emilDbContext
    ,IFluentEmail fluentEmail)
{
    private readonly EmailOptions _options = options.Value;
    private readonly ILogger<EmailService> _logger = logger;
    private readonly EmailDbContext _emilDbContext = emilDbContext;
    private readonly IFluentEmail _fluentEmail = fluentEmail;

    public async Task<bool> SendAsync(string emailAddress,string subject,string body)
    {
        var trackId = Guid.NewGuid().ToString();
        var trackingUrl = $"{_options.TrackingUrl}{trackId}";

        body = body + $"<img src=\"{trackingUrl}\" width=\"1\" height=\"1\" />";
        var email = _fluentEmail
            .To(emailAddress)
            .Subject(subject) 
            .Body(body,isHtml:true);
        try
        {
            var response =  await email.SendAsync();
            if (!response.Successful)
                throw new Exception(string.Join(",",response.ErrorMessages));

            var emailTrace = EmailTrace.Create(_options.Sender,trackId,emailAddress,subject,body);
            _emilDbContext.EmailTraces.Add(emailTrace);
            await _emilDbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Cant send email.");
            return false;
            
        }
    }

    public async Task OpenedAsync(string trackId)
    {
        var trace = _emilDbContext.EmailTraces
            .FirstOrDefault(x => x.TrackId == trackId);

        if (trace is null)
            throw new Exception(message: $"Failed to open {trackId}");

        trace.Status = EmailTraceStatus.Opened;
        await _emilDbContext.SaveChangesAsync();
    }
}