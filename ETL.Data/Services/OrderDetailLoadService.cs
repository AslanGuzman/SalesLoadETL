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
    public class OrderDetailLoadService : IOrderDetailLoadService
    {
        private readonly SalesDbContext _context;
        private readonly ICsvReaderService<OrderDetailCsvDto> _csvReader;

        public OrderDetailLoadService(SalesDbContext context, ICsvReaderService<OrderDetailCsvDto> csvReader)
        {
            _context = context;
            _csvReader = csvReader;
        }

        public LoadResult Load(string filePath)
        {
            var result = new LoadResult { EntityName = "OrderDetails" };

            List<OrderDetailCsvDto> rows;
            try
            {
                rows = _csvReader.ReadRecords(filePath);
            }
            catch (Exception ex)
            {
                result.AddError("No se pudo leer el archivo de detalle de ordenes: " + ex.Message);
                return result;
            }

            result.TotalRead = rows.Count;

            var validOrderIds = new HashSet<int>(_context.Orders.Select(o => o.OrderID));
            var validProductIds = new HashSet<int>(_context.Products.Select(p => p.ProductID));
            var existingPairs = new HashSet<string>(_context.OrderDetails.Select(od => od.OrderID + "|" + od.ProductID));
            var processedPairs = new HashSet<string>();
            var newDetails = new List<OrderDetail>();

            for (int i = 0; i < rows.Count; i++)
            {
                OrderDetailCsvDto row = rows[i];

                try
                {
                    if (!ValidationHelper.TryParsePositiveInt(row.OrderID, out int orderId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": OrderID invalido (" + row.OrderID + ")");
                        continue;
                    }

                    if (!ValidationHelper.TryParsePositiveInt(row.ProductID, out int productId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": ProductID invalido (" + row.ProductID + ")");
                        continue;
                    }

                    if (!validOrderIds.Contains(orderId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": OrderID " + orderId + " no existe (integridad referencial)");
                        continue;
                    }

                    if (!validProductIds.Contains(productId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": ProductID " + productId + " no existe (integridad referencial)");
                        continue;
                    }

                    string pairKey = orderId + "|" + productId;
                    if (existingPairs.Contains(pairKey) || processedPairs.Contains(pairKey))
                    {
                        result.TotalDuplicates++;
                        continue;
                    }

                    if (!ValidationHelper.TryParsePositiveInt(row.Quantity, out int quantity))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Quantity invalida (OrderID " + orderId + ")");
                        continue;
                    }

                    if (!ValidationHelper.TryParsePositiveDecimal(row.TotalPrice, out decimal totalPrice))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": TotalPrice invalido (OrderID " + orderId + ")");
                        continue;
                    }

                    var detail = new OrderDetail
                    {
                        OrderID = orderId,
                        ProductID = productId,
                        Quantity = quantity,
                        TotalPrice = totalPrice
                    };

                    newDetails.Add(detail);
                    processedPairs.Add(pairKey);
                }
                catch (Exception ex)
                {
                    result.TotalRejected++;
                    result.AddError("Fila " + (i + 2) + ": Excepcion " + ex.Message);
                }
            }

            try
            {
                _context.OrderDetails.AddRange(newDetails);
                _context.SaveChanges();
                result.TotalInserted = newDetails.Count;
            }
            catch (Exception ex)
            {
                result.AddError("Error al guardar detalle de ordenes en la base de datos: " + ex.Message);
                result.TotalRejected += newDetails.Count;
                result.TotalInserted = 0;
            }

            return result;
        }
    }
}
