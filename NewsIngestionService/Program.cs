using System.Text.Json;
using Confluent.Kafka;
using Domain;
using Domain.Events;
using FluentValidation;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using NewsIngestionService.Requests;
using NewsIngestionService.Validators;

var builder = WebApplication.CreateBuilder(args);

// TODO: Implement better connection pooling PgBounce
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var kafkaConfig = new ProducerConfig
{
    BootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092"
};

builder.Services.AddScoped<IValidator<ArticleRequest>, ArticleRequestValidator>();
builder.Services.AddSingleton(new ProducerBuilder<string, string>(kafkaConfig).Build());

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.MapPost("/articles", async (ArticleRequest request, IProducer<string, string> producer, AppDbContext db, IValidator<ArticleRequest> validator) =>
{
    var result =  await validator.ValidateAsync(request);
    
    if (!result.IsValid)
    {
        return Results.ValidationProblem(result.ToDictionary());
    }

    var article = new Article
    {
        Id = Guid.NewGuid(),
        AgencyId = request.AgencyId,
        Title = request.Title,
        Body = request.Body,
    };
    
    var articleEvent = new ArticlePublishedEvent
    {
        ArticleId = article.Id,
        AgencyId = request.AgencyId,
        Title = request.Title,
        PublishedAt = DateTime.UtcNow
    };

    db.Articles.Add(article);

    try
    {
        await db.SaveChangesAsync();

        // TODO: Increase Kafka nodes
        await producer.ProduceAsync("articles", new Message<string, string>
        {
            Key = request.AgencyId.ToString(),
            Value = JsonSerializer.Serialize(articleEvent)
        });
    }
    catch (ProduceException<string, string> produceException)
    {
        Console.WriteLine(produceException.Message);
        
        // TODO: Implement something like the Outbox pattern
        db.Articles.Remove(article);
        await db.SaveChangesAsync();
        
        return Results.InternalServerError("Internal server error. Please try again.");
    }
    catch (Exception exception)
    {
        Console.WriteLine(exception.Message);
        return Results.InternalServerError("Internal server error. Please try again.");
    }
    
    return Results.Accepted(null, articleEvent);
});

app.Run();
