using System;
using ETL.Data.Data;
using ETL.Data.Interfaces;
using ETL.Data.Models;
using ETL.Data.Result;

namespace ETL.Data.Services
{
    public class EtlAuditService : IEtlAuditService
    {
        private readonly SalesDbContext _context;

        public EtlAuditService(SalesDbContext context)
        {
            _context = context;
        }

        public void SaveLog(string processName, LoadResult result)
        {
            var log = new EtlLoadLog
            {
                ProcessName = processName,
                EntityName = result.EntityName,
                TotalRead = result.TotalRead,
                TotalInserted = result.TotalInserted,
                TotalDuplicates = result.TotalDuplicates,
                TotalRejected = result.TotalRejected,
                ExecutedAt = DateTime.Now
            };

            _context.ETLLoadLog.Add(log);
            _context.SaveChanges();
        }
    }
}
