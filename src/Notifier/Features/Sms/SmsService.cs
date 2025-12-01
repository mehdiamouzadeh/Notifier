using PayamakCore.Interface;

namespace Notifier.Features.Sms;

public class SmsService(IPayamakServices payamakServices)
{
    private readonly IPayamakServices _payamakServices = payamakServices;

    public Task Send(string mobile,string message)
    {
        return Task.CompletedTask;
    }
}
