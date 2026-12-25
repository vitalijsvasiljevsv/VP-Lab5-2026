using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace Lab3.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<CarDbContext>();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi(options =>
            {
                options.AddSchemaTransformer(static (schema, context, _) =>
                {
                    // Swagger UI expects a single type for required integer route parameters.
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

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });

                app.UseReDoc(options =>
                {
                    options.SpecUrl("/openapi/v1.json");
                });

                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
