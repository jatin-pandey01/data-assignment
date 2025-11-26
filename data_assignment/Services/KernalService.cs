using Microsoft.SemanticKernel;
using static System.Net.Mime.MediaTypeNames;

namespace data_assignment.Services
{
    public class KernalService
    {
        private string sqlPrompt = @"
            You are an expert SQL generator.

        Use ONLY the columns and tables below:

        TABLES & COLUMNS:
        1. Match(match_api_id, date, home_team_api_id, away_team_api_id, home_team_goal, away_team_goal)
        2. Team(team_api_id, team_long_name, team_short_name)
        3. Player(player_api_id, player_name, birthday)
        4. Player_Attributes(player_api_id, date, overall_rating, potential, sprint_speed)

        STRICT RULES:
        - Output ONLY SELECT/RETRIVE SQL.
        - No explanation, no comments.
        - Use proper JOINs.
        - Do NOT hallucinate.
        - Return clean SQL.

        NLQ: {{$input}}
        SQL:
        ";

        //private string sqlPrompt = @"
        //    {{#system}}
        //    You are an expert SQL generator.

        //    Use ONLY the columns and tables below:

        //    TABLES & COLUMNS:
        //    1. Match(match_api_id, date, home_team_api_id, away_team_api_id, home_team_goal, away_team_goal)
        //    2. Team(team_api_id, team_long_name, team_short_name)
        //    3. Player(player_api_id, player_name, birthday)
        //    4. Player_Attributes(player_api_id, date, overall_rating, potential, sprint_speed)

        //    RULES:
        //    - Output ONLY SQL.
        //    - No explanation, no comments.
        //    - Use proper JOINs based on *_api_id fields.
        //    - Do NOT hallucinate columns.
        //    - Use table names exactly as provided.
        //    {{/system}}

        //    User NLQ: {{$input}}

        //    SQL:
        //    ";
        private readonly Kernel kernel;
        private KernelFunction function;

        public KernalService(IConfiguration config) 
        {
            var builder = Kernel.CreateBuilder();
            var apiKey = config["OpenAI:ApiKey"];
            builder.AddGoogleAIGeminiChatCompletion(
                modelId: "gemini-2.5-flash",
                apiKey: apiKey
            );
            //Console.WriteLine("Line 65 :: ");
            kernel = builder.Build();
            //Console.WriteLine("Line 67 :: ");
            //var sqlFunction = kernel.CreateFunctionFromPrompt(sqlPrompt,
            //    functionName: "GenerateSQL");

            //function = sqlFunction;
        }

        public async Task<string> SqlPrompt(string prompt)
        {
            var result = await kernel.InvokePromptAsync(sqlPrompt, new KernelArguments
            {
                ["input"] = prompt
            });
            return result.GetValue<string>()?.Trim().Replace("```sql", "").Replace("```", "").Trim() ?? string.Empty;
            //return result.GetValue<string>().Trim();
        }
    }
}
