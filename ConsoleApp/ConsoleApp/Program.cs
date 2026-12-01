
using ConsoleApp.ViewModels;
using ConsoleApp.Views;
using Microsoft.Extensions.DependencyInjection;
using ConsoleApp.Interfaces;
using ConsoleApp.Repositories;
using ConsoleApp.Services;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create DI container
            var services = new ServiceCollection();

            // Register dependencies
            services.AddSingleton<IStudentRepository, StudentRepository>();

            services.AddTransient<IStudentService, StudentService>();

            services.AddTransient<StudentViewModel>();

            services.AddTransient<StudentView>();

            // Build service provider
            var serviceProvider = services.BuildServiceProvider();

            // Resolve the View through DI
            var studentView = serviceProvider.GetRequiredService<StudentView>();

            // Start application
            studentView.Run();
        }
    }
}
