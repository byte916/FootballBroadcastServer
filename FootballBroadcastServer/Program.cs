using FootballBroadcastServer.Classes;
using FootballBroadcastServer.FbDB;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace FootballBroadcastServer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<FbDb>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }); 
            builder.Services.AddSingleton<TournamentUpdateNotifier>();
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Применяем миграции
            using (var scope = app.Services.CreateScope()) { var db = scope.ServiceProvider.GetRequiredService<FbDb>(); db.Database.Migrate(); }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Use(async (context, next) =>
            {
                // Сохраняем оригинальный stream
                var originalBody = context.Response.Body;

                await using var memoryStream = new MemoryStream();

                // Подменяем response body
                context.Response.Body = memoryStream;

                // Выполняем MVC/Razor
                await next();

                // Читаем HTML
                memoryStream.Position = 0;

                var responseBody = await new StreamReader(memoryStream)
                    .ReadToEndAsync();

                // Считаем SHA256
                var hashBytes = SHA256.HashData(
                    Encoding.UTF8.GetBytes(responseBody));

                var etag = "\"" + Convert.ToHexString(hashBytes) + "\"";

                context.Response.Headers.ETag = etag;

                // Проверяем If-None-Match
                var ifNoneMatch = context.Request.Headers.IfNoneMatch.ToString();

                if (ifNoneMatch == etag)
                {
                    context.Response.Clear();
                    context.Response.StatusCode = StatusCodes.Status304NotModified;
                    return;
                }

                // Возвращаем stream обратно
                memoryStream.Position = 0;
                context.Response.Body = originalBody;

                // Отправляем HTML клиенту
                await memoryStream.CopyToAsync(originalBody);
            });

            app.Run();
        }
    }
}
