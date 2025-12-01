

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

builder.ConfigureBroker();
builder.ConfigureAppSettings();
builder.AddSmsFeature();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();


app.Run();

