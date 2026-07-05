using ETL.Data.Result;

namespace ETL.Data.Interfaces
{
    public interface IOrderLoadService
    {
        LoadResult Load(string filePath);
    }
}
