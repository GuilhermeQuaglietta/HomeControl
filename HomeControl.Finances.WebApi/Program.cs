
using FluentValidation;
using HomeControl.AccessControl.WebApi.Infrastructure.Settings;
using HomeControl.Finances.Infrastructure.Persistence.AccountData;
using HomeControl.Finances.Infrastructure.Persistence.AccountData.Repository;
using HomeControl.Finances.WebApi.Infrastructure.MapperProfiles;
using HomeControl.Finances.WebApi.v1.Message.AccountMessage;
using HomeControl.Identity.Jwt;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();      // Add services to the container.
builder.Services.AddOpenApi();          // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//CORS
builder.Services.AddCors(options =>
{
    CorsSettings corsSettings = builder.Configuration.GetSection(CorsSettings.SettingsName).Get<CorsSettings>();

    options.AddPolicy(CorsSettings.PolicyName, builder =>
    {
        builder.WithOrigins(corsSettings.AllowedOrigins);
        builder.WithMethods(corsSettings.AllowedMethods);
        builder.WithHeaders(corsSettings.AllowedHeaders);
    });
});


//Thirdy Party
//Jwt
builder.Services.AddTransient<IJwtHandler, JwtHandler>();
builder.Services.AddSingleton<IJwtConfiguration>(builder.Configuration.GetSection("JwtConfiguration").Get<JwtConfiguration>());

//AutoMapper
builder.Services.AddAutoMapper(config => { }, typeof(AccountProfile));

// Fluent validations
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddTransient<IValidator<AccountRequest>, AccountValidator>();
builder.Services.AddTransient<IValidator<AccountTransactionRequest>, AccountTransactionValidator>();
builder.Services.AddTransient<IValidator<AccountTransferRequest>, AccountTransferValidator>();

//Database
builder.Services.AddDbContext<AccountDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("HomeControl")));
builder.Services.AddTransient<IAccountRepository, AccountRepository>();
builder.Services.AddTransient<IAccountTypeRepository, AccountTypeRepository>();
builder.Services.AddTransient<IAccountTransactionRepository, AccountTransactionRepository>();
builder.Services.AddTransient<IAccountTransferRepository, AccountTransferRepository>();

//Web
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}
app.UseCors(CorsSettings.PolicyName);
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

