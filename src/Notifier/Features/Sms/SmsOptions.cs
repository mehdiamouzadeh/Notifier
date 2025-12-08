namespace Notifier.Features.Sms;

public class EmailOptions
{
    public const string SectionName = "Features:Sms";
    public int InquiryPeriodSeconds { get; set; }
    public FaraPayamakOptions FaraPayamak { get; set; }
    public KavehNegarOptions KavehNegar { get; set; }

}

public class FaraPayamakOptions
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string SenderNumber { get; set; }

}
public class KavehNegarOptions
{
    public string ApiKey { get; set; }
    public string SenderNumber { get; set; }

}