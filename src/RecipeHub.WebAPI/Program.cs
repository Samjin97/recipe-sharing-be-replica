using Microsoft.EntityFrameworkCore;
using RecipeHub.Application.Services;
using RecipeHub.Application.Store;
using RecipeHub.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Register Db Context
builder.Services.AddDbContext<RecipeHubDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add EmailService + OtpService
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<OtpService>();

// Choose OTP Store (InMemory or Redis)
var useRedis = builder.Configuration.GetValue<bool>("Otp:UseRedis");
if (useRedis)
{
    // If you implement RedisOtpStore later
    //builder.Services.AddSingleton<IStore, RedisOtpStore>();
}
else
{
    builder.Services.AddSingleton<IStore, InMemoryStore>();
}



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
