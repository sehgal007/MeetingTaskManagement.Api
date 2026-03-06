using FluentValidation;
using MediatR;
using MeetingTaskManagement.Application.Interfaces;
using MeetingTaskManagement.Infrastructure.Repositories;
using System.Text.Json.Serialization;

namespace MeetingTaskManagement.Api;

public static partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Controllers
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });


        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();


        // MediatR
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(IMeetingRepository).Assembly);
        });


        // FluentValidation
        builder.Services.AddValidatorsFromAssembly(typeof(IMeetingRepository).Assembly);


        // InMemory Repositories
        builder.Services.AddSingleton<IMeetingRepository, InMemoryMeetingRepository>();
        builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();


        var app = builder.Build();


        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Meeting Task API v1");
            });
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}