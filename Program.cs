using Hangfire;

var builder = WebApplication.CreateBuilder(args);

var connectionString = @"Data Source=DESKTOP-5EUU7OI\SQLEXPRESS;Initial Catalog=HangfireDB;Integrated Security=True;TrustServerCertificate=True;";

builder.Services.AddHangfire(x =>
    x.UseSqlServerStorage(connectionString));

builder.Services.AddHangfireServer();

// Add services to the container.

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

app.UseHangfireDashboard("/hangfire");

app.UseAuthorization();

app.MapControllers();

app.Run();
