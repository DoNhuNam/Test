using MassTransit;
using OrderService.Data;
using RabbitMQ.Client;
using SharedMessage;
using SharedMessage.Messages;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>((provider, builder) =>
{
    builder
    .EnableDetailedErrors()
    .EnableSensitiveDataLogging()
    .UseSqlServer(connectionString: "Data Source=DESKTOP-BB3KCP3;Initial Catalog=RabbitMq;Integrated Security=True;Trust Server Certificate=True");
});

builder.Services.AddMassTransit(x =>
{
    x.AddEntityFrameworkOutbox<ApplicationDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromSeconds(1);

        o.UseSqlServer();
        o.UseBusOutbox();
    });

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq://localhost");
        cfg.MessageTopology.SetEntityNameFormatter(new KebabCaseEntityNameFormatter());

        // order-topic-exchange => là tên exchange
        cfg.Message<ITopicMessage>(x => x.SetEntityName("order-topic-exchange"));
        cfg.Publish<ITopicMessage>(x =>
        {
            x.Durable = true; // default true
            x.AutoDelete = false; // default: false
            x.ExchangeType = ExchangeType.Topic;
        });
    });
});

var app = builder.Build();

app.MapPost("/orders-fanout", async (IPublishEndpoint publishEndpoint) =>
{
    await publishEndpoint.Publish(new OrderPlacedNew()
    {
        orderId = Guid.NewGuid(),
        Quantity = 0
    });

    return Results.Ok();
});

app.MapPost("/orders-topic", async (string key, IPublishEndpoint publishEndpoint) =>
{
    await publishEndpoint.Publish(new OrderPlacedNew()
    {
        orderId = Guid.NewGuid(),
        Quantity = 0
    }, x =>
    {
        x.SetRoutingKey(key);
    });

    return Results.Ok();
});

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

public record OrderRequest(Guid OrderId, int Quantity);
