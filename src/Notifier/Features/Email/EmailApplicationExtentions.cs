using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notifier.Features.Sms.Providers;

namespace Notifier.Features.Email;

public static class EmailApplicationExtentions
{
    public const string ConnectionStringHost = "MongoDbSettings:Host";
    public const string ConnectionStringDatabaseName = "MongoDbSettings:DatabaseName";

    public static void AddEmailFeature(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<EmailDbContext>(configure =>
        {
            var hostName = builder.Configuration[ConnectionStringHost];
            if (hostName is null)
                throw new ArgumentNullException(nameof(hostName));
            var databaseName = builder.Configuration[ConnectionStringDatabaseName];
            if (databaseName is null)
                throw new ArgumentNullException(nameof(databaseName));
            
            configure.UseMongoDB(hostName,databaseName);
        });
        builder.Services.AddScoped<EmailService>();
        builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
        var mailServerHostPort =   Convert.ToInt32(builder.Configuration[$"{EmailOptions.SectionName}:Port"]);
        var defaultSender = builder.Configuration[$"{EmailOptions.SectionName}:Sender"];
        var mailServerHost = builder.Configuration[$"{EmailOptions.SectionName}:Host"];
        var mailServerUsername = builder.Configuration[$"{EmailOptions.SectionName}:UserName"];
        var mailServerPassword = builder.Configuration[$"{EmailOptions.SectionName}:Password"];
        builder.Services.AddFluentEmail(defaultSender)
        .AddSmtpSender(mailServerHost, mailServerHostPort,mailServerUsername,mailServerPassword);
    }

    public static void UseEmailFeatue(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/email");
        group.MapPost("/email", async (EmailService email) =>
        {
            await email.SendAsync("amoozade.mehi78@gmail.com", "TestEmailsubject", "test body");
        });
        group.MapGet(pattern: "/email/tracking/{track_id}",
            async ([FromRoute(Name = "track_id")] string trackId,
                   EmailService smsService) =>
            {
                await smsService.OpenedAsync(trackId);
            });
    }
}
