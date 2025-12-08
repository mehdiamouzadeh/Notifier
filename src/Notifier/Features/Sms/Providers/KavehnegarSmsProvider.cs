
using Kavenegar;
using Kavenegar.Core.Exceptions;
using Microsoft.Extensions.Options;
using Notifier.Features.Sms.Models;
using System.Reflection;

namespace Notifier.Features.Sms.Providers
{
    public class KavehnegarSmsProvider(IOptions<EmailOptions> smsOptions,ILogger<KavehnegarSmsProvider> logger) : ISmsProvider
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

        public async Task<SmsTraceStatus> Inquiry(string InquiryId)
        {
            try
            {
                var api = new KavenegarApi(_options.ApiKey);
                var result = await api.Status([InquiryId]);
                var currentResult = result[0];
                if (currentResult.Status == Kavenegar.Core.Models.Enums.MessageStatus.Delivered)
                    return SmsTraceStatus.Success;

                if (currentResult.Status == Kavenegar.Core.Models.Enums.MessageStatus.Queued)
                    return SmsTraceStatus.Inquiry;

                return SmsTraceStatus.Failed;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kavehnegar exception on sending sms.");
                return SmsTraceStatus.Inquiry;

            }
        }
    }
}
