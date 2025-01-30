using DotNetEnv;
using Epitech.TSec901.Stg1.Repositories;
using Epitech.TSec901.Stg1.Repositories.Config;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using System.Collections;

Env.Load("../.env");

var builder = WebApplication.CreateBuilder(args);

var envVars = Environment.GetEnvironmentVariables();

foreach (DictionaryEntry kvp in envVars)
{
    string key = kvp.Key.ToString();
    string value = kvp.Value?.ToString();

    if (!string.IsNullOrEmpty(value))
    {
        Console.WriteLine($"[DEBUG] environment variables is loaded: {key}={value}");
        builder.Configuration[key] = value;
    }
}

// Add services to the container.
builder.Services.Configure<UserDataDbSettings>(builder.Configuration.GetSection(nameof(UserDataDbSettings)));
builder.Services.AddScoped<IUserDataRepository, UserDataRepository>();

// Configure MongoDB to use the Standard representation for GUIDs
BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.Binary));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
