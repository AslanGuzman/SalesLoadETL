using System;
using System.Collections.Generic;
using System.Linq;
using ETL.Data.Data;
using ETL.Data.Dto;
using ETL.Data.Interfaces;
using ETL.Data.Models;
using ETL.Data.Result;
using ETL.Data.Validation;

namespace ETL.Data.Services
{
    public class OrderLoadService : IOrderLoadService
    {
        private readonly SalesDbContext _context;
        private readonly ICsvReaderService<OrderCsvDto> _csvReader;

        public OrderLoadService(SalesDbContext context, ICsvReaderService<OrderCsvDto> csvReader)
        {
            _context = context;
            _csvReader = csvReader;
        }

        public LoadResult Load(string filePath)
        {
            var result = new LoadResult { EntityName = "Orders" };

            List<OrderCsvDto> rows;
            try
            {
                rows = _csvReader.ReadRecords(filePath);
            }
            catch (Exception ex)
            {
                result.AddError("No se pudo leer el archivo de ordenes: " + ex.Message);
                return result;
            }

            result.TotalRead = rows.Count;

            var existingOrderIds = new HashSet<int>(_context.Orders.Select(o => o.OrderID));
            var validCustomerIds = new HashSet<int>(_context.Customers.Select(c => c.CustomerID));
            var processedIds = new HashSet<int>();
            var newOrders = new List<Order>();

            for (int i = 0; i < rows.Count; i++)
            {
                OrderCsvDto row = rows[i];

                try
                {
                    if (!ValidationHelper.TryParsePositiveInt(row.OrderID, out int orderId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": OrderID invalido (" + row.OrderID + ")");
                        continue;
                    }

                    if (existingOrderIds.Contains(orderId) || processedIds.Contains(orderId))
                    {
                        result.TotalDuplicates++;
                        continue;
                    }

                    if (!ValidationHelper.TryParsePositiveInt(row.CustomerID, out int customerId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": CustomerID invalido (OrderID " + orderId + ")");
                        continue;
                    }

                    if (!validCustomerIds.Contains(customerId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": CustomerID " + customerId + " no existe (integridad referencial, OrderID " + orderId + ")");
                        continue;
                    }

                    if (!ValidationHelper.TryParseDate(row.OrderDate, out DateTime orderDate))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Fecha invalida (OrderID " + orderId + ")");
                        continue;
                    }

                    string status = ValidationHelper.NormalizeText(row.Status);
                    if (!ValidationHelper.IsRequired(status))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Status vacio (OrderID " + orderId + ")");
                        continue;
                    }

                    var order = new Order
                    {
                        OrderID = orderId,
                        CustomerID = customerId,
                        OrderDate = orderDate,
                        Status = status
                    };

                    newOrders.Add(order);
                    processedIds.Add(orderId);
                }
                catch (Exception ex)
                {
                    result.TotalRejected++;
                    result.AddError("Fila " + (i + 2) + ": Excepcion " + ex.Message);
                }
            }

            try
            {
                _context.Orders.AddRange(newOrders);
                _context.SaveChanges();
                result.TotalInserted = newOrders.Count;
            }
            catch (Exception ex)
            {
                result.AddError("Error al guardar ordenes en la base de datos: " + ex.Message);
                result.TotalRejected += newOrders.Count;
                result.TotalInserted = 0;
            }

            return result;
        }
    }
}
