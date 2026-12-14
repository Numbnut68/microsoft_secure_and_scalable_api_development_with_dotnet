using TechHive.UserManagementApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowInternalTools", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Audit all requests, including unauthorized requests.
app.UseMiddleware<RequestLoggingMiddleware>();

// 1. Error-handling middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

// Redirect HTTP to HTTPS
app.UseHttpsRedirection();

// 2. Authentication middleware
app.UseMiddleware<TokenAuthenticationMiddleware>();

// Enable CORS
app.UseCors("AllowInternalTools");

// 3. Logging middleware for authenticated requests
app.UseMiddleware<RequestLoggingMiddleware>();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Authorization middleware
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

// Start application
app.Run();