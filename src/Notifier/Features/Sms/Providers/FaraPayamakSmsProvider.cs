
using Microsoft.Extensions.Options;
using Notifier.Features.Sms.Models;
using PayamakCore.Dto;
using PayamakCore.Interface;

namespace Notifier.Features.Sms.Providers
{
    public class FaraPayamakSmsProvider(IOptions<EmailOptions> smsOptions,
        ILogger<FaraPayamakSmsProvider> logger
        ,IPayamakServices payamakServices) : ISmsProvider
    {
        private readonly FaraPayamakOptions _options = smsOptions.Value.FaraPayamak;
        private readonly ILogger<FaraPayamakSmsProvider> _logger = logger;
        private readonly IPayamakServices _payamakServices = payamakServices;

        public string Name => "FaraPayamak";

        public async Task<SmsTraceStatus> Inquiry(string InquiryId)
        {
            try
            {
                var result = await _payamakServices.GetMessageStatus(new DeliverRequestDto
                {
                    RecId = Convert.ToInt64(InquiryId),
                    username = _options.UserName,
                    password = _options.Password,
                });
                //var result = new ResultDto()
                //{
                //    RetStatus = 1,
                //    Value = "435664",
                //    StrRetStatus = "OK"
                //};
                if (result.Value == "0" || result.Value == "2")
                    return SmsTraceStatus.Inquiry;
                if (result.Value == "300")
                    return SmsTraceStatus.Success;

                return SmsTraceStatus.Failed;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FaraPayamak exception on sending sms.");
                return SmsTraceStatus.Inquiry;
            }
        }

        public async Task<ProviderServiceResult> Send(string mobile, string message)
        {
            try
            {
                //var result = await _payamakServices.SendSms(new MessageDto
                //{
                //    From = _options.SenderNumber,
                //    To = mobile,
                //    Text = "کد فعال سازی حساب کاربری شما برای عملیات تغییر یا فراموشی رمزعبور 82234 است.",
                //    username = _options.UserName,
                //    password = _options.Password,
                //    IsFlash = false
                //});
                var result = new ResultDto()
                {
                    RetStatus = 1,
                    Value = "435664",
                    StrRetStatus = "OK"
                };
                if (result.RetStatus == 1)
                    return new ProviderServiceResult(IsSuccessful: true, InquiryId: result.Value);

                throw new ProviderSendSmsException(Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FaraPayamak exception on sending sms.");
                return new ProviderServiceResult(IsSuccessful: false,InquiryId: string.Empty);
            }
           
        }
    }
}
