using System;

namespace ETL.Data.Models
{
    public class EtlLoadLog
    {
        public int LogID { get; set; }
        public string ProcessName { get; set; }
        public string EntityName { get; set; }
        public int TotalRead { get; set; }
        public int TotalInserted { get; set; }
        public int TotalDuplicates { get; set; }
        public int TotalRejected { get; set; }
        public DateTime ExecutedAt { get; set; }
    }
}
