using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using ETL.Data.Interfaces;

namespace ETL.Data.Services
{
    public class CsvReaderService<T> : ICsvReaderService<T>
    {
        public List<T> ReadRecords(string filePath)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null,
                TrimOptions = TrimOptions.Trim
            };

            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, config))
            {
                var records = new List<T>();
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    T record = csv.GetRecord<T>();
                    records.Add(record);
                }

                return records;
            }
        }
    }
}
