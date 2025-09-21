using GigHelper.Endpoints.Timbres;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Weather API v1");
        options.DocumentTitle = "Weather Forecast API";
    });
}
var v1 = app.MapGroup("api/v1");
v1.MapTimbreEndpoints();

app.UseHttpsRedirection();
app.Run();