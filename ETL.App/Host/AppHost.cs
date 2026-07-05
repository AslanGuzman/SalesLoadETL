using System;
using System.IO;
using ETL.Data.Data;
using ETL.Data.Dto;
using ETL.Data.Interfaces;
using ETL.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ETL.App.Host
{
    public static class AppHost
    {
        public static void Run(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            string connectionString = configuration.GetConnectionString("SalesSystemDB");

            var services = new ServiceCollection();

            services.AddDbContext<SalesDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped(typeof(ICsvReaderService<>), typeof(CsvReaderService<>));
            services.AddScoped<ICustomerLoadService, CustomerLoadService>();
            services.AddScoped<IProductLoadService, ProductLoadService>();
            services.AddScoped<IOrderLoadService, OrderLoadService>();
            services.AddScoped<IOrderDetailLoadService, OrderDetailLoadService>();
            services.AddScoped<IEtlAuditService, EtlAuditService>();
            services.AddScoped<EtlOrchestrator>();

            using (ServiceProvider provider = services.BuildServiceProvider())
            using (IServiceScope scope = provider.CreateScope())
            {
                string dataFolder = Path.Combine(AppContext.BaseDirectory, "data");

                string customersPath = Path.Combine(dataFolder, "customers.csv");
                string productsPath = Path.Combine(dataFolder, "products.csv");
                string ordersPath = Path.Combine(dataFolder, "orders.csv");
                string orderDetailsPath = Path.Combine(dataFolder, "order_details.csv");

                var orchestrator = scope.ServiceProvider.GetRequiredService<EtlOrchestrator>();
                orchestrator.Run(customersPath, productsPath, ordersPath, orderDetailsPath);
            }
        }
    }
}
