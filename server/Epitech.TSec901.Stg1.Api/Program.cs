using Epitech.TSec901.Stg1.Repositories;
using Epitech.TSec901.Stg1.Repositories.Config;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using MongoDB.Driver.Core.Events;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<UserDataDbSettings>(builder.Configuration.GetSection(nameof(UserDataDbSettings)));

builder.Services.AddScoped<IUserDataRepository, UserDataRepository>();

// Configure MongoDB to use the Standard representation for GUIDs
BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.Binary));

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
