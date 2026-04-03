using Microsoft.EntityFrameworkCore;
using System;
using TaskApi.Persistence;
using TaskApi.Services;
using TaskStackOverflow.Web.Endpoints;

namespace TaskStackOverflow
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext"));
            });

            builder.Services
               .AddScoped<UserService>();

            var app = builder.Build();


            app.UseHttpsRedirection();
            RouteGroupBuilder apiGroup = app.MapGroup("api");

            apiGroup.MapUsersEndpoints();

            app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
