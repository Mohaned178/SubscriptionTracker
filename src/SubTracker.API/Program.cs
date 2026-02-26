using System.IO.Compression;
using System.Threading.RateLimiting;
using Hangfire;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using SubTracker.Application;
using SubTracker.API.Middleware;
using SubTracker.Infrastructure;
using SubTracker.Infrastructure.Data;
using SubTracker.Infrastructure.Jobs;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
        else
        {
            var origins = builder.Configuration["AllowedOrigins"]?.Split(',') ?? Array.Empty<string>();
            policy.WithOrigins(origins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("auth", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
    options.AddFixedWindowLimiter("api", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 5;
    });
});

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
    options.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
    options.Level = CompressionLevel.SmallestSize);

var app = builder.Build();

await DbSeeder.SeedAsync(app.Services);

app.UseExceptionHandler();


app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseResponseCompression();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Personal Subscription & Financial Calendar Management Platform API v1");
        c.RoutePrefix = "swagger";
    });
}




app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();



app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    DashboardTitle = "Personal Subscription & Financial Calendar Management Platform Background Jobs",
    Authorization = new[] { new HangfireAuthFilter(app.Environment) }
});
RecurringJob.AddOrUpdate<SubscriptionJobs>(
    "check-upcoming-subscriptions",
    job => job.CheckUpcomingSubscriptionsAsync(),
    "0 8 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

RecurringJob.AddOrUpdate<SubscriptionJobs>(
    "update-billing-dates",
    job => job.UpdateNextBillingDatesAsync(),
    "0 1 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

RecurringJob.AddOrUpdate<ReminderJobs>(
    "subscription-renewal-reminders",
    job => job.SendSubscriptionRemindersAsync(),
    "0 9 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

RecurringJob.AddOrUpdate<ReminderJobs>(
    "task-reminders",
    job => job.ProcessTaskRemindersAsync(),
    "*/15 * * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

RecurringJob.AddOrUpdate<ReminderJobs>(
    "daily-digest",
    job => job.SendDailyDigestAsync(),
    "0 7 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

RecurringJob.AddOrUpdate<BudgetJobs>(
    "check-budget-limits",
    job => job.CheckBudgetLimitsAsync(),
    "0 10 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });
if (app.Environment.IsDevelopment())
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(3000);
        using var scope = app.Services.CreateScope();
        var subJobs = scope.ServiceProvider.GetRequiredService<SubscriptionJobs>();
        try
        {
            await subJobs.CheckUpcomingSubscriptionsAsync();
            Console.WriteLine(" Startup: Generated subscription notifications");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Startup notification generation failed: {ex.Message}");
        }
    });
}

app.Run();
