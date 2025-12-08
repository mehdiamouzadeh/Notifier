



using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.ConfigureBroker();
builder.ConfigureAppSettings();
builder.AddSmsFeature();
builder.AddEmailFeature();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapPost("/sms",async (SmsService sms) =>
{
    await sms.Send("09308819086","Hello ");
});
app.MapPost("/email",async (EmailService email) =>
{
    await email.SendAsync("amoozade.mehi78@gmail.com","TestEmailsubject","test body");
});
app.MapGet(pattern: "/email/tracking/{track_id}",
    async ([FromRoute(Name = "track_id")] string trackId,
           EmailService smsService) =>
    {
        await smsService.OpenedAsync(trackId);
    });

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Run();

