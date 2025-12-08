using Notifier.Features.Sms.Models;
using PayamakCore.Interface;

namespace Notifier.Features.Sms;

public class SmsService(IEnumerable<ISmsProvider> smsProvider,EmailDbContext smsDbContext)
{
    private readonly IEnumerable<ISmsProvider> _smsProvider = smsProvider;
    private readonly EmailDbContext _smsDbContext = smsDbContext;

    public async Task<bool> Send(string mobile,string message)
    {
        //Resiliencie
        // Use a default or dynamically generated value, and execute an additional action if the fallback is triggered.
        //var optionsOnFallback = new FallbackStrategyOptions<UserAvatar>
        //{
        //    ShouldHandle = new PredicateBuilder<UserAvatar>()
        //        .Handle<SomeExceptionType>()
        //        .HandleResult(r => r is null),
        //    FallbackAction = static args =>
        //    {
        //        var avatar = UserAvatar.GetRandomAvatar();
        //        return Outcome.FromResultAsValueTask(UserAvatar.Blank);
        //    },
        //    OnFallback = static args =>
        //    {
        //        // Add extra logic to be executed when the fallback is triggered, such as logging.
        //        return default; // Returns an empty ValueTask
        //    }
        //};


        //var providerPrimary = _smsProvider.First();
        //var providerSecondary = _smsProvider.Last();
        //string result = string.Empty;


        //Composite method
        //retry to get response
        foreach (var provider in _smsProvider)
        {
            var result =  await provider.Send(mobile, message);
            if (!result.IsSuccessful) continue;

            var smsTrace = SmsTrace.Create(provider.Name, message, mobile, result.InquiryId);
            _smsDbContext.SmsTraces.Add(smsTrace);

            await _smsDbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<SmsTraceStatus> Inquiry(SmsTrace trace)
    {
        var provider = _smsProvider.FirstOrDefault(x => x.Name == trace.ProviderName);
        if (provider is null)
            throw new InvalidProviderOnInquiryException();
        return await provider.Inquiry(trace.InquiryId);

    }
}
