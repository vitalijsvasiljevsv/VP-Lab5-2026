using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Lab2.DataAccess.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<CarDbContext>();
builder.Services.AddScoped<IOwnerRepository, OwnerRepositoryService>();
builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer(static (schema, context, _) =>
    {
        if (context.ParameterDescription?.Source == BindingSource.Path &&
            schema.Type == (JsonSchemaType.Integer | JsonSchemaType.String))
        {
            schema.Type = JsonSchemaType.Integer;
            schema.Pattern = null;
        }

        return Task.CompletedTask;
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.MapControllers();
app.Run();
