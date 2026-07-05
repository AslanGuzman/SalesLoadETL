using ETL.Data.Result;

namespace ETL.Data.Interfaces
{
    public interface IEtlAuditService
    {
        void SaveLog(string processName, LoadResult result);
    }
}
