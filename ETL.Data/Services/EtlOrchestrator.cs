using System;
using System.Collections.Generic;
using ETL.Data.Interfaces;
using ETL.Data.Result;

namespace ETL.Data.Services
{
    public class EtlOrchestrator
    {
        private readonly ICustomerLoadService _customerLoadService;
        private readonly IProductLoadService _productLoadService;
        private readonly IOrderLoadService _orderLoadService;
        private readonly IOrderDetailLoadService _orderDetailLoadService;
        private readonly IEtlAuditService _auditService;

        public EtlOrchestrator(
            ICustomerLoadService customerLoadService,
            IProductLoadService productLoadService,
            IOrderLoadService orderLoadService,
            IOrderDetailLoadService orderDetailLoadService,
            IEtlAuditService auditService)
        {
            _customerLoadService = customerLoadService;
            _productLoadService = productLoadService;
            _orderLoadService = orderLoadService;
            _orderDetailLoadService = orderDetailLoadService;
            _auditService = auditService;
        }

        public void Run(string customersPath, string productsPath, string ordersPath, string orderDetailsPath)
        {
            var results = new List<LoadResult>();

            Console.WriteLine("=== Proceso ETL - Sistema de Analisis de Ventas ===");
            Console.WriteLine();

            Console.WriteLine("Cargando Customers...");
            LoadResult customerResult = _customerLoadService.Load(customersPath);
            _auditService.SaveLog("CargaVentasETL", customerResult);
            results.Add(customerResult);
            PrintResult(customerResult);

            Console.WriteLine("Cargando Products...");
            LoadResult productResult = _productLoadService.Load(productsPath);
            _auditService.SaveLog("CargaVentasETL", productResult);
            results.Add(productResult);
            PrintResult(productResult);

            Console.WriteLine("Cargando Orders...");
            LoadResult orderResult = _orderLoadService.Load(ordersPath);
            _auditService.SaveLog("CargaVentasETL", orderResult);
            results.Add(orderResult);
            PrintResult(orderResult);

            Console.WriteLine("Cargando OrderDetails...");
            LoadResult orderDetailResult = _orderDetailLoadService.Load(orderDetailsPath);
            _auditService.SaveLog("CargaVentasETL", orderDetailResult);
            results.Add(orderDetailResult);
            PrintResult(orderDetailResult);

            PrintSummary(results);
        }

        private void PrintResult(LoadResult result)
        {
            Console.WriteLine("  Leidos: " + result.TotalRead);
            Console.WriteLine("  Insertados: " + result.TotalInserted);
            Console.WriteLine("  Duplicados: " + result.TotalDuplicates);
            Console.WriteLine("  Rechazados: " + result.TotalRejected);

            int errorsToShow = result.Errors.Count;
            if (errorsToShow > 10)
            {
                errorsToShow = 10;
            }

            for (int i = 0; i < errorsToShow; i++)
            {
                Console.WriteLine("    - " + result.Errors[i]);
            }

            if (result.Errors.Count > errorsToShow)
            {
                Console.WriteLine("    ... y " + (result.Errors.Count - errorsToShow) + " mensajes mas");
            }

            Console.WriteLine();
        }

        private void PrintSummary(List<LoadResult> results)
        {
            Console.WriteLine("=== Resumen Final ===");
            Console.WriteLine(string.Format("{0,-15}{1,10}{2,10}{3,10}{4,10}", "Entidad", "Leidos", "Insert.", "Dupl.", "Rechaz."));

            int totalRead = 0;
            int totalInserted = 0;
            int totalDuplicates = 0;
            int totalRejected = 0;

            for (int i = 0; i < results.Count; i++)
            {
                LoadResult r = results[i];
                Console.WriteLine(string.Format("{0,-15}{1,10}{2,10}{3,10}{4,10}", r.EntityName, r.TotalRead, r.TotalInserted, r.TotalDuplicates, r.TotalRejected));
                totalRead += r.TotalRead;
                totalInserted += r.TotalInserted;
                totalDuplicates += r.TotalDuplicates;
                totalRejected += r.TotalRejected;
            }

            Console.WriteLine(string.Format("{0,-15}{1,10}{2,10}{3,10}{4,10}", "TOTAL", totalRead, totalInserted, totalDuplicates, totalRejected));
            Console.WriteLine();
            Console.WriteLine("Proceso ETL finalizado.");
        }
    }
}
