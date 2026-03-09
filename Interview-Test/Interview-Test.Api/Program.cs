using Interview_Test.Infrastructure;
using Interview_Test.Middlewares;
using Interview_Test.Repositories;
using Interview_Test.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddMvc(options => options.EnableEndpointRouting = false);
//var connection = "Data Source=sqlserver;Database=InterviewTestDb;Persist Security Info=True;User ID=sa;Password=@Passw0rd;TrustServerCertificate=True";
var connection = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<InterviewTestDbContext>(options =>
    {
        options.UseSqlServer(connection,
            sqlOptions =>
            {
                sqlOptions.UseCompatibilityLevel(110);
                sqlOptions.CommandTimeout(30);
                sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
            });
    }
);

// add service 
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<AuthenMiddleware>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<AuthenMiddleware>();
app.UseMvc();
app.Run();