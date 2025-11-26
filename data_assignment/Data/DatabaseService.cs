using Microsoft.Data.Sqlite;
using System.Data;

namespace data_assignment.Data
{
    public class DatabaseService
    {
        private const string ConnectionString = "Data Source=Data/database.sqlite";

        public List<Dictionary<string, object>> ExecuteQuery(string query)
        {
            //Console.WriteLine("Database service line 12");
            var dt = new DataTable();
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = new SqliteCommand(query, connection);
            //using var command = new SqliteCommand("select count(id) from team", connection);
            //using var command = new SqliteCommand("select id, name from country", connection);
            using var reader = command.ExecuteReader();
            //Console.WriteLine($"Line 18 : {reader}");
            dt.Load(reader);
            var result = new List<Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();

                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }

                result.Add(dict);
            }

            return result;
            //return dt;
        }
    }
}
