
using Kavenegar;
using Kavenegar.Core.Exceptions;
using Microsoft.Extensions.Options;

namespace Notifier.Features.Sms.Providers
{
    public class KavehnegarSmsProvider(IOptions<SmsOptions> smsOptions,ILogger<KavehnegarSmsProvider> logger) : ISmsProvider
    {
        private readonly KavehNegarOptions _options = smsOptions.Value.KavehNegar;
        public string Name => "Kavehnegar";
        private readonly static List<int> SucceedSendStatus = [1, 2, 4, 5];
        private readonly ILogger _logger = logger;

        public async Task<ProviderServiceResult> Send(string mobile, string message)
        {
            try
            {
                var api = new KavenegarApi(_options.ApiKey);
                var result = await api.Send(_options.SenderNumber, mobile, message);
                if (SucceedSendStatus.Exists(x => x == result.Status))
                    return new ProviderServiceResult(IsSuccessful: true, InquiryId: result.Messageid.ToString());

                throw new ProviderSendSmsException(Name);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kavehnegar exception on sending sms.");
                return new ProviderServiceResult(IsSuccessful: false, InquiryId: string.Empty);

            }


        }
    }
}
