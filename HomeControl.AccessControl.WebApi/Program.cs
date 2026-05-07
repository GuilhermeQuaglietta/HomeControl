using FluentValidation;
using HomeControl.AccessControl.Domain.Seedwork;
using HomeControl.AccessControl.Domain.Users;
using HomeControl.AccessControl.Infrastructure.Queries;
using HomeControl.AccessControl.Infrastructure.Repository;
using HomeControl.AccessControl.Infrastructure.Seedwork;
using HomeControl.AccessControl.WebApi.Infrastructure.AutoMapper;
using HomeControl.AccessControl.WebApi.Infrastructure.Settings;
using HomeControl.AccessControl.WebApi.Infrastructure.Validators;
using HomeControl.AccessControl.WebApi.Requests.Login;
using HomeControl.AccessControl.WebApi.Requests.Users;
using HomeControl.Identity.Jwt;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();      // Addbuilder.Services to the container.
builder.Services.AddOpenApi();          // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//Database
builder.Services.AddDbContext<AccessControlDbContext>(
     options =>
     {
         options.UseSqlServer(builder.Configuration.GetConnectionString("HomeControl"));
     });
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserQueries, UserQueries>();

//Settings
builder.Services.AddSingleton(builder.Configuration.GetSection("LoginSettings").Get<LoginSettings>());

//Jwt
builder.Services.AddTransient<IJwtHandler, JwtHandler>();
builder.Services.AddSingleton<IJwtConfiguration>(builder.Configuration.GetSection("JwtConfiguration").Get<JwtConfiguration>());

//CORS
builder.Services.AddCors(options =>
{
    CorsSettings corsSettings = builder.Configuration.GetSection(CorsSettings.OptionsName).Get<CorsSettings>();

    options.AddPolicy(CorsSettings.PolicyName, builder =>
    {
        builder.WithOrigins(corsSettings.AllowedOrigins);
        builder.WithMethods(corsSettings.AllowedMethods);
        builder.WithHeaders(corsSettings.AllowedHeaders);
    });
});


//AutoMapper
builder.Services.AddAutoMapper(config => { }, typeof(UserProfile));

//Fluent validation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddTransient<IValidator<LoginRequest>, LoginRequestValidator>();
builder.Services.AddTransient<IValidator<UserPutRequest>, UserPutRequestValidator>();
builder.Services.AddTransient<IValidator<UserPostRequest>, UserPostRequestValidator>();
builder.Services.AddTransient<IValidator<RecoveryPasswordChangeRequest>, RecoveryPasswordChangeRequestValidator>();

var app = builder.Build();
if (app.Environment.IsDevelopment())    // Configure the HTTP request pipeline.
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}

app.UseCors(CorsSettings.PolicyName);
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();