using MassTransit;

namespace Notifier.Subscriptions
{
    public class BatchNotifyMessageConsumer : IConsumer<BatchNotifyMessage>
    {
        public Task Consume(ConsumeContext<BatchNotifyMessage> context)
        {

            foreach (var notify in context.Message.Notifies)
            {
                if(notify.Channel == NotifyChannel.SMS)
                {
                    // get user data
                    //use sms servic for sending message 
                }else if(notify.Channel == NotifyChannel.Telegram)
                {
                    // telegramService
                }
            }



            return Task.CompletedTask;
        }
    }
}
