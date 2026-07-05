using ETL.Data.Result;

namespace ETL.Data.Interfaces
{
    public interface IProductLoadService
    {
        LoadResult Load(string filePath);
    }
}
