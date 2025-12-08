using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using Notifier.Features.Sms.Models;

namespace Notifier.Features.Email.Models;

[Collection("email_traces")]
public class EmailTrace
{
    public ObjectId Id { get; set; }
    public string Sender { get; set; }
    public string TrackId { get; set; }
    public string Email { get; set; }
    public string Body { get; set; }
    public string Subject { get; set; }
    public EmailTraceStatus Status { get; set; }
    //factory method
    public static EmailTrace Create(string sender, string trackId, string email,string subject, string body)
        => new EmailTrace
        {
            Sender = sender,
            TrackId = trackId,
            Email = email,
            Body = body,
            Status = EmailTraceStatus.Notified,
            Subject = subject
        };

}
