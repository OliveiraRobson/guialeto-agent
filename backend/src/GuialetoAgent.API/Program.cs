using Hangfire;
using GuialetoAgent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Application DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Configure AI Service
builder.Services.AddHttpClient<GuialetoAgent.Application.Interfaces.IAiService, GuialetoAgent.Infrastructure.Services.OpenAiService>();

// Configure Social Adapters
builder.Services.AddTransient<GuialetoAgent.Application.Interfaces.ISocialMediaAdapter, GuialetoAgent.Infrastructure.Adapters.InstagramAdapter>();
builder.Services.AddTransient<GuialetoAgent.Application.Interfaces.ISocialMediaAdapter, GuialetoAgent.Infrastructure.Adapters.XAdapter>();

// Configure Marketing Agent Service
builder.Services.AddScoped<GuialetoAgent.Application.Interfaces.IMarketingAgentService, GuialetoAgent.Infrastructure.Services.MarketingAgentService>();


// Configure Hangfire
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        b => b.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseHangfireDashboard();
app.MapControllers();

RecurringJob.AddOrUpdate<GuialetoAgent.Application.Interfaces.IMarketingAgentService>(
    "guialeto-morning-cycle",
    agent => agent.RunAutonomousCycleAsync(CancellationToken.None),
    "0 9 * * *");   // 9h00 BRT (UTC-3 = 12h UTC)

RecurringJob.AddOrUpdate<GuialetoAgent.Application.Interfaces.IMarketingAgentService>(
    "guialeto-afternoon-cycle",
    agent => agent.RunAutonomousCycleAsync(CancellationToken.None),
    "0 13 * * *");  // 13h00 BRT

RecurringJob.AddOrUpdate<GuialetoAgent.Application.Interfaces.IMarketingAgentService>(
    "guialeto-evening-cycle",
    agent => agent.RunAutonomousCycleAsync(CancellationToken.None),
    "0 18 * * *");  // 18h00 BRT

app.Run();
