using PayamakCore;

namespace Notifier.Features.Sms;

public static class ApplicationExtentions
{
    public static void AddSmsFeature(this WebApplicationBuilder builder)
    {
        builder.Services.AddPayamakService();

    }
}
