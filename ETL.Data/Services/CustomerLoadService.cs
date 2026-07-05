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
    public class CustomerLoadService : ICustomerLoadService
    {
        private readonly SalesDbContext _context;
        private readonly ICsvReaderService<CustomerCsvDto> _csvReader;

        public CustomerLoadService(SalesDbContext context, ICsvReaderService<CustomerCsvDto> csvReader)
        {
            _context = context;
            _csvReader = csvReader;
        }

        public LoadResult Load(string filePath)
        {
            var result = new LoadResult { EntityName = "Customers" };

            List<CustomerCsvDto> rows;
            try
            {
                rows = _csvReader.ReadRecords(filePath);
            }
            catch (Exception ex)
            {
                result.AddError("No se pudo leer el archivo de clientes: " + ex.Message);
                return result;
            }

            result.TotalRead = rows.Count;

            var countryCache = _context.Countries.ToDictionary(c => c.CountryName, c => c.CountryID, StringComparer.OrdinalIgnoreCase);
            var cityCache = _context.Cities.ToDictionary(c => c.CityID + "|" + c.CountryID, c => c.CityID);
            var cityLookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            var existingCustomerIds = new HashSet<int>(_context.Customers.Select(c => c.CustomerID));
            var processedIds = new HashSet<int>();
            var newCustomers = new List<Customer>();

            for (int i = 0; i < rows.Count; i++)
            {
                CustomerCsvDto row = rows[i];

                try
                {
                    if (!ValidationHelper.TryParsePositiveInt(row.CustomerID, out int customerId))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": CustomerID invalido (" + row.CustomerID + ")");
                        continue;
                    }

                    if (existingCustomerIds.Contains(customerId) || processedIds.Contains(customerId))
                    {
                        result.TotalDuplicates++;
                        continue;
                    }

                    string firstName = ValidationHelper.NormalizeText(row.FirstName);
                    string lastName = ValidationHelper.NormalizeText(row.LastName);

                    if (!ValidationHelper.IsRequired(firstName) || !ValidationHelper.IsRequired(lastName))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Nombre o apellido vacio (CustomerID " + customerId + ")");
                        continue;
                    }

                    if (!ValidationHelper.IsValidEmail(row.Email))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Email invalido (CustomerID " + customerId + ")");
                        continue;
                    }

                    string normalizedPhone = ValidationHelper.NormalizePhone(row.Phone);
                    if (!string.IsNullOrWhiteSpace(row.Phone) && normalizedPhone == null)
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Telefono invalido (CustomerID " + customerId + ")");
                        continue;
                    }

                    string countryName = ValidationHelper.NormalizeText(row.Country);
                    string cityName = ValidationHelper.NormalizeText(row.City);

                    if (!ValidationHelper.IsRequired(countryName) || !ValidationHelper.IsRequired(cityName))
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": Ciudad o pais vacio (CustomerID " + customerId + ")");
                        continue;
                    }

                    if (!countryCache.TryGetValue(countryName, out int countryId))
                    {
                        var country = new Country { CountryName = countryName };
                        _context.Countries.Add(country);
                        _context.SaveChanges();
                        countryId = country.CountryID;
                        countryCache[countryName] = countryId;
                    }

                    string cityKey = cityName + "|" + countryId;
                    if (!cityLookup.TryGetValue(cityKey, out int cityId))
                    {
                        var existingCity = _context.Cities.FirstOrDefault(c => c.CityName == cityName && c.CountryID == countryId);
                        if (existingCity != null)
                        {
                            cityId = existingCity.CityID;
                        }
                        else
                        {
                            var city = new City { CityName = cityName, CountryID = countryId };
                            _context.Cities.Add(city);
                            _context.SaveChanges();
                            cityId = city.CityID;
                        }
                        cityLookup[cityKey] = cityId;
                    }

                    var customer = new Customer
                    {
                        CustomerID = customerId,
                        CityID = cityId,
                        FirstName = firstName,
                        LastName = lastName,
                        Email = ValidationHelper.NormalizeText(row.Email),
                        Phone = normalizedPhone
                    };

                    newCustomers.Add(customer);
                    processedIds.Add(customerId);
                }
                catch (Exception ex)
                {
                    result.TotalRejected++;
                    result.AddError("Fila " + (i + 2) + ": Excepcion " + ex.Message);
                }
            }

            try
            {
                _context.Customers.AddRange(newCustomers);
                _context.SaveChanges();
                result.TotalInserted = newCustomers.Count;
            }
            catch (Exception ex)
            {
                result.AddError("Error al guardar clientes en la base de datos: " + ex.Message);
                result.TotalRejected += newCustomers.Count;
                result.TotalInserted = 0;
            }

            return result;
        }
    }
}
