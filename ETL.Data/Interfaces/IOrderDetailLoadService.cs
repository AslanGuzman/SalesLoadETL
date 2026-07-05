using ETL.Data.Result;

namespace ETL.Data.Interfaces
{
    public interface IOrderDetailLoadService
    {
        LoadResult Load(string filePath);
    }
}
