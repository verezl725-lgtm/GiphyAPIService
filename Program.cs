using GiphyAPIService.Configurations;
using GiphyAPIService.GiphyAPI;
using GiphyAPIService.Logic;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.Configure<GiphyAPIOptions>(
    builder.Configuration.GetSection("GiphyAPI"));

builder.Services.AddTransient<ApiKeyQueryHandler>();

builder.Services.AddHttpClient<IGiphyApiClient, GiphyApiClient>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<GiphyAPIOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
})
.AddHttpMessageHandler<ApiKeyQueryHandler>()
.AddStandardResilienceHandler();

builder.Services.AddScoped<ICachedGiphyApi, CachedGiphyApi>();
builder.Services.AddScoped<IGiphyHandler, GiphyHandler>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
