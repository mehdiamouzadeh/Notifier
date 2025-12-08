using Microsoft.EntityFrameworkCore;
using Notifier.Features.Sms.Providers;
using PayamakCore;

namespace Notifier.Features.Sms;

public static class SmsApplicationExtentions
{
    public const string ConnectionStringHost = "MongoDbSettings:Host";
    public const string ConnectionStringDatabaseName = "MongoDbSettings:DatabaseName";

    public static void AddSmsFeature(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration.Get<EmailOptions>();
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

        builder.Services.AddScoped<SmsService>();
        builder.Services.AddScoped<ISmsProvider, KavehnegarSmsProvider>();
        builder.Services.AddScoped<ISmsProvider, FaraPayamakSmsProvider>();
        builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
        builder.Services.AddPayamakService();
        //builder.Services.AddHostedService<SmsInquiryHostedService>();
    }
}
