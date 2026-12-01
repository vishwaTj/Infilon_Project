using System;
using System.IO;
using System.Reflection;
using log4net;
using log4net.Config;
using Microsoft.Extensions.DependencyInjection;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Services;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application
{
    class Program
    {
        static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            //The ConfigureServices function configures the services.
            ConfigureServices(serviceCollection);
            
            //The RunServiceOperations function executes the code that can create the outputs.
            RunServiceOperations(serviceCollection);
        }

        private static void RunServiceOperations(IServiceCollection serviceCollection)
        {
            using var serviceProvider = serviceCollection.BuildServiceProvider();

            var originalConsole = Console.Out;

            try
            {
                var projectDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));


                var outputDirectory = Path.Combine(
                    projectDirectory,
                    "Domain",
                    "FileOutPut");

                Directory.CreateDirectory(outputDirectory);

                var filePath = Path.Combine(
                    outputDirectory,
                    "SolarSystemReport.txt");

                Console.WriteLine($"Writing report to: {filePath}");

                using var fileWriter = new StreamWriter(filePath);


                // Write the same output to both console and file.
                Console.SetOut(
                    new DualOutputWriter(originalConsole, fileWriter));

                try
                {


                    var screenOutputService =
                        serviceProvider.GetRequiredService<IOutputService>();

                    screenOutputService
                        .OutputAllPlanetsAndTheirAverageMoonTemperatureToConsole();

                    screenOutputService
                        .OutputAllPlanetsAndTheirAverageMoonGravityToConsole();

                    screenOutputService
                        .OutputAllMoonsAndTheirMassToConsole();

                    screenOutputService
                        .OutputAllPlanetsAndTheirMoonsToConsole();

                    Console.Out.Flush();
                }
                finally
                {
                    // Restore console output before disposing the file.
                    Console.SetOut(originalConsole);
                }

                Console.WriteLine($"Report generated successfully: {filePath}");
            }
            catch (Exception exception)
            {
                Logger.Instance.Error(
                    $"{LoggerMessage.ScreenOutputOperationFailed}{exception.Message}");

                Console.WriteLine(
                    $"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");

                System.Diagnostics.Debug.WriteLine(exception);

                Environment.ExitCode = 1;
            }
        }

        private static void ConfigureServices(IServiceCollection serviceCollection)
        {
            //The function configures all the services.
            XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()),
                new FileInfo(ConfigurationFileName.Logger));
            serviceCollection.AddHttpClient<HttpClientService>();
            serviceCollection.AddSingleton<IPlanetService, PlanetService>();
            serviceCollection.AddSingleton<IOutputService, ScreenOutputService>();
            serviceCollection.AddSingleton<IMoonService, MoonService>();
        }
    }
}
