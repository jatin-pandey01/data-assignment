using data_assignment.Data;
using data_assignment.Models;
using data_assignment.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace data_assignment.Controllers
{
    [ApiController]
    [Route("api")]
    public class KernalController : ControllerBase
    {
        private readonly KernalService _service;
        private readonly DatabaseService _connection;

        public KernalController(KernalService service, DatabaseService connection)
        {
            _service = service;
            _connection = connection;
        }

        [HttpPost("query")]
        public async Task<ActionResult> Query([FromBody] QueryRequest request)
        {
            string sqlCommand = await _service.SqlPrompt(request.Question);

            if(string.IsNullOrEmpty(sqlCommand))
            {
                return Ok(new QueryResponse
                {
                    Success = false,
                    Question = request.Question
                });
            }

            string[] sqlValidators = { "INSERT", "UPDATE", "DELETE", "ALTER" };
            foreach(string validator in sqlValidators)
            {
                if (sqlCommand.Contains(validator))
                {
                    return Ok(new QueryResponse
                    {
                        Success = false,
                        Question = request.Question
                    });
                }
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            var res = _connection.ExecuteQuery(sqlCommand);
            stopwatch.Stop();
            QueryResponse response = new QueryResponse()
            {
                Success = true,
                Question = request.Question,
                Sql = sqlCommand,
                Result = res,
                Execution = $"{stopwatch.ElapsedMilliseconds} ms"
            };
            return Ok(response);
        }

        [HttpPost("generateSql")]
        public async Task<ActionResult> GenerateSql([FromBody] QueryRequest request)
        {
            string sqlCommand = await _service.SqlPrompt(request.Question);

            if (string.IsNullOrEmpty(sqlCommand))
            {
                return Ok(new QueryResponse
                {
                    Success = false,
                    Question = request.Question
                });
            }
            return Ok(new QueryResponse
            {
                Success = true,
                Question = request.Question,
                Sql = sqlCommand
            });
        }

        [HttpPost("sql-to-response")]
        public async Task<ActionResult> SqlToResponse([FromBody] QueryRequest request)
        {
            string sqlCommand = await _service.SqlPrompt(request.Question);

            if (string.IsNullOrEmpty(sqlCommand))
            {
                return Ok(new QueryResponse
                {
                    Success = false,
                    Question = request.Question
                });
            }

            string[] sqlValidators = { "INSERT", "UPDATE", "DELETE", "ALTER" };
            foreach (string validator in sqlValidators)
            {
                if (sqlCommand.Contains(validator))
                {
                    return Ok(new QueryResponse
                    {
                        Success = false,
                        Question = request.Question
                    });
                }
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            var res = _connection.ExecuteQuery(request.Sql);
            stopwatch.Stop();
            QueryResponse response = new QueryResponse()
            {
                Success = true,
                Sql = sqlCommand,
                Result = res,
                Execution = $"{stopwatch.ElapsedMilliseconds} ms"
            };
            return Ok(response);
        }
    }
}
