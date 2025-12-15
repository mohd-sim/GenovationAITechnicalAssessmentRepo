using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using TechnicalAssessment.API.Middlewares;
using TechnicalAssessment.Application.Interfaces;
using TechnicalAssessment.Application.Services;
using TechnicalAssessment.Application.Services.Interfaces;
using TechnicalAssessment.Infrastructure.Data;
using TechnicalAssessment.Infrastructure.Repositories;
using TechnicalAssessment.Infrastructure.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);


CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
//);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("TechnicalAssessmentDB");
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = "TechnicalAssessment.API.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITasksService, TasksService>();

builder.Services.AddAuthentication("FakeScheme").AddScheme<AuthenticationSchemeOptions, FakeAuthHandler>("FakeScheme", null);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    AppDbInitiate.Seed(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<RBACMiddleware>();

app.MapControllers();

app.Run();


