namespace data_assignment.Models
{
    public class QueryResponse
    {
        public bool Success { get; set; }
        public string Question { get; set; }
        public string Sql { get; set; }
        public List<Dictionary<string, object>> Result { get; set; }
        public string Execution {  get; set; }

    }
}
