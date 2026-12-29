using Microsoft.AspNetCore.RateLimiting;
using System.Runtime;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Rate Limiting
builder.Services.AddRateLimiter(rateLimitOptions =>
{
    // Fixed Window Algorithm
    // Use: Login API, Forgot Password API, Public API
    rateLimitOptions.AddFixedWindowLimiter("Fixed", options =>
    {
        options.Window = TimeSpan.FromSeconds(1);
        options.PermitLimit = 1;
        options.QueueLimit = 1;
    });

    // Sliding Window Algorithm
    // Use: Product Search API, Comments / Reviews API, Analytics API
    rateLimitOptions.AddSlidingWindowLimiter("Sliding", options =>
    {
        options.Window = TimeSpan.FromSeconds(10);
        options.PermitLimit = 4;
        options.QueueLimit = 2;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.SegmentsPerWindow = 2;
    });

    // Token Bucket Algorithm
    // Use: AI Generation API, File Processing API, Third-party Integration API 
    rateLimitOptions.AddTokenBucketLimiter("Token", options =>
    {
        options.TokenLimit = 4;
        options.QueueLimit = 2;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
        options.TokensPerPeriod = 4;
        options.AutoReplenishment = true;
    });

    // Concurrency Algorithm
    // Use: Report Generation API, Video Processing API, Heavy Database Operations, AI Image Generation
    rateLimitOptions.AddConcurrencyLimiter("Concurrency", options =>
    {
        options.PermitLimit = 10;
        options.QueueLimit = 2;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    rateLimitOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mandatory To Add This.
app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();
