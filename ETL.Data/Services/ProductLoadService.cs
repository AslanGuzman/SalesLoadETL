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
    public class ProductLoadService : IProductLoadService
    {
        private readonly SalesDbContext _context;
        private readonly ICsvReaderService<ProductCsvDto> _csvReader;

        public ProductLoadService(SalesDbContext context, ICsvReaderService<ProductCsvDto> csvReader)
        {
            _context = context;
            _csvReader = csvReader;
        }

        public LoadResult Load(string filePath)
        {
            var result = new LoadResult { EntityName = "Products" };

            List<ProductCsvDto> rows;
            try
            {
                rows = _csvReader.ReadRecords(filePath);
            }
            catch (Exception ex)
            {
                result.AddError("No se pudo leer el archivo de productos: " + ex.Message);
                return result;
            }

            result.TotalRead = rows.Count;

            var categoryCache = _context.Categories.ToDictionary(c => c.CategoryName, c => c.CategoryID, StringComparer.OrdinalIgnoreCase);
            var existingProductIds = new HashSet<int>(_context.Products.Select(p => p.ProductID));
            var processedIds = new HashSet<int>();
            var newProducts = new List<Product>();

            for (int i = 0; i < rows.Count; i++)
            {
                ProductCsvDto row = rows[i];

                try
                {
                    if (!ValidationHelper.TryParsePositiveInt(row.ProductID, out int productId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": ProductID invalido (" + row.ProductID + ")");
                        continue;
                    }

                    if (existingProductIds.Contains(productId) || processedIds.Contains(productId))
                    {
                        result.TotalDuplicates++;
                        continue;
                    }

                    string productName = ValidationHelper.NormalizeText(row.ProductName);
                    if (!ValidationHelper.IsRequired(productName))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": ProductName vacio (ProductID " + productId + ")");
                        continue;
                    }

                    if (!ValidationHelper.TryParsePositiveDecimal(row.Price, out decimal price))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Price invalido (ProductID " + productId + ")");
                        continue;
                    }

                    if (!ValidationHelper.TryParseNonNegativeInt(row.Stock, out int stock))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Stock invalido (ProductID " + productId + ")");
                        continue;
                    }

                    string categoryName = ValidationHelper.NormalizeText(row.Category);
                    if (!ValidationHelper.IsRequired(categoryName))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Category vacio (ProductID " + productId + ")");
                        continue;
                    }

                    if (!categoryCache.TryGetValue(categoryName, out int categoryId))
                    {
                        var category = new Category { CategoryName = categoryName };
                        _context.Categories.Add(category);
                        _context.SaveChanges();
                        categoryId = category.CategoryID;
                        categoryCache[categoryName] = categoryId;
                    }

                    var product = new Product
                    {
                        ProductID = productId,
                        CategoryID = categoryId,
                        ProductName = productName,
                        Price = price,
                        Stock = stock
                    };

                    newProducts.Add(product);
                    processedIds.Add(productId);
                }
                catch (Exception ex)
                {
                    result.TotalRejected++;
                    result.AddError("Fila " + (i + 2) + ": Excepcion " + ex.Message);
                }
            }

            try
            {
                _context.Products.AddRange(newProducts);
                _context.SaveChanges();
                result.TotalInserted = newProducts.Count;
            }
            catch (Exception ex)
            {
                result.AddError("Error al guardar productos en la base de datos: " + ex.Message);
                result.TotalRejected += newProducts.Count;
                result.TotalInserted = 0;
            }

            return result;
        }
    }
}
