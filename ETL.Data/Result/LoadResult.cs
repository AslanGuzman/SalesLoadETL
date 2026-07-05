using System.Collections.Generic;

namespace ETL.Data.Result
{
    public class LoadResult
    {
        public string EntityName { get; set; }
        public int TotalRead { get; set; }
        public int TotalInserted { get; set; }
        public int TotalDuplicates { get; set; }
        public int TotalRejected { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public void AddError(string message)
        {
            Errors.Add(message);
        }
    }
}
