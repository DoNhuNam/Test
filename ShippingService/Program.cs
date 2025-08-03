using MassTransit;
using RabbitMQ.Client;
using SharedMessage;
using SharedMessage.Messages;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<HandleOrderPlacedNewV1Consumer>();
    x.AddConsumer<HandleOrderPlacedNewV2Consumer>();
    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("shipping", false));

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq://localhost");
        cfg.ConfigureEndpoints(context);
        cfg.MessageTopology.SetEntityNameFormatter(new KebabCaseEntityNameFormatter());
        cfg.UseMessageRetry(r =>
        {
            r.Handle<Exception>();
            r.Interval(5, TimeSpan.FromSeconds(1));
        });

        cfg.ReceiveEndpoint("topic-queue-1", e =>
        {
            e.UseMessageRetry(r =>
            {
                r.Handle<Exception>();
                r.Interval(2, TimeSpan.FromSeconds(1));
            });
            e.ConfigureConsumeTopology = false;
            e.Consumer<OrderPlacedV1Consumer>();
            e.Bind("order-topic-exchange", x =>
            {
                x.ExchangeType = ExchangeType.Topic;
                x.RoutingKey = "k1";
            });
        });
        cfg.ReceiveEndpoint("topic-queue-2", e =>
        {
            e.ConfigureConsumeTopology = false;
            e.Consumer<OrderPlacedV2Consumer>();
            e.Bind("order-topic-exchange", x =>
            {
                x.ExchangeType = ExchangeType.Topic;
                x.RoutingKey = "k2";
            });
        });
    });
});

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


public class OrderPlacedV1Consumer : IConsumer<OrderPlaced>
{
    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        Console.WriteLine($"Nhận được: {System.Text.Json.JsonSerializer.Serialize(context.Message)}");
        return Task.CompletedTask;
    }
}

public class OrderPlacedV2Consumer : IConsumer<OrderPlaced>
{
    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        Console.WriteLine($"Nhận được: {System.Text.Json.JsonSerializer.Serialize(context.Message)}");
        return Task.CompletedTask;
    }
}

public class HandleOrderPlacedNewV1Consumer : IConsumer<OrderPlacedNew>
{
    public Task Consume(ConsumeContext<OrderPlacedNew> context)
    {
        Console.WriteLine($"Nhận được: {System.Text.Json.JsonSerializer.Serialize(context.Message)}");
        return Task.CompletedTask;
    }
}

public class HandleOrderPlacedNewV2Consumer : IConsumer<OrderPlacedNew>
{
    public Task Consume(ConsumeContext<OrderPlacedNew> context)
    {
        Console.WriteLine($"Nhận được: {System.Text.Json.JsonSerializer.Serialize(context.Message)}");
        return Task.CompletedTask;
    }
}