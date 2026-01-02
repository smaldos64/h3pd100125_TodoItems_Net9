using Microsoft.EntityFrameworkCore;
using TodoItems_Net9.Data;
using Microsoft.AspNetCore.SignalR;
using TodoItems_Net9.Hubs;
using Swashbuckle.AspNetCore.SwaggerGen;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        builder => builder
            .SetIsOriginAllowed((host) => true) // Tillader enhver host
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()); // Nødvendigt for SignalR
});

// Tilføj services til Dependency Injection
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c => {
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
    c.IgnoreObsoleteActions();
    c.IgnoreObsoleteProperties();
    c.CustomSchemaIds(type => type.FullName);
});

// Konfigurer Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseSqlServer(connectionString));

// Tilføj SignalR-tjenester
builder.Services.AddSignalR();

var app = builder.Build();

// Konfigurer HTTP-anmodningspipeline
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

// Mappe SignalR Hubben til en URL
app.MapHub<TodoHub>("/todoHub");

app.Run();