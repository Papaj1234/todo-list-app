using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Services;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddDbContext<TodoListDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("TodoListDb")));

        builder.Services.AddScoped<ITodoListService, TodoListService>();
        builder.Services.AddScoped<ICurrentUserService, StubCurrentUserService>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();
            await context.Database.MigrateAsync().ConfigureAwait(false);
            await DbSeeder.SeedAsync(context).ConfigureAwait(false);
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        await app.RunAsync().ConfigureAwait(false);
    }
}
