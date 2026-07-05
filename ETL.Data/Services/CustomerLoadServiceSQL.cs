using System;
using System.Collections.Generic;
using System.Data;
using ETL.Data.Dto;
using ETL.Data.Interfaces;
using ETL.Data.Result;
using ETL.Data.Validation;
using Microsoft.Data.SqlClient;

namespace ETL.Data.Services
{
    public class CustomerLoadServiceSQL : ICustomerLoadService
    {
        private readonly string _connectionString;
        private readonly ICsvReaderService<CustomerCsvDto> _csvReader;

        public CustomerLoadServiceSQL(string connectionString, ICsvReaderService<CustomerCsvDto> csvReader)
        {
            _connectionString = connectionString;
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

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                for (int i = 0; i < rows.Count; i++)
                {
                    CustomerCsvDto row = rows[i];

                    try
                    {
                        if (!ValidationHelper.TryParsePositiveInt(row.CustomerID, out int customerId))
                        {
                            result.TotalRejected++;
                            continue;
                        }

                        string firstName = ValidationHelper.NormalizeText(row.FirstName);
                        string lastName = ValidationHelper.NormalizeText(row.LastName);

                        if (!ValidationHelper.IsRequired(firstName) || !ValidationHelper.IsRequired(lastName))
                        {
                            result.TotalRejected++;
                            continue;
                        }

                        if (!ValidationHelper.IsValidEmail(row.Email))
                        {
                            result.TotalRejected++;
                            continue;
                        }

                        string normalizedPhone = ValidationHelper.NormalizePhone(row.Phone);
                        if (!string.IsNullOrWhiteSpace(row.Phone) && normalizedPhone == null)
                        {
                            result.TotalRejected++;
                            continue;
                        }

                        string countryName = ValidationHelper.NormalizeText(row.Country);
                        string cityName = ValidationHelper.NormalizeText(row.City);

                        if (!ValidationHelper.IsRequired(countryName) || !ValidationHelper.IsRequired(cityName))
                        {
                            result.TotalRejected++;
                            continue;
                        }

                        int countryId = GetOrCreateCountry(connection, countryName);
                        int cityId = GetOrCreateCity(connection, cityName, countryId);

                        using (var command = new SqlCommand("sp_InsertCustomer", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@CustomerID", customerId);
                            command.Parameters.AddWithValue("@CityID", cityId);
                            command.Parameters.AddWithValue("@FirstName", firstName);
                            command.Parameters.AddWithValue("@LastName", lastName);
                            command.Parameters.AddWithValue("@Email", (object)ValidationHelper.NormalizeText(row.Email) ?? DBNull.Value);
                            command.Parameters.AddWithValue("@Phone", (object)normalizedPhone ?? DBNull.Value);
                            command.ExecuteNonQuery();
                        }

                        result.TotalInserted++;
                    }
                    catch (SqlException ex) when (ex.Message.Contains("DUPLICATE_CUSTOMER"))
                    {
                        result.TotalDuplicates++;
                    }
                    catch (Exception ex)
                    {
                        result.TotalRejected++;
                        result.AddError("Fila " + (i + 2) + ": " + ex.Message);
                    }
                }
            }

            return result;
        }

        private int GetOrCreateCountry(SqlConnection connection, string countryName)
        {
            using (var command = new SqlCommand("sp_GetOrCreateCountry", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CountryName", countryName);
                var outputParam = new SqlParameter("@CountryID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);
                command.ExecuteNonQuery();
                return (int)outputParam.Value;
            }
        }

        private int GetOrCreateCity(SqlConnection connection, string cityName, int countryId)
        {
            using (var command = new SqlCommand("sp_GetOrCreateCity", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CityName", cityName);
                command.Parameters.AddWithValue("@CountryID", countryId);
                var outputParam = new SqlParameter("@CityID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);
                command.ExecuteNonQuery();
                return (int)outputParam.Value;
            }
        }
    }
}
