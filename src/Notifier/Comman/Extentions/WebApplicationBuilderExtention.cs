

namespace Notifier.Comman.Extentions
{
    public static class WebApplicationBuilderExtention
    {
        public static void ConfigureBroker(this IHostApplicationBuilder builder)
        {
            builder.Services.AddMassTransit(configure =>
            {
                var brokerConfig = builder.Configuration.GetSection(BrokerOptions.SectionName)
                                                        .Get<BrokerOptions>();
                if (brokerConfig is null)
                {
                    throw new ArgumentNullException(nameof(BrokerOptions));
                }

                configure.AddConsumers(Assembly.GetExecutingAssembly());
                configure.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(brokerConfig.Host, hostConfigure =>
                    {
                        hostConfigure.Username(brokerConfig.Username);
                        hostConfigure.Password(brokerConfig.Password);
                    });

                    cfg.ConfigureEndpoints(context);
                });
            });
        }


        public static void ConfigureAppSettings(this WebApplicationBuilder builder)
        {
            //استفاده در سرویس های دیگه بعد از پر کردن مفادیر کلاس از کانفیگور
            builder.Services.Configure<NotifierOptions>(builder.Configuration);
        }
    }
}
