var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.Window = TimeSpan.FromSeconds(10);
        opt.PermitLimit = 10;
        opt.QueueLimit = 2;
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddDbContext<OrderContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("OrderingConnectionString")));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddMassTransit(config =>
{
    config.AddConsumer<StockReservedConsumer>();
    config.AddConsumer<StockNotEnoughConsumer>();

    // Outbox Pattern
    config.AddEntityFrameworkOutbox<OrderContext>(o =>
    {
        o.UsePostgres();
        o.UseBusOutbox();
    });

    config.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["EventBusSettings:HostAddress"]);

        cfg.ReceiveEndpoint("stock-reserved-queue", e => { e.ConfigureConsumer<StockReservedConsumer>(ctx); });
        cfg.ReceiveEndpoint("stock-not-enough-queue", e => { e.ConfigureConsumer<StockNotEnoughConsumer>(ctx); });
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<OrderContext>();
        logger.LogInformation("Applying migrations for Ordering DB...");
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating the database. Waiting and retrying...");
        Thread.Sleep(5000);
    }
}

app.Run();