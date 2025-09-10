using Hangfire;
using Hangfire.Console;
using Hangfire.Redis.StackExchange;
using StackExchange.Redis;
using WorkHangFire.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHangfire(options =>
{
    //   docker run - -p 6379:6379 -d redis 
  var connectionString = builder.Configuration.GetValue<string>("RedisConnection") ;
  var redis = ConnectionMultiplexer.Connect(connectionString);

    options.UseRedisStorage(redis, options: new RedisStorageOptions { Prefix = "HANG_FIRE"});
    options.UseConsole();
});
builder.Services.AddHangfireServer();
builder.Services.AddHostedService<MonitorService>();

// Add services to the container.
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();


app.UseHangfireDashboard("/hangfire");
app.Run();

