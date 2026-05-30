using JiraAIAgent.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace JiraAIAgent.Services
{
    public class JiraService
    {
        private readonly IConfiguration _config;
        private readonly AiService _aiService;

        public JiraService(IConfiguration config, AiService aiService)
        {
            _config = config;
            _aiService = aiService;
        }

        public async Task ProcessIssue(JiraWebhookRequest request)
        {
            Console.WriteLine("=== JIRA WEBHOOK RECEIVED ===");
            Console.WriteLine(request.Key);
            Console.WriteLine(request.Summary);
            Console.WriteLine(request.Description);

            // 🔒 Ensure required field
            var issueKey = request.Key ?? throw new Exception("Issue key is null");

            // 🧹 Sanitize description
            var summary = request.Summary ?? "";
            var description = request.Description?.Replace("\n", " ").Replace("\r", " ") ?? "";

            try
            {
                //  AI Call
                var aiJson = await _aiService.Analyze(summary, description);

                Console.WriteLine("=== AI JSON RESPONSE ===");
                Console.WriteLine(aiJson);

                //  Parse AI JSON → formatted output
                var parsed = ParseAIJson(aiJson);

                Console.WriteLine("=== PARSED OUTPUT ===");
                Console.WriteLine(parsed.fullText);

                //  Send clean formatted comment
                await AddComment(issueKey, parsed.fullText);

                //  Update priority + label
                await UpdateFields(issueKey, parsed.priorityId, parsed.type);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR OCCURRED:");
                Console.WriteLine(ex.Message);

                //  fallback comment (very important in production)
                await AddComment(issueKey, "AI processing failed. Please review manually.");
            }
        }

        // ================= PARSE =================
        private (string type, string priorityId, string fullText) ParseAIJson(string aiJson)
        {
            try
            {
                var data = JsonSerializer.Deserialize<AIResult>(
                aiJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
                );

                if (data == null || data.Priority == null || data.Type == null)
                    throw new Exception("Invalid AI response");

                string priorityId = data.Priority.ToLower() switch
                {
                    "high" => "2",
                    "medium" => "3",
                    "low" => "4",
                    _ => "3"
                };

                var comment =
                $"""
                Type: {(data.Type ?? "task").ToUpper()}
                Priority: {(data.Priority ?? "medium").ToUpper()}
                Suggested Fix: {data.Fix ?? "No suggestion provided"}
                """;

                return ((data.Type ?? "task").ToLower(),priorityId,comment);
            }
            catch (Exception ex)
            {
                Console.WriteLine("PARSE ERROR:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(aiJson);

                return ("task", "3", "AI response parsing failed.");
            }
        }

        // ================= COMMENT =================
        private async Task AddComment(string issueKey, string comment)
        {
            var client = CreateJiraClient();

            var url = $"{_config["Jira:BaseUrl"]}/rest/api/3/issue/{issueKey}/comment";

            var body = new
            {
                body = new
                {
                    type = "doc",
                    version = 1,
                    content = new[]
                    {
                        new {
                            type = "paragraph",
                            content = new[]
                            {
                                new {
                                    type = "text",
                                    text = comment
                                }
                            }
                        }
                    }
                }
            };

            await client.PostAsync(
                url,
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );
        }

        // ================= UPDATE =================
        private async Task UpdateFields(string issueKey, string priorityId, string label)
        {
            var client = CreateJiraClient();

            var url = $"{_config["Jira:BaseUrl"]}/rest/api/3/issue/{issueKey}";

            var body = new
            {
                fields = new
                {
                    priority = new { id = priorityId },
                    labels = new[] { label }
                }
            };

            await client.PutAsync(
                url,
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );
        }

        // ================= CLIENT =================
        private HttpClient CreateJiraClient()
        {
            var email = _config["Jira:Email"];
            var token = _config["Jira:ApiToken"];

            var client = new HttpClient();

            var auth = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{email}:{token}")
            );

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", auth);

            return client;
        }
    }

}