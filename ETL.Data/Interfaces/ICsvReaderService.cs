using System.Collections.Generic;

namespace ETL.Data.Interfaces
{
    public interface ICsvReaderService<T>
    {
        List<T> ReadRecords(string filePath);
    }
}
