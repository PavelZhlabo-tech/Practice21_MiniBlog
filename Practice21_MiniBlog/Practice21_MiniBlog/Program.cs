using Microsoft.EntityFrameworkCore;
using Practice21_MiniBlog.Data;

namespace Practice21_MiniBlog
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Подключаем MVC (контроллеры + представления)
            builder.Services.AddControllersWithViews();

            // Подключаем EF Core с InMemory-базой
            builder.Services.AddDbContext<BlogContext>(options =>
                options.UseInMemoryDatabase("MiniBlogDB"));

            var app = builder.Build();

            // Подключаем статические файлы (CSS, JS)
            app.UseStaticFiles();

            // Включаем маршрутизацию
            app.UseRouting();

            // Маршрут по умолчанию: Posts/Index
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Post}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
