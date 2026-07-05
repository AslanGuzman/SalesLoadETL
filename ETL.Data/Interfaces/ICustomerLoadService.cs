using ETL.Data.Result;

namespace ETL.Data.Interfaces
{
    public interface ICustomerLoadService
    {
        LoadResult Load(string filePath);
    }
}
